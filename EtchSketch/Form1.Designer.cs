namespace EtchSketch
{
    partial class EtchSketch
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ExitButton = new Button();
            DrawWaveformsButton = new Button();
            ColorButton = new Button();
            ClearButton = new Button();
            DisplayPictureBox = new PictureBox();
            MouseRadioButton = new RadioButton();
            PicRadioButton = new RadioButton();
            PenColorDialog = new ColorDialog();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            ExitStripMenuItem = new ToolStripMenuItem();
            ClearStripMenuItem = new ToolStripMenuItem();
            SelectColorStripMenuItem = new ToolStripMenuItem();
            DrawWaveformStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            AboutMainStripItem = new ToolStripMenuItem();
            PicStatuslabel = new Label();
            ((System.ComponentModel.ISupportInitialize)DisplayPictureBox).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // ExitButton
            // 
            ExitButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ExitButton.AutoEllipsis = true;
            ExitButton.Location = new Point(689, 452);
            ExitButton.Name = "ExitButton";
            ExitButton.Size = new Size(133, 58);
            ExitButton.TabIndex = 0;
            ExitButton.Text = "Exit";
            ExitButton.UseVisualStyleBackColor = true;
            ExitButton.Click += ExitButton_Click;
            // 
            // DrawWaveformsButton
            // 
            DrawWaveformsButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            DrawWaveformsButton.AutoEllipsis = true;
            DrawWaveformsButton.Location = new Point(411, 452);
            DrawWaveformsButton.Name = "DrawWaveformsButton";
            DrawWaveformsButton.Size = new Size(133, 58);
            DrawWaveformsButton.TabIndex = 1;
            DrawWaveformsButton.Text = "Draw Waveforms";
            DrawWaveformsButton.UseVisualStyleBackColor = true;
            DrawWaveformsButton.Click += DrawWaveformsButton_Click;
            // 
            // ColorButton
            // 
            ColorButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ColorButton.AutoEllipsis = true;
            ColorButton.Location = new Point(272, 452);
            ColorButton.Name = "ColorButton";
            ColorButton.Size = new Size(133, 58);
            ColorButton.TabIndex = 2;
            ColorButton.Text = "Color";
            ColorButton.UseVisualStyleBackColor = true;
            ColorButton.Click += ColorButton_Click;
            // 
            // ClearButton
            // 
            ClearButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ClearButton.AutoEllipsis = true;
            ClearButton.Location = new Point(550, 452);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(133, 58);
            ClearButton.TabIndex = 3;
            ClearButton.Text = "Clear";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += ClearButton_Click;
            // 
            // DisplayPictureBox
            // 
            DisplayPictureBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            DisplayPictureBox.BorderStyle = BorderStyle.Fixed3D;
            DisplayPictureBox.Location = new Point(12, 52);
            DisplayPictureBox.Name = "DisplayPictureBox";
            DisplayPictureBox.Size = new Size(810, 394);
            DisplayPictureBox.TabIndex = 4;
            DisplayPictureBox.TabStop = false;
            // 
            // MouseRadioButton
            // 
            MouseRadioButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            MouseRadioButton.AutoSize = true;
            MouseRadioButton.Location = new Point(40, 456);
            MouseRadioButton.Name = "MouseRadioButton";
            MouseRadioButton.Size = new Size(129, 24);
            MouseRadioButton.TabIndex = 5;
            MouseRadioButton.TabStop = true;
            MouseRadioButton.Text = "Mouse to draw";
            MouseRadioButton.UseVisualStyleBackColor = true;
            // 
            // PicRadioButton
            // 
            PicRadioButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            PicRadioButton.AutoSize = true;
            PicRadioButton.Location = new Point(40, 486);
            PicRadioButton.Name = "PicRadioButton";
            PicRadioButton.Size = new Size(138, 24);
            PicRadioButton.TabIndex = 6;
            PicRadioButton.TabStop = true;
            PicRadioButton.Text = "External to draw";
            PicRadioButton.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, helpToolStripMenuItem, AboutMainStripItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(834, 28);
            menuStrip1.TabIndex = 7;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ExitStripMenuItem, ClearStripMenuItem, SelectColorStripMenuItem, DrawWaveformStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(46, 24);
            fileToolStripMenuItem.Text = "File";
            // 
            // ExitStripMenuItem
            // 
            ExitStripMenuItem.Name = "ExitStripMenuItem";
            ExitStripMenuItem.Size = new Size(224, 26);
            ExitStripMenuItem.Text = "Exit";
            // 
            // ClearStripMenuItem
            // 
            ClearStripMenuItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
            ClearStripMenuItem.Name = "ClearStripMenuItem";
            ClearStripMenuItem.Size = new Size(224, 26);
            ClearStripMenuItem.Text = "Clear";
            // 
            // SelectColorStripMenuItem
            // 
            SelectColorStripMenuItem.Name = "SelectColorStripMenuItem";
            SelectColorStripMenuItem.Size = new Size(224, 26);
            SelectColorStripMenuItem.Text = "Color";
            // 
            // DrawWaveformStripMenuItem
            // 
            DrawWaveformStripMenuItem.Name = "DrawWaveformStripMenuItem";
            DrawWaveformStripMenuItem.Size = new Size(224, 26);
            DrawWaveformStripMenuItem.Text = "Draw Waveform";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(55, 24);
            helpToolStripMenuItem.Text = "Help";
            // 
            // AboutMainStripItem
            // 
            AboutMainStripItem.Name = "AboutMainStripItem";
            AboutMainStripItem.Size = new Size(64, 24);
            AboutMainStripItem.Text = "About";
            // 
            // PicStatuslabel
            // 
            PicStatuslabel.AutoSize = true;
            PicStatuslabel.Location = new Point(607, 29);
            PicStatuslabel.Name = "PicStatuslabel";
            PicStatuslabel.Size = new Size(72, 20);
            PicStatuslabel.TabIndex = 8;
            PicStatuslabel.Text = "Pic Status";
            // 
            // EtchSketch
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(834, 522);
            Controls.Add(PicStatuslabel);
            Controls.Add(PicRadioButton);
            Controls.Add(MouseRadioButton);
            Controls.Add(DisplayPictureBox);
            Controls.Add(ClearButton);
            Controls.Add(ColorButton);
            Controls.Add(DrawWaveformsButton);
            Controls.Add(ExitButton);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "EtchSketch";
            Text = "Etch-O-Sketch";
            ((System.ComponentModel.ISupportInitialize)DisplayPictureBox).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ExitButton;
        private Button DrawWaveformsButton;
        private Button ColorButton;
        private Button ClearButton;
        private PictureBox DisplayPictureBox;
        private RadioButton MouseRadioButton;
        private RadioButton PicRadioButton;
        private ColorDialog PenColorDialog;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem ExitStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem AboutMainStripItem;
        private ToolStripMenuItem ClearStripMenuItem;
        private ToolStripMenuItem SelectColorStripMenuItem;
        private ToolStripMenuItem DrawWaveformStripMenuItem;
        private Label PicStatuslabel;
    }
}
