namespace SMU_UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // dispose
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code


        private void InitializeComponent()
        {
            btnRoutine1 = new System.Windows.Forms.Button();
            btnRoutine2 = new System.Windows.Forms.Button();
            btnRoutine3 = new System.Windows.Forms.Button();
            btnRoutine4 = new System.Windows.Forms.Button();
            btnRoutine5 = new System.Windows.Forms.Button();
            btnRoutine6 = new System.Windows.Forms.Button();
            btnRoutine7 = new System.Windows.Forms.Button();
            btnRoutine8 = new System.Windows.Forms.Button();
            btnRoutine9 = new System.Windows.Forms.Button();
            btnRoutine10 = new System.Windows.Forms.Button();
            txtResistor = new System.Windows.Forms.TextBox();
            lblR = new System.Windows.Forms.Label();
            txtStatus = new System.Windows.Forms.TextBox();
            progressBar1 = new System.Windows.Forms.ProgressBar();
            label1 = new System.Windows.Forms.Label();
            statusStrip1 = new System.Windows.Forms.StatusStrip();
            statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            statusProgress = new System.Windows.Forms.ToolStripProgressBar();
            toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            grpInstrument = new System.Windows.Forms.GroupBox();
            lblIP = new System.Windows.Forms.Label();
            txtIP = new System.Windows.Forms.TextBox();
            lblPort = new System.Windows.Forms.Label();
            txtPort = new System.Windows.Forms.TextBox();
            btnOpenFolder = new System.Windows.Forms.Button();
            statusStrip1.SuspendLayout();
            grpInstrument.SuspendLayout();
            SuspendLayout();
            // 
            // btnRoutine1
            // 
            btnRoutine1.Location = new System.Drawing.Point(12, 73);
            btnRoutine1.Name = "btnRoutine1";
            btnRoutine1.Size = new System.Drawing.Size(150, 30);
            btnRoutine1.TabIndex = 0;
            btnRoutine1.Text = "Linear Sweep 1kV";
            btnRoutine1.UseVisualStyleBackColor = true;
            btnRoutine1.Click += btnRoutine3_Click;
            // 
            // btnRoutine2
            // 
            btnRoutine2.Location = new System.Drawing.Point(12, 114);
            btnRoutine2.Name = "btnRoutine2";
            btnRoutine2.Size = new System.Drawing.Size(150, 30);
            btnRoutine2.TabIndex = 1;
            btnRoutine2.Text = "Any Value Resistor with automatic Compliance";
            btnRoutine2.UseVisualStyleBackColor = true;
            btnRoutine2.Click += btnRoutine2_Click;
            // 
            // btnRoutine3
            // 
            btnRoutine3.Location = new System.Drawing.Point(12, 157);
            btnRoutine3.Name = "btnRoutine3";
            btnRoutine3.Size = new System.Drawing.Size(150, 30);
            btnRoutine3.TabIndex = 2;
            btnRoutine3.Text = "Bipolar IV Sweep";
            btnRoutine3.UseVisualStyleBackColor = true;
            btnRoutine3.Click += btnRoutine3_Click;
            // 
            // btnRoutine4
            // 
            btnRoutine4.Location = new System.Drawing.Point(12, 193);
            btnRoutine4.Name = "btnRoutine4";
            btnRoutine4.Size = new System.Drawing.Size(150, 30);
            btnRoutine4.TabIndex = 3;
            btnRoutine4.Text = "Pulsed IV Sweep";
            btnRoutine4.UseVisualStyleBackColor = true;
            btnRoutine4.Click += btnRoutine4_Click;
            // 
            // btnRoutine5
            // 
            btnRoutine5.Location = new System.Drawing.Point(12, 233);
            btnRoutine5.Name = "btnRoutine5";
            btnRoutine5.Size = new System.Drawing.Size(150, 30);
            btnRoutine5.TabIndex = 4;
            btnRoutine5.Text = "Delta Mode Resistance";
            btnRoutine5.UseVisualStyleBackColor = true;
            btnRoutine5.Click += btnRoutine5_Click;
            // 
            // btnRoutine6
            // 
            btnRoutine6.Location = new System.Drawing.Point(12, 273);
            btnRoutine6.Name = "btnRoutine6";
            btnRoutine6.Size = new System.Drawing.Size(150, 30);
            btnRoutine6.TabIndex = 5;
            btnRoutine6.Text = "Drift at Constant V";
            btnRoutine6.UseVisualStyleBackColor = true;
            btnRoutine6.Click += btnRoutine6_Click;
            // 
            // btnRoutine7
            // 
            btnRoutine7.Location = new System.Drawing.Point(12, 313);
            btnRoutine7.Name = "btnRoutine7";
            btnRoutine7.Size = new System.Drawing.Size(150, 30);
            btnRoutine7.TabIndex = 6;
            btnRoutine7.Text = "Noise at 0V";
            btnRoutine7.UseVisualStyleBackColor = true;
            btnRoutine7.Click += btnRoutine7_Click;
            // 
            // btnRoutine8
            // 
            btnRoutine8.Location = new System.Drawing.Point(12, 353);
            btnRoutine8.Name = "btnRoutine8";
            btnRoutine8.Size = new System.Drawing.Size(150, 30);
            btnRoutine8.TabIndex = 7;
            btnRoutine8.Text = "Voltage Log";
            btnRoutine8.UseVisualStyleBackColor = true;
            btnRoutine8.Click += btnRoutine8_Click;
            // 
            // btnRoutine9
            // 
            btnRoutine9.Location = new System.Drawing.Point(12, 393);
            btnRoutine9.Name = "btnRoutine9";
            btnRoutine9.Size = new System.Drawing.Size(150, 30);
            btnRoutine9.TabIndex = 8;
            btnRoutine9.Text = "R vs Power";
            btnRoutine9.UseVisualStyleBackColor = true;
            btnRoutine9.Click += btnRoutine9_Click;
            // 
            // btnRoutine10
            // 
            btnRoutine10.Location = new System.Drawing.Point(12, 433);
            btnRoutine10.Name = "btnRoutine10";
            btnRoutine10.Size = new System.Drawing.Size(150, 30);
            btnRoutine10.TabIndex = 9;
            btnRoutine10.Text = "Threshold Finder";
            btnRoutine10.UseVisualStyleBackColor = true;
            btnRoutine10.Click += btnRoutine10_Click;
            // 
            // txtResistor
            // 
            txtResistor.Location = new System.Drawing.Point(273, 116);
            txtResistor.Name = "txtResistor";
            txtResistor.Size = new System.Drawing.Size(100, 27);
            txtResistor.TabIndex = 11;
            txtResistor.Text = "9100";
            txtResistor.TextChanged += txtResistor_TextChanged;
            // 
            // lblR
            // 
            lblR.AutoSize = true;
            lblR.Location = new System.Drawing.Point(178, 119);
            lblR.Name = "lblR";
            lblR.Size = new System.Drawing.Size(89, 20);
            lblR.TabIndex = 12;
            lblR.Text = "Resistor (Ω):";
            // 
            // txtStatus
            // 
            txtStatus.Location = new System.Drawing.Point(200, 310);
            txtStatus.Multiline = true;
            txtStatus.Name = "txtStatus";
            txtStatus.ReadOnly = true;
            txtStatus.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtStatus.Size = new System.Drawing.Size(360, 100);
            txtStatus.TabIndex = 13;
            // 
            // progressBar1
            // 
            progressBar1.Location = new System.Drawing.Point(200, 270);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new System.Drawing.Size(360, 20);
            progressBar1.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            progressBar1.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = System.Drawing.SystemColors.Info;
            label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            label1.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label1.ForeColor = System.Drawing.SystemColors.Highlight;
            label1.Location = new System.Drawing.Point(12, 34);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(171, 26);
            label1.TabIndex = 15;
            label1.Text = " Select Routine";
            label1.Click += label1_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { statusLabel, statusProgress, toolStripStatusLabel1 });
            statusStrip1.Location = new System.Drawing.Point(0, 478);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new System.Drawing.Size(862, 26);
            statusStrip1.TabIndex = 16;
            // 
            // statusLabel
            // 
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new System.Drawing.Size(50, 20);
            statusLabel.Text = "Ready";
            // 
            // statusProgress
            // 
            statusProgress.Name = "statusProgress";
            statusProgress.Size = new System.Drawing.Size(100, 18);
            statusProgress.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            statusProgress.Visible = false;
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new System.Drawing.Size(49, 20);
            toolStripStatusLabel1.Text = "Status";
            toolStripStatusLabel1.Click += toolStripStatusLabel1_Click;
            // 
            // grpInstrument
            // 
            grpInstrument.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            grpInstrument.Controls.Add(lblIP);
            grpInstrument.Controls.Add(txtIP);
            grpInstrument.Controls.Add(lblPort);
            grpInstrument.Controls.Add(txtPort);
            grpInstrument.Controls.Add(btnOpenFolder);
            grpInstrument.Location = new System.Drawing.Point(448, 33);
            grpInstrument.Name = "grpInstrument";
            grpInstrument.Size = new System.Drawing.Size(329, 110);
            grpInstrument.TabIndex = 17;
            grpInstrument.TabStop = false;
            grpInstrument.Text = "Instrument";
            // 
            // lblIP
            // 
            lblIP.AutoSize = true;
            lblIP.Location = new System.Drawing.Point(15, 28);
            lblIP.Name = "lblIP";
            lblIP.Size = new System.Drawing.Size(24, 20);
            lblIP.TabIndex = 0;
            lblIP.Text = "IP:";
            // 
            // txtIP
            // 
            txtIP.Location = new System.Drawing.Point(60, 24);
            txtIP.Name = "txtIP";
            txtIP.Size = new System.Drawing.Size(170, 27);
            txtIP.TabIndex = 1;
            txtIP.Text = "192.168.1.237";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new System.Drawing.Point(15, 60);
            lblPort.Name = "lblPort";
            lblPort.Size = new System.Drawing.Size(38, 20);
            lblPort.TabIndex = 2;
            lblPort.Text = "Port:";
            // 
            // txtPort
            // 
            txtPort.Location = new System.Drawing.Point(60, 56);
            txtPort.Name = "txtPort";
            txtPort.Size = new System.Drawing.Size(80, 27);
            txtPort.TabIndex = 3;
            txtPort.Text = "5025";
            // 
            // btnOpenFolder
            // 
            btnOpenFolder.Location = new System.Drawing.Point(150, 56);
            btnOpenFolder.Name = "btnOpenFolder";
            btnOpenFolder.Size = new System.Drawing.Size(170, 28);
            btnOpenFolder.TabIndex = 4;
            btnOpenFolder.Text = "Open Output Folder";
            btnOpenFolder.Click += btnOpenFolder_Click;
            // 
            // Form1
            // 
            ClientSize = new System.Drawing.Size(862, 504);
            Controls.Add(label1);
            Controls.Add(btnRoutine1);
            Controls.Add(btnRoutine2);
            Controls.Add(btnRoutine3);
            Controls.Add(btnRoutine4);
            Controls.Add(btnRoutine5);
            Controls.Add(btnRoutine6);
            Controls.Add(btnRoutine7);
            Controls.Add(btnRoutine8);
            Controls.Add(btnRoutine9);
            Controls.Add(btnRoutine10);
            Controls.Add(txtResistor);
            Controls.Add(lblR);
            Controls.Add(txtStatus);
            Controls.Add(progressBar1);
            Controls.Add(statusStrip1);
            Controls.Add(grpInstrument);
            ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            Name = "Form1";
            Text = "SMU UI";
            Load += Form1_Load;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            grpInstrument.ResumeLayout(false);
            grpInstrument.PerformLayout();
            ResumeLayout(false);
            PerformLayout();


        }


        #endregion

        private System.Windows.Forms.TextBox txtResistor;
        private System.Windows.Forms.Button btnRoutine1;
        private System.Windows.Forms.Button btnRoutine2;
        private System.Windows.Forms.Button btnRoutine3;
        private System.Windows.Forms.Button btnRoutine4;
        private System.Windows.Forms.Button btnRoutine5;
        private System.Windows.Forms.Button btnRoutine6;
        private System.Windows.Forms.Button btnRoutine7;
        private System.Windows.Forms.Button btnRoutine8;
        private System.Windows.Forms.Button btnRoutine9;
        private System.Windows.Forms.Button btnRoutine10;
        private System.Windows.Forms.Label lblR;
        private System.Windows.Forms.TextBox txtStatus;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.ToolStripProgressBar statusProgress;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.GroupBox grpInstrument;
        private System.Windows.Forms.Label lblIP;
        private System.Windows.Forms.TextBox txtIP;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Button btnOpenFolder;
    }

}