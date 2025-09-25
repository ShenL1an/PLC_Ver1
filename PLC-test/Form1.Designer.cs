namespace PLC_test
{
    partial class Form1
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
            label1 = new Label();
            outRow = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            outColumn = new TextBox();
            outLevel = new TextBox();
            tbLastOut1Level = new TextBox();
            tbLastOut1Column = new TextBox();
            tbLastOut1Row = new TextBox();
            label6 = new Label();
            label7 = new Label();
            inLevel = new TextBox();
            inColumn = new TextBox();
            inRow = new TextBox();
            tbLastOut2Level = new TextBox();
            tbLastOut2Column = new TextBox();
            tbLastOut2Row = new TextBox();
            btnExecute = new Button();
            ioTimer = new System.Windows.Forms.Timer(components);
            labCar1Active = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            labCar2Active = new Label();
            labCar2Arrive = new Label();
            label14 = new Label();
            labCar1Arrive = new Label();
            label11 = new Label();
            labError = new Label();
            userInput = new GroupBox();
            btnConfirm = new Button();
            gbMat = new GroupBox();
            rabMat2 = new RadioButton();
            rabMat1 = new RadioButton();
            mThickness = new TextBox();
            label13 = new Label();
            gbCar = new GroupBox();
            rabCar2 = new RadioButton();
            rabCar1 = new RadioButton();
            carStatus = new GroupBox();
            labSucking = new Label();
            labFinish = new Label();
            btnSuckerStart = new Button();
            label12 = new Label();
            labPcUsing = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            suckerTimer = new System.Windows.Forms.Timer(components);
            btnTest1 = new Button();
            btnTest2 = new Button();
            tbShow = new TextBox();
            label15 = new Label();
            userInput.SuspendLayout();
            gbMat.SuspendLayout();
            gbCar.SuspendLayout();
            carStatus.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Microsoft JhengHei UI", 14F);
            label1.Location = new Point(16, 51);
            label1.Name = "label1";
            label1.Size = new Size(90, 25);
            label1.TabIndex = 0;
            label1.Text = "取出";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // outRow
            // 
            outRow.Location = new Point(112, 53);
            outRow.Name = "outRow";
            outRow.Size = new Size(57, 23);
            outRow.TabIndex = 1;
            outRow.KeyPress += input_OnlyNumberCheck;
            // 
            // label2
            // 
            label2.Enabled = false;
            label2.Font = new Font("Microsoft JhengHei UI", 14F);
            label2.Location = new Point(457, 55);
            label2.Name = "label2";
            label2.Size = new Size(104, 25);
            label2.TabIndex = 2;
            label2.Text = "上次取(一)";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Font = new Font("Microsoft JhengHei UI", 14F);
            label3.Location = new Point(112, 12);
            label3.Name = "label3";
            label3.Size = new Size(57, 25);
            label3.TabIndex = 3;
            label3.Text = "列";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.Font = new Font("Microsoft JhengHei UI", 14F);
            label4.Location = new Point(194, 12);
            label4.Name = "label4";
            label4.Size = new Size(57, 25);
            label4.TabIndex = 4;
            label4.Text = "行";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.Font = new Font("Microsoft JhengHei UI", 14F);
            label5.Location = new Point(277, 12);
            label5.Name = "label5";
            label5.Size = new Size(57, 25);
            label5.TabIndex = 5;
            label5.Text = "層";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // outColumn
            // 
            outColumn.Location = new Point(194, 53);
            outColumn.Name = "outColumn";
            outColumn.Size = new Size(57, 23);
            outColumn.TabIndex = 2;
            outColumn.KeyPress += input_OnlyNumberCheck;
            // 
            // outLevel
            // 
            outLevel.Location = new Point(277, 53);
            outLevel.Name = "outLevel";
            outLevel.Size = new Size(57, 23);
            outLevel.TabIndex = 3;
            outLevel.KeyPress += input_OnlyNumberCheck;
            // 
            // tbLastOut1Level
            // 
            tbLastOut1Level.Enabled = false;
            tbLastOut1Level.Location = new Point(732, 55);
            tbLastOut1Level.Name = "tbLastOut1Level";
            tbLastOut1Level.Size = new Size(57, 23);
            tbLastOut1Level.TabIndex = 9;
            tbLastOut1Level.KeyPress += input_OnlyNumberCheck;
            // 
            // tbLastOut1Column
            // 
            tbLastOut1Column.Enabled = false;
            tbLastOut1Column.Location = new Point(649, 55);
            tbLastOut1Column.Name = "tbLastOut1Column";
            tbLastOut1Column.Size = new Size(57, 23);
            tbLastOut1Column.TabIndex = 8;
            tbLastOut1Column.KeyPress += input_OnlyNumberCheck;
            // 
            // tbLastOut1Row
            // 
            tbLastOut1Row.Enabled = false;
            tbLastOut1Row.Location = new Point(567, 55);
            tbLastOut1Row.Name = "tbLastOut1Row";
            tbLastOut1Row.Size = new Size(57, 23);
            tbLastOut1Row.TabIndex = 7;
            tbLastOut1Row.KeyPress += input_OnlyNumberCheck;
            // 
            // label6
            // 
            label6.Font = new Font("Microsoft JhengHei UI", 14F);
            label6.Location = new Point(471, 24);
            label6.Name = "label6";
            label6.Size = new Size(90, 25);
            label6.TabIndex = 7;
            label6.Text = "存入";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            label6.Visible = false;
            // 
            // label7
            // 
            label7.Enabled = false;
            label7.Font = new Font("Microsoft JhengHei UI", 14F);
            label7.Location = new Point(457, 84);
            label7.Name = "label7";
            label7.Size = new Size(104, 25);
            label7.TabIndex = 8;
            label7.Text = "上次取(二)";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // inLevel
            // 
            inLevel.Enabled = false;
            inLevel.Location = new Point(732, 24);
            inLevel.Name = "inLevel";
            inLevel.Size = new Size(57, 23);
            inLevel.TabIndex = 6;
            inLevel.Visible = false;
            inLevel.KeyPress += input_OnlyNumberCheck;
            // 
            // inColumn
            // 
            inColumn.Enabled = false;
            inColumn.Location = new Point(649, 24);
            inColumn.Name = "inColumn";
            inColumn.Size = new Size(57, 23);
            inColumn.TabIndex = 5;
            inColumn.Visible = false;
            inColumn.KeyPress += input_OnlyNumberCheck;
            // 
            // inRow
            // 
            inRow.Enabled = false;
            inRow.Location = new Point(567, 24);
            inRow.Name = "inRow";
            inRow.Size = new Size(57, 23);
            inRow.TabIndex = 4;
            inRow.Visible = false;
            inRow.KeyPress += input_OnlyNumberCheck;
            // 
            // tbLastOut2Level
            // 
            tbLastOut2Level.Enabled = false;
            tbLastOut2Level.Location = new Point(732, 84);
            tbLastOut2Level.Name = "tbLastOut2Level";
            tbLastOut2Level.Size = new Size(57, 23);
            tbLastOut2Level.TabIndex = 12;
            tbLastOut2Level.KeyPress += input_OnlyNumberCheck;
            // 
            // tbLastOut2Column
            // 
            tbLastOut2Column.Enabled = false;
            tbLastOut2Column.Location = new Point(649, 84);
            tbLastOut2Column.Name = "tbLastOut2Column";
            tbLastOut2Column.Size = new Size(57, 23);
            tbLastOut2Column.TabIndex = 11;
            tbLastOut2Column.KeyPress += input_OnlyNumberCheck;
            // 
            // tbLastOut2Row
            // 
            tbLastOut2Row.Enabled = false;
            tbLastOut2Row.Location = new Point(567, 84);
            tbLastOut2Row.Name = "tbLastOut2Row";
            tbLastOut2Row.Size = new Size(57, 23);
            tbLastOut2Row.TabIndex = 10;
            tbLastOut2Row.KeyPress += input_OnlyNumberCheck;
            // 
            // btnExecute
            // 
            btnExecute.Enabled = false;
            btnExecute.Location = new Point(320, 228);
            btnExecute.Name = "btnExecute";
            btnExecute.Size = new Size(75, 23);
            btnExecute.TabIndex = 13;
            btnExecute.Text = "執行";
            btnExecute.UseVisualStyleBackColor = true;
            btnExecute.Click += execute_Click;
            // 
            // labCar1Active
            // 
            labCar1Active.BackColor = SystemColors.Control;
            labCar1Active.BorderStyle = BorderStyle.Fixed3D;
            labCar1Active.Font = new Font("Microsoft JhengHei UI", 14F);
            labCar1Active.Location = new Point(146, 60);
            labCar1Active.Name = "labCar1Active";
            labCar1Active.Size = new Size(15, 14);
            labCar1Active.TabIndex = 15;
            labCar1Active.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            label8.Font = new Font("Microsoft JhengHei UI", 14F);
            label8.Location = new Point(125, 24);
            label8.Name = "label8";
            label8.Size = new Size(57, 25);
            label8.TabIndex = 16;
            label8.Text = "車一";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            label9.Font = new Font("Microsoft JhengHei UI", 14F);
            label9.Location = new Point(187, 24);
            label9.Name = "label9";
            label9.Size = new Size(57, 25);
            label9.TabIndex = 17;
            label9.Text = "車二";
            label9.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            label10.Font = new Font("Microsoft JhengHei UI", 12F);
            label10.Location = new Point(8, 59);
            label10.Name = "label10";
            label10.Size = new Size(60, 19);
            label10.TabIndex = 18;
            label10.Text = "啟動中";
            label10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labCar2Active
            // 
            labCar2Active.BackColor = SystemColors.Control;
            labCar2Active.BorderStyle = BorderStyle.Fixed3D;
            labCar2Active.Font = new Font("Microsoft JhengHei UI", 14F);
            labCar2Active.Location = new Point(206, 60);
            labCar2Active.Name = "labCar2Active";
            labCar2Active.Size = new Size(15, 14);
            labCar2Active.TabIndex = 19;
            labCar2Active.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labCar2Arrive
            // 
            labCar2Arrive.BackColor = SystemColors.Control;
            labCar2Arrive.BorderStyle = BorderStyle.Fixed3D;
            labCar2Arrive.Font = new Font("Microsoft JhengHei UI", 14F);
            labCar2Arrive.Location = new Point(206, 98);
            labCar2Arrive.Name = "labCar2Arrive";
            labCar2Arrive.Size = new Size(15, 14);
            labCar2Arrive.TabIndex = 23;
            labCar2Arrive.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label14
            // 
            label14.Font = new Font("Microsoft JhengHei UI", 12F);
            label14.Location = new Point(6, 95);
            label14.Name = "label14";
            label14.Size = new Size(111, 19);
            label14.TabIndex = 22;
            label14.Text = "到達吸盤位置";
            label14.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labCar1Arrive
            // 
            labCar1Arrive.BackColor = SystemColors.Control;
            labCar1Arrive.BorderStyle = BorderStyle.Fixed3D;
            labCar1Arrive.Font = new Font("Microsoft JhengHei UI", 14F);
            labCar1Arrive.Location = new Point(146, 98);
            labCar1Arrive.Name = "labCar1Arrive";
            labCar1Arrive.Size = new Size(15, 14);
            labCar1Arrive.TabIndex = 21;
            labCar1Arrive.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label11
            // 
            label11.Font = new Font("Microsoft JhengHei UI", 14F);
            label11.Location = new Point(409, 268);
            label11.Name = "label11";
            label11.Size = new Size(57, 25);
            label11.TabIndex = 25;
            label11.Text = "異常";
            label11.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labError
            // 
            labError.BackColor = SystemColors.Control;
            labError.BorderStyle = BorderStyle.Fixed3D;
            labError.Font = new Font("Microsoft JhengHei UI", 14F);
            labError.Location = new Point(430, 304);
            labError.Name = "labError";
            labError.Size = new Size(15, 14);
            labError.TabIndex = 24;
            labError.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // userInput
            // 
            userInput.Controls.Add(btnConfirm);
            userInput.Controls.Add(gbMat);
            userInput.Controls.Add(mThickness);
            userInput.Controls.Add(label13);
            userInput.Controls.Add(label1);
            userInput.Controls.Add(outRow);
            userInput.Controls.Add(label3);
            userInput.Controls.Add(label4);
            userInput.Controls.Add(label5);
            userInput.Controls.Add(outColumn);
            userInput.Controls.Add(outLevel);
            userInput.Controls.Add(btnExecute);
            userInput.Controls.Add(gbCar);
            userInput.Location = new Point(9, 3);
            userInput.Name = "userInput";
            userInput.Size = new Size(442, 259);
            userInput.TabIndex = 26;
            userInput.TabStop = false;
            // 
            // btnConfirm
            // 
            btnConfirm.Location = new Point(231, 228);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(75, 23);
            btnConfirm.TabIndex = 33;
            btnConfirm.Text = "確認";
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // gbMat
            // 
            gbMat.Controls.Add(rabMat2);
            gbMat.Controls.Add(rabMat1);
            gbMat.Location = new Point(178, 92);
            gbMat.Name = "gbMat";
            gbMat.Size = new Size(140, 55);
            gbMat.TabIndex = 32;
            gbMat.TabStop = false;
            gbMat.Text = "板材";
            // 
            // rabMat2
            // 
            rabMat2.AutoSize = true;
            rabMat2.Location = new Point(77, 22);
            rabMat2.Name = "rabMat2";
            rabMat2.Size = new Size(51, 19);
            rabMat2.TabIndex = 31;
            rabMat2.TabStop = true;
            rabMat2.Text = "5*10";
            rabMat2.UseVisualStyleBackColor = true;
            // 
            // rabMat1
            // 
            rabMat1.AutoSize = true;
            rabMat1.Location = new Point(16, 22);
            rabMat1.Name = "rabMat1";
            rabMat1.Size = new Size(44, 19);
            rabMat1.TabIndex = 30;
            rabMat1.TabStop = true;
            rabMat1.Text = "4*8";
            rabMat1.UseVisualStyleBackColor = true;
            // 
            // mThickness
            // 
            mThickness.Location = new Point(104, 150);
            mThickness.Name = "mThickness";
            mThickness.Size = new Size(57, 23);
            mThickness.TabIndex = 13;
            mThickness.KeyPress += input_OnlyNumberCheck;
            // 
            // label13
            // 
            label13.Font = new Font("Microsoft JhengHei UI", 14F);
            label13.Location = new Point(8, 150);
            label13.Name = "label13";
            label13.Size = new Size(90, 25);
            label13.TabIndex = 30;
            label13.Text = "板厚 :";
            label13.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbCar
            // 
            gbCar.Controls.Add(rabCar2);
            gbCar.Controls.Add(rabCar1);
            gbCar.Location = new Point(21, 92);
            gbCar.Name = "gbCar";
            gbCar.Size = new Size(140, 55);
            gbCar.TabIndex = 31;
            gbCar.TabStop = false;
            gbCar.Text = "車";
            // 
            // rabCar2
            // 
            rabCar2.AutoSize = true;
            rabCar2.Location = new Point(77, 22);
            rabCar2.Name = "rabCar2";
            rabCar2.Size = new Size(44, 19);
            rabCar2.TabIndex = 31;
            rabCar2.TabStop = true;
            rabCar2.Text = "車2";
            rabCar2.UseVisualStyleBackColor = true;
            // 
            // rabCar1
            // 
            rabCar1.AutoSize = true;
            rabCar1.Location = new Point(16, 22);
            rabCar1.Name = "rabCar1";
            rabCar1.Size = new Size(44, 19);
            rabCar1.TabIndex = 30;
            rabCar1.TabStop = true;
            rabCar1.Text = "車1";
            rabCar1.UseVisualStyleBackColor = true;
            // 
            // carStatus
            // 
            carStatus.Controls.Add(labSucking);
            carStatus.Controls.Add(labFinish);
            carStatus.Controls.Add(btnSuckerStart);
            carStatus.Controls.Add(label14);
            carStatus.Controls.Add(labCar1Active);
            carStatus.Controls.Add(label8);
            carStatus.Controls.Add(labCar2Arrive);
            carStatus.Controls.Add(label9);
            carStatus.Controls.Add(label10);
            carStatus.Controls.Add(labCar1Arrive);
            carStatus.Controls.Add(labCar2Active);
            carStatus.Location = new Point(9, 268);
            carStatus.Name = "carStatus";
            carStatus.Size = new Size(268, 285);
            carStatus.TabIndex = 27;
            carStatus.TabStop = false;
            // 
            // labSucking
            // 
            labSucking.Font = new Font("Microsoft JhengHei UI", 12F);
            labSucking.Location = new Point(51, 168);
            labSucking.Name = "labSucking";
            labSucking.Size = new Size(131, 42);
            labSucking.TabIndex = 32;
            labSucking.Text = "吸盤作用中";
            labSucking.TextAlign = ContentAlignment.MiddleCenter;
            labSucking.Visible = false;
            // 
            // labFinish
            // 
            labFinish.Font = new Font("Microsoft JhengHei UI", 12F);
            labFinish.Location = new Point(0, 228);
            labFinish.Name = "labFinish";
            labFinish.Size = new Size(111, 19);
            labFinish.TabIndex = 31;
            labFinish.Text = "已完成:";
            labFinish.TextAlign = ContentAlignment.MiddleCenter;
            labFinish.Visible = false;
            // 
            // btnSuckerStart
            // 
            btnSuckerStart.Enabled = false;
            btnSuckerStart.Location = new Point(146, 129);
            btnSuckerStart.Name = "btnSuckerStart";
            btnSuckerStart.Size = new Size(75, 23);
            btnSuckerStart.TabIndex = 30;
            btnSuckerStart.Text = "吸料";
            btnSuckerStart.UseVisualStyleBackColor = true;
            btnSuckerStart.Click += btnSuckerStart_Click;
            // 
            // label12
            // 
            label12.Font = new Font("Microsoft JhengHei UI", 14F);
            label12.Location = new Point(286, 268);
            label12.Name = "label12";
            label12.Size = new Size(97, 25);
            label12.TabIndex = 29;
            label12.Text = "PC使用中";
            label12.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labPcUsing
            // 
            labPcUsing.BackColor = SystemColors.Control;
            labPcUsing.BorderStyle = BorderStyle.Fixed3D;
            labPcUsing.Font = new Font("Microsoft JhengHei UI", 14F);
            labPcUsing.Location = new Point(328, 304);
            labPcUsing.Name = "labPcUsing";
            labPcUsing.Size = new Size(15, 14);
            labPcUsing.TabIndex = 28;
            labPcUsing.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnTest1
            // 
            btnTest1.Location = new Point(298, 362);
            btnTest1.Name = "btnTest1";
            btnTest1.Size = new Size(75, 23);
            btnTest1.TabIndex = 30;
            btnTest1.Text = "模擬到達";
            btnTest1.UseVisualStyleBackColor = true;
            btnTest1.Click += btnTest1_Click;
            // 
            // btnTest2
            // 
            btnTest2.Location = new Point(289, 495);
            btnTest2.Name = "btnTest2";
            btnTest2.Size = new Size(94, 23);
            btnTest2.TabIndex = 31;
            btnTest2.Text = "模擬吸盤完成";
            btnTest2.UseVisualStyleBackColor = true;
            btnTest2.Click += btnTest2_Click;
            // 
            // tbShow
            // 
            tbShow.Location = new Point(538, 153);
            tbShow.Multiline = true;
            tbShow.Name = "tbShow";
            tbShow.ReadOnly = true;
            tbShow.Size = new Size(234, 399);
            tbShow.TabIndex = 32;
            // 
            // label15
            // 
            label15.Font = new Font("Microsoft JhengHei UI", 14F);
            label15.Location = new Point(602, 128);
            label15.Name = "label15";
            label15.Size = new Size(104, 25);
            label15.TabIndex = 33;
            label15.Text = "現況";
            label15.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(889, 584);
            Controls.Add(label15);
            Controls.Add(tbShow);
            Controls.Add(btnTest2);
            Controls.Add(inLevel);
            Controls.Add(btnTest1);
            Controls.Add(label12);
            Controls.Add(labPcUsing);
            Controls.Add(carStatus);
            Controls.Add(label11);
            Controls.Add(label2);
            Controls.Add(labError);
            Controls.Add(userInput);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(inRow);
            Controls.Add(inColumn);
            Controls.Add(tbLastOut2Row);
            Controls.Add(tbLastOut2Level);
            Controls.Add(tbLastOut1Row);
            Controls.Add(tbLastOut1Level);
            Controls.Add(tbLastOut1Column);
            Controls.Add(tbLastOut2Column);
            Name = "Form1";
            Text = "Form1";
            userInput.ResumeLayout(false);
            userInput.PerformLayout();
            gbMat.ResumeLayout(false);
            gbMat.PerformLayout();
            gbCar.ResumeLayout(false);
            gbCar.PerformLayout();
            carStatus.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox outRow;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox outColumn;
        private TextBox outLevel;
        private TextBox tbLastOut1Level;
        private TextBox tbLastOut1Column;
        private TextBox tbLastOut1Row;
        private Label label6;
        private Label label7;
        private TextBox inLevel;
        private TextBox inColumn;
        private TextBox inRow;
        private TextBox tbLastOut2Level;
        private TextBox tbLastOut2Column;
        private TextBox tbLastOut2Row;
        private Button btnExecute;
        private System.Windows.Forms.Timer ioTimer;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label14;
        private System.Windows.Forms.Timer timer2;
        public Label labCar1Active;
        public Label labCar2Active;
        public Label labCar2Arrive;
        public Label labCar1Arrive;
        private Label label11;
        public Label labError;
        private GroupBox userInput;
        private GroupBox carStatus;
        private Label label12;
        public Label labPcUsing;
        private TextBox mThickness;
        private Label label13;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button btnSuckerStart;
        private GroupBox gbCar;
        private RadioButton rabCar2;
        private RadioButton rabCar1;
        private GroupBox gbMat;
        private RadioButton rabMat2;
        private RadioButton rabMat1;
        private System.Windows.Forms.Timer suckerTimer;
        public Label labSucking;
        public Label labFinish;
        private Button btnTest1;
        private Button btnTest2;
        private TextBox tbShow;
        private Label label15;
        private Button btnConfirm;
    }
}
