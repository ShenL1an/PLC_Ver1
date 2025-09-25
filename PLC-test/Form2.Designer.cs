namespace PLC_test
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label15 = new Label();
            tbShow = new TextBox();
            btn_Read = new Button();
            SuspendLayout();
            // 
            // label15
            // 
            label15.Font = new Font("Microsoft JhengHei UI", 14F);
            label15.Location = new Point(119, 9);
            label15.Name = "label15";
            label15.Size = new Size(104, 25);
            label15.TabIndex = 35;
            label15.Text = "現況";
            label15.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tbShow
            // 
            tbShow.Location = new Point(55, 34);
            tbShow.Multiline = true;
            tbShow.Name = "tbShow";
            tbShow.ReadOnly = true;
            tbShow.Size = new Size(234, 399);
            tbShow.TabIndex = 34;
            // 
            // btn_Read
            // 
            btn_Read.Location = new Point(132, 450);
            btn_Read.Name = "btn_Read";
            btn_Read.Size = new Size(75, 23);
            btn_Read.TabIndex = 36;
            btn_Read.Text = "讀取";
            btn_Read.UseVisualStyleBackColor = true;
            btn_Read.Click += btn_Read_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(362, 494);
            Controls.Add(btn_Read);
            Controls.Add(label15);
            Controls.Add(tbShow);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label15;
        private TextBox tbShow;
        private Button btn_Read;
    }
}