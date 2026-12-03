using System.IO.Ports;
using System.Media;

namespace EtchSketch
{
    public partial class EtchSketch : Form
    {
        public EtchSketch()
        {
            InitializeComponent();

            // Drawing events
            DisplayPictureBox.MouseMove += DisplayPictureBox_MouseMove;
            DisplayPictureBox.MouseDown += DisplayPictureBox_MouseDown;

            // Menu items (rename these to match the names in your designer)
            ExitStripMenuItem.Click += ExitButton_Click;
            ClearStripMenuItem.Click += ClearButton_Click;
            DrawWaveformStripMenuItem.Click += DrawWaveformsButton_Click;
            SelectColorStripMenuItem.Click += ColorButton_Click;

            AboutMainStripItem.Click += AboutMenuItem_Click;

            // Mutually exclusive draw modes
            MouseRadioButton.Checked = true;
            PicStatuslabel.Text = "Mouse Mode";
            MouseRadioButton.CheckedChanged += DrawingModeChanged;
            PicRadioButton.CheckedChanged += DrawingModeChanged;

            // Tooltips for every button and the picture box
            tips.SetToolTip(DisplayPictureBox, "Hold the left mouse button to draw; middle-click to select a color.");
            tips.SetToolTip(ColorButton, "Choose a pen color.");
            tips.SetToolTip(DrawWaveformsButton, "Draw a graticule plus sine, cosine, and tangent waves.");
            tips.SetToolTip(ClearButton, "Shake and clear the drawing.");
            tips.SetToolTip(ExitButton, "Close Etch-A-Sketch.");
            tips.SetToolTip(MouseRadioButton, "Draw using the mouse.");
            tips.SetToolTip(PicRadioButton, "Draw using two PIC potentiometers.");

            // Enter / Esc buttons
            this.AcceptButton = DrawWaveformsButton;
            this.CancelButton = ClearButton;

            // PIC polling timer
            picTimer.Interval = 50;
            picTimer.Tick += PicTimer_Tick;
            picTimer.Start();

            this.FormClosing += EtchSketch_FormClosing;
        }

        //global variables
        private int oldX, oldY;
        private Color penColor = Color.Black;
        private Color backColor = Color.White;
        private int penSize = 1;

        //pot and serial
        private ToolTip tips = new ToolTip();
        private SerialPort? picPort;
        private System.Windows.Forms.Timer picTimer = new System.Windows.Forms.Timer();
        private List<byte> receivedBytes = new List<byte>();
        private bool picScanning = false, picWaiting = false;
        private volatile bool picClosing = false;
        private bool picPointReady = false;
        private bool picErrorShown = false;   // so the popup appears once per problem
        private int adcX = -1, adcY = -1;
        private int nextChannel = 0, requestedChannel = -1;
        private DateTime picRequestTime, nextPICScan = DateTime.MinValue;
        private int adcFailures = 0;

        static readonly byte[] IdRequest = { 0x24, 0x49, 0x00 };
        static readonly byte[] IdReply = { 0x24, 0x49, 0x02, 0x33, 0x75 };
        static readonly byte[] AN0Request = { 0x24, 0x41, 0x01, 0x00 };
        static readonly byte[] AN1Request = { 0x24, 0x41, 0x01, 0x01 };

        // ---------------- Serial / PIC methods ----------------

        // Look for the PIC on all COM ports without freezing the UI
        async void SearchForPIC()
        {
            if (picScanning || picClosing || !PicRadioButton.Checked) return;
            picScanning = true;
            SerialPort? found = null;
            try
            {
                found = await Task.Run(FindPIC);
                if (picClosing || IsDisposed || !PicRadioButton.Checked)
                {
                    found?.Dispose();
                    return;
                }
                if (found == null)
                {
                    PicStatuslabel.Text = "PIC: Disconnected - searching...";
                    ShowPicError("No PIC was found. Check the USB cable, COM port, and firmware.\n" +
                                 "The program will keep searching in the background.");
                    nextPICScan = DateTime.Now.AddSeconds(2);
                }
                else
                {
                    picPort = found;
                    picWaiting = false;
                    requestedChannel = -1;
                    nextChannel = 0;
                    receivedBytes.Clear();
                    PicStatuslabel.Text = "PIC: Connected (" + found.PortName + ")";
                }
            }
            catch (Exception ex)
            {
                found?.Dispose();
                PicStatuslabel.Text = "PIC connection error: " + ex.Message;
                ShowPicError("Could not connect to the PIC:\n" + ex.Message);
                nextPICScan = DateTime.Now.AddSeconds(2);
            }
            finally { picScanning = false; }
        }

        // Send the ID request on each port and accept only the exact ID reply
        SerialPort? FindPIC()
        {
            string[] ports;
            try { ports = SerialPort.GetPortNames(); }
            catch (Exception) { return null; }

            foreach (string name in ports)
            {
                if (picClosing) return null;
                SerialPort candidate = new SerialPort(name, 9600, Parity.None, 8, StopBits.One);
                bool accepted = false;
                try
                {
                    candidate.ReadTimeout = 50;
                    candidate.WriteTimeout = 500;
                    candidate.Open();
                    System.Threading.Thread.Sleep(100);
                    for (int attempt = 0; attempt < 2 && !accepted && !picClosing; attempt++)
                    {
                        candidate.DiscardInBuffer();
                        candidate.Write(IdRequest, 0, IdRequest.Length);
                        List<byte> reply = new List<byte>();
                        DateTime stop = DateTime.UtcNow.AddMilliseconds(500);
                        while (DateTime.UtcNow < stop && reply.Count < 5 && !picClosing)
                        {
                            try { reply.Add((byte)candidate.ReadByte()); }
                            catch (TimeoutException) { }
                        }
                        if (reply.Count == 5)
                        {
                            System.Threading.Thread.Sleep(50);
                            while (candidate.BytesToRead > 0 && reply.Count < 11)
                                reply.Add((byte)candidate.ReadByte());
                        }
                        accepted = reply.Count == IdReply.Length &&
                            reply.ToArray().AsSpan().SequenceEqual(IdReply);
                    }
                    if (accepted && !picClosing) return candidate;
                }
                catch (Exception) { }
                candidate.Dispose();
            }
            return null;
        }

        // Packet format: 0x24 command payloadLength payload...
        void ReceiveByte(byte value)
        {
            if (receivedBytes.Count == 0 && value != 0x24) return;
            receivedBytes.Add(value);
            if (receivedBytes.Count == 3 && receivedBytes[2] > 8)
            {
                receivedBytes.Clear();
                return;
            }
            if (receivedBytes.Count < 3 || receivedBytes.Count < receivedBytes[2] + 3) return;

            byte[] reply = receivedBytes.ToArray();
            receivedBytes.Clear();

            // 0x45 = UART error reported by the PIC
            if (reply[1] == 0x45)
            {
                ClosePIC();
                PicStatuslabel.Text = "PIC: Disconnected - searching...";
                ShowPicError("The PIC reported a serial (UART) error. Reconnecting...");
                nextPICScan = DateTime.Now.AddSeconds(2);
                return;
            }
            if (!picWaiting || reply[1] != 0x41 || reply[2] != 3 ||
                reply[3] != requestedChannel) return;

            int adc = reply[4] * 256 + reply[5];
            if (adc > 1023) return;

            if (requestedChannel == 0) adcX = adc;
            else adcY = adc;
            picWaiting = false;
            adcFailures = 0;
            nextChannel = 1 - requestedChannel;
            if (requestedChannel == 1)
            {
                picErrorShown = false;
                DrawFromPIC();
            }
        }

        // Ask for AN0 then AN1 alternately
        void RequestADC()
        {
            if (picPort == null || !picPort.IsOpen || picWaiting) return;
            byte[] request = nextChannel == 0 ? AN0Request : AN1Request;
            requestedChannel = nextChannel;
            picPort.Write(request, 0, request.Length);
            picWaiting = true;
            picRequestTime = DateTime.Now;
        }

        // Close the port and reset all PIC state
        void ClosePIC()
        {
            try { picPort?.Close(); picPort?.Dispose(); } catch (Exception) { }
            picPort = null;
            picWaiting = false;
            picPointReady = false;
            adcX = -1;
            adcY = -1;
            requestedChannel = -1;
            nextChannel = 0;
            receivedBytes.Clear();
        }

        // Show a warning once per connection problem
        void ShowPicError(string message)
        {
            if (picErrorShown || picClosing || IsDisposed) return;
            picErrorShown = true;
            // BeginInvoke so the modal box can't re-enter the timer tick
            BeginInvoke(new Action(() =>
                MessageBox.Show(this, message, "PIC Connection Problem",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning)));
        }

