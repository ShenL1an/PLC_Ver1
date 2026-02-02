namespace PLC_ver1
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            label15 = new Label();
            tbShow = new TextBox();
            ioTimer = new System.Windows.Forms.Timer(components);
            button1 = new Button();
            button2 = new Button();
            suckerTimer = new System.Windows.Forms.Timer(components);
            tbTestMsg = new TextBox();
            button3 = new Button();
            btn_PLCRead = new Button();
            tbCount = new TextBox();
            errorTimer = new System.Windows.Forms.Timer(components);
            tbPar = new TextBox();
            SuspendLayout();
            // 
            // label15
            // 
            label15.Font = new Font("Microsoft JhengHei UI", 14F);
            label15.Location = new Point(88, -1);
            label15.Name = "label15";
            label15.Size = new Size(104, 25);
            label15.TabIndex = 35;
            label15.Text = "現況";
            label15.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tbShow
            // 
            tbShow.Location = new Point(24, 24);
            tbShow.Multiline = true;
            tbShow.Name = "tbShow";
            tbShow.ReadOnly = true;
            tbShow.ScrollBars = ScrollBars.Both;
            tbShow.Size = new Size(234, 399);
            tbShow.TabIndex = 34;
            // 
            // button1
            // 
            button1.Location = new Point(279, 229);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 37;
            button1.Text = "模擬到達";
            button1.UseVisualStyleBackColor = true;
            button1.Visible = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(279, 327);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 38;
            button2.Text = "模擬吸盤";
            button2.UseVisualStyleBackColor = true;
            button2.Visible = false;
            button2.Click += button2_Click;
            // 
            // tbTestMsg
            // 
            tbTestMsg.Location = new Point(670, 24);
            tbTestMsg.Multiline = true;
            tbTestMsg.Name = "tbTestMsg";
            tbTestMsg.ReadOnly = true;
            tbTestMsg.Size = new Size(234, 399);
            tbTestMsg.TabIndex = 39;
            // 
            // button3
            // 
            button3.Location = new Point(279, 106);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 40;
            button3.Text = "模擬拿棧板";
            button3.UseVisualStyleBackColor = true;
            button3.Visible = false;
            button3.Click += button3_Click;
            // 
            // btn_PLCRead
            // 
            btn_PLCRead.Location = new Point(97, 433);
            btn_PLCRead.Name = "btn_PLCRead";
            btn_PLCRead.Size = new Size(75, 23);
            btn_PLCRead.TabIndex = 41;
            btn_PLCRead.Text = "讀取資訊";
            btn_PLCRead.UseVisualStyleBackColor = true;
            btn_PLCRead.Click += btn_PLCRead_Click;
            // 
            // tbCount
            // 
            tbCount.Location = new Point(419, 24);
            tbCount.Multiline = true;
            tbCount.Name = "tbCount";
            tbCount.ReadOnly = true;
            tbCount.Size = new Size(234, 399);
            tbCount.TabIndex = 42;
            // 
            // errorTimer
            // 
            errorTimer.Interval = 3000;
            // 
            // tbPar
            // 
            tbPar.Location = new Point(264, 24);
            tbPar.Multiline = true;
            tbPar.Name = "tbPar";
            tbPar.ReadOnly = true;
            tbPar.Size = new Size(149, 399);
            tbPar.TabIndex = 43;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(932, 492);
            Controls.Add(tbPar);
            Controls.Add(tbCount);
            Controls.Add(btn_PLCRead);
            Controls.Add(button3);
            Controls.Add(tbTestMsg);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label15);
            Controls.Add(tbShow);
            Name = "MainForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label15;
        private TextBox tbShow;
        private System.Windows.Forms.Timer ioTimer;
        private Button button1;
        private Button button2;
        private System.Windows.Forms.Timer suckerTimer;
        private TextBox tbTestMsg;
        private Button button3;
        private Button btn_PLCRead;
        private TextBox tbCount;
        private System.Windows.Forms.Timer errorTimer;
        private TextBox tbPar;
    }
}