        private void EtchSketch_FormClosing(object? sender, FormClosingEventArgs e)
        {
            picClosing = true;
            picTimer.Stop();
            ClosePIC();
        }

        // ---------------- Drawing methods ----------------

        void DrawLineSegment(int newX, int newY)
        {
            Graphics g = DisplayPictureBox.CreateGraphics();
            Pen thePen = new Pen(this.penColor);
            thePen.Width = penSize;
            g.DrawLine(thePen, oldX, oldY, newX, newY);
            g.Dispose();
            thePen.Dispose();
        }

        void DrawCosineWave()
        {
            Graphics g = DisplayPictureBox.CreateGraphics();
            Pen thePen = new Pen(Color.Red);
            int lastX = 0, lastY = 0, currentY = 0;
            float scaleX = DisplayPictureBox.Width / 360f;
            float scaleY = (DisplayPictureBox.Height / 200f) * -1;
            g.TranslateTransform(0, DisplayPictureBox.Height / 2);
            g.ScaleTransform(scaleX, scaleY);
            for (int currentX = 0; currentX < 360; currentX++)
            {
                currentY = (int)(Math.Round(100 * Math.Cos((Math.PI / 180) * currentX)));
                g.DrawLine(thePen, lastX, lastY, currentX, currentY);
                lastX = currentX;
                lastY = currentY;
            }
            g.Dispose();
            thePen.Dispose();
        }

        void DrawSineWave()
        {
            Graphics g = DisplayPictureBox.CreateGraphics();
            Pen thePen = new Pen(Color.Lime);
            int lastX = 0, lastY = 0, currentY = 0;
            float scaleX = DisplayPictureBox.Width / 360f;
            float scaleY = (DisplayPictureBox.Height / 200f) * -1;
            g.TranslateTransform(0, DisplayPictureBox.Height / 2);
            g.ScaleTransform(scaleX, scaleY);
            for (int currentX = 0; currentX < 360; currentX++)
            {
                currentY = (int)(Math.Round(100 * Math.Sin((Math.PI / 180) * currentX)));
                g.DrawLine(thePen, lastX, lastY, currentX, currentY);
                lastX = currentX;
                lastY = currentY;
            }
            g.Dispose();
            thePen.Dispose();
        }

        void DrawTangentWave()
        {
            Graphics g = DisplayPictureBox.CreateGraphics();
            Pen thePen = new Pen(Color.Blue);
            int lastX = 0, lastY = 0, currentY = 0;
            float scaleX = DisplayPictureBox.Width / 360f;
            float scaleY = (DisplayPictureBox.Height / 200f) * -1;
            g.TranslateTransform(0, DisplayPictureBox.Height / 2);
            g.ScaleTransform(scaleX, scaleY);
            for (int currentX = 0; currentX < 360; currentX++)
            {
                currentY = (int)(Math.Round(100 * Math.Tan((Math.PI / 180) * currentX)));
                if (Math.Abs(currentY) < DisplayPictureBox.Height / 2)
                {
                    g.DrawLine(thePen, lastX, lastY, currentX, currentY);
                }
                lastX = currentX;
                lastY = currentY;
            }
            g.Dispose();
            thePen.Dispose();
        }

        // 10x10 scope graticule
        void DrawGrid()
        {
            int xDiv = DisplayPictureBox.Width / 10;
            int yDiv = DisplayPictureBox.Height / 10;

            this.oldX = 0;
            this.oldY = 0;
            for (int x = 0; x < DisplayPictureBox.Width; x += xDiv)
            {
                oldX = x;
                DrawLineSegment(x, DisplayPictureBox.Height);
            }

            this.oldX = 0;
            this.oldY = 0;
            for (int y = 0; y < DisplayPictureBox.Height; y += yDiv)
            {
                oldY = y;
                DrawLineSegment(DisplayPictureBox.Width, y);
            }
        }

        // Draw from the latest pair of pot readings
        void DrawFromPIC()
        {
            if (!PicRadioButton.Checked || adcX < 0 || adcY < 0) return;

            int newX = adcX * (DisplayPictureBox.Width - 1) / 1023;
            int newY = adcY * (DisplayPictureBox.Height - 1) / 1023;

            if (picPointReady)
            {
                DrawLineSegment(newX, newY);
            }
            oldX = newX;
            oldY = newY;
            picPointReady = true;
        }

        private void UpdatePenColor()
        {
            if (PenColorDialog.ShowDialog() == DialogResult.OK)
            {
                this.penColor = PenColorDialog.Color;
            }
        }

        // Shake the window like an Etch-A-Sketch being erased
        private void ShakeEtchSketch()
        {
            Random random = new Random();
            int shakeAmount = 15;
            int originalX = this.Location.X;
            int originalY = this.Location.Y;

            for (int i = 0; i < 10; i++)
            {
                int offsetX = random.Next(-shakeAmount, shakeAmount + 1);
                int offsetY = random.Next(-shakeAmount, shakeAmount + 1);
                System.Threading.Thread.Sleep(50);
                this.Location = new Point(originalX + offsetX, originalY + offsetY);
            }
            this.Location = new Point(originalX, originalY);
        }

        private void PlayShakerSound()
        {
            try
            {
                string file = Path.Combine(Application.StartupPath, "Resources", "resources_shaker.wav");
                SoundPlayer shaker = new SoundPlayer(file);
                shaker.Play();
            }
            catch (Exception)
            {
                // Keep clearing even if the sound file is missing
            }
        }

        // ---------------- Event handlers ----------------

        private void PicTimer_Tick(object? sender, EventArgs e)
        {
            if (!PicRadioButton.Checked || picClosing) return;
            if (picPort == null || !picPort.IsOpen)
            {
                if (!picScanning && DateTime.Now >= nextPICScan) SearchForPIC();
                return;
            }
            try
            {
                while (picPort != null && picPort.IsOpen && picPort.BytesToRead > 0)
                {
                    ReceiveByte((byte)picPort.ReadByte());
                }

                if (picPort == null) return;

                // No reply within 500 ms counts as a failure
                if (picWaiting && (DateTime.Now - picRequestTime).TotalMilliseconds > 500)
                {
                    adcFailures++;
                    ClosePIC();
                    PicStatuslabel.Text = "PIC: Disconnected - searching...";
                    ShowPicError("The PIC stopped responding (ADC timeout). " +
                        "Check the AN0/AN1 wiring and firmware.");
                    nextPICScan = DateTime.Now.AddSeconds(2);
                    return;
                }

                if (!picWaiting) RequestADC();
            }
            catch (Exception)
            {
                ClosePIC();
                PicStatuslabel.Text = "PIC: Disconnected - searching...";
                ShowPicError("The PIC was disconnected. Reconnecting...");
                nextPICScan = DateTime.Now.AddSeconds(2);
            }
        }

        // Mouse mode: draw while the left button is held
        private void DisplayPictureBox_MouseMove(object? sender, MouseEventArgs e)
        {
            if (!MouseRadioButton.Checked) return;

            if (e.Button == MouseButtons.Left)
            {
                DrawLineSegment(e.X, e.Y);
            }
            oldX = e.X;
            oldY = e.Y;
            this.Text = $"{e.X},{e.Y}";
        }

        private void DisplayPictureBox_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                UpdatePenColor();
            }
            else if (e.Button == MouseButtons.Left && MouseRadioButton.Checked)
            {
                oldX = e.X;
                oldY = e.Y;
            }
        }

        // Switch between Mouse and External (PIC) mode
        private void DrawingModeChanged(object? sender, EventArgs e)
        {
            picPointReady = false;
            adcX = -1;
            adcY = -1;

            if (PicRadioButton.Checked)
            {
                picErrorShown = false;
                PicStatuslabel.Text = "PIC: Searching...";
                nextPICScan = DateTime.MinValue;
                SearchForPIC();
            }
            else if (MouseRadioButton.Checked)
            {
                ClosePIC();
                PicStatuslabel.Text = "Mouse Mode";
            }
        }

        private void ExitButton_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearButton_Click(object? sender, EventArgs e)
        {
            PlayShakerSound();
            DisplayPictureBox.Refresh();
            DisplayPictureBox.BackColor = Color.White;
            ShakeEtchSketch();
            picPointReady = false;
        }

        private void DrawWaveformsButton_Click(object? sender, EventArgs e)
        {
            DisplayPictureBox.Refresh();
            DrawSineWave();
            DrawCosineWave();
            DrawTangentWave();
            DrawGrid();
            picPointReady = false;
        }

        private void ColorButton_Click(object? sender, EventArgs e)
        {
            UpdatePenColor();
        }

        private void AboutMenuItem_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Etch-A-Sketch application with mouse and PIC potentiometer drawing.\n" +
                "Draw lines, select colors, clear the screen, or draw sine, cosine, and tangent waves.",
                "About");
        }
    }
}
