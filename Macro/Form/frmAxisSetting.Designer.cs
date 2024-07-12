namespace Macro
{
    partial class frmAxisSetting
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAxisSetting));
            this.txt_OutputNum = new System.Windows.Forms.TextBox();
            this.Label4 = new System.Windows.Forms.Label();
            this.txt_InputNum = new System.Windows.Forms.TextBox();
            this.Label3 = new System.Windows.Forms.Label();
            this.txt_AxisNum = new System.Windows.Forms.TextBox();
            this.Label2 = new System.Windows.Forms.Label();
            this.DataGrid_Axis = new System.Windows.Forms.DataGridView();
            this.Pan_Bar = new System.Windows.Forms.Panel();
            this.btn_LoadDefault = new System.Windows.Forms.Button();
            this.btn_Test = new System.Windows.Forms.Button();
            this.btn_Return = new System.Windows.Forms.Button();
            this.btn_Save = new System.Windows.Forms.Button();
            this.cob_MotionBoardType = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cob_IOBoardType = new System.Windows.Forms.ComboBox();
            this.txt_StartStNo = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.label7 = new System.Windows.Forms.Label();
            this.cob_BoardSpeed = new System.Windows.Forms.ComboBox();
            this.chk_ParaFileReadMode = new System.Windows.Forms.CheckBox();
            this.txt_PaixIPAddr = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DataGrid_Axis)).BeginInit();
            this.Pan_Bar.SuspendLayout();
            this.SuspendLayout();
            // 
            // txt_OutputNum
            // 
            this.txt_OutputNum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_OutputNum.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_OutputNum.Location = new System.Drawing.Point(426, 7);
            this.txt_OutputNum.Name = "txt_OutputNum";
            this.txt_OutputNum.Size = new System.Drawing.Size(61, 25);
            this.txt_OutputNum.TabIndex = 455;
            this.txt_OutputNum.TabStop = false;
            this.txt_OutputNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Label4
            // 
            this.Label4.BackColor = System.Drawing.Color.Silver;
            this.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Label4.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Label4.Location = new System.Drawing.Point(329, 7);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(96, 25);
            this.Label4.TabIndex = 454;
            this.Label4.Text = "Output Count";
            this.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_InputNum
            // 
            this.txt_InputNum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_InputNum.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_InputNum.Location = new System.Drawing.Point(265, 7);
            this.txt_InputNum.Name = "txt_InputNum";
            this.txt_InputNum.Size = new System.Drawing.Size(61, 25);
            this.txt_InputNum.TabIndex = 453;
            this.txt_InputNum.TabStop = false;
            this.txt_InputNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Label3
            // 
            this.Label3.BackColor = System.Drawing.Color.Silver;
            this.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Label3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Label3.Location = new System.Drawing.Point(168, 7);
            this.Label3.Name = "Label3";
            this.Label3.Size = new System.Drawing.Size(96, 25);
            this.Label3.TabIndex = 452;
            this.Label3.Text = "Input Count";
            this.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_AxisNum
            // 
            this.txt_AxisNum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_AxisNum.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_AxisNum.Location = new System.Drawing.Point(104, 7);
            this.txt_AxisNum.Name = "txt_AxisNum";
            this.txt_AxisNum.Size = new System.Drawing.Size(61, 25);
            this.txt_AxisNum.TabIndex = 241;
            this.txt_AxisNum.TabStop = false;
            this.txt_AxisNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Label2
            // 
            this.Label2.BackColor = System.Drawing.Color.Silver;
            this.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Label2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Label2.Location = new System.Drawing.Point(7, 7);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(96, 25);
            this.Label2.TabIndex = 240;
            this.Label2.Text = "Axis Count";
            this.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DataGrid_Axis
            // 
            this.DataGrid_Axis.AllowUserToAddRows = false;
            this.DataGrid_Axis.AllowUserToDeleteRows = false;
            this.DataGrid_Axis.AllowUserToResizeColumns = false;
            this.DataGrid_Axis.AllowUserToResizeRows = false;
            this.DataGrid_Axis.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DataGrid_Axis.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.DataGrid_Axis.ColumnHeadersHeight = 50;
            this.DataGrid_Axis.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.DataGrid_Axis.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke;
            this.DataGrid_Axis.Location = new System.Drawing.Point(7, 63);
            this.DataGrid_Axis.MultiSelect = false;
            this.DataGrid_Axis.Name = "DataGrid_Axis";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Gray;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DataGrid_Axis.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.DataGrid_Axis.RowHeadersWidth = 40;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            this.DataGrid_Axis.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.DataGrid_Axis.RowTemplate.Height = 23;
            this.DataGrid_Axis.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.DataGrid_Axis.Size = new System.Drawing.Size(1248, 588);
            this.DataGrid_Axis.TabIndex = 717;
            this.DataGrid_Axis.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGrid_Axis_CellClick);
            // 
            // Pan_Bar
            // 
            this.Pan_Bar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Pan_Bar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Pan_Bar.Controls.Add(this.btn_LoadDefault);
            this.Pan_Bar.Controls.Add(this.btn_Test);
            this.Pan_Bar.Controls.Add(this.btn_Return);
            this.Pan_Bar.Controls.Add(this.btn_Save);
            this.Pan_Bar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.Pan_Bar.Location = new System.Drawing.Point(0, 657);
            this.Pan_Bar.Name = "Pan_Bar";
            this.Pan_Bar.Size = new System.Drawing.Size(1258, 75);
            this.Pan_Bar.TabIndex = 718;
            this.Pan_Bar.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel_Paint);
            // 
            // btn_LoadDefault
            // 
            this.btn_LoadDefault.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_LoadDefault.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btn_LoadDefault.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_LoadDefault.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_LoadDefault.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_LoadDefault.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_LoadDefault.ForeColor = System.Drawing.Color.White;
            this.btn_LoadDefault.Image = ((System.Drawing.Image)(resources.GetObject("btn_LoadDefault.Image")));
            this.btn_LoadDefault.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_LoadDefault.Location = new System.Drawing.Point(148, 6);
            this.btn_LoadDefault.Name = "btn_LoadDefault";
            this.btn_LoadDefault.Size = new System.Drawing.Size(134, 60);
            this.btn_LoadDefault.TabIndex = 16;
            this.btn_LoadDefault.TabStop = false;
            this.btn_LoadDefault.Tag = "2";
            this.btn_LoadDefault.Text = "LOAD DEFAULT";
            this.btn_LoadDefault.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_LoadDefault.UseVisualStyleBackColor = false;
            this.btn_LoadDefault.Click += new System.EventHandler(this.btn_LoadDefault_Click);
            // 
            // btn_Test
            // 
            this.btn_Test.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_Test.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btn_Test.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_Test.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Test.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Test.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Test.ForeColor = System.Drawing.Color.White;
            this.btn_Test.Image = ((System.Drawing.Image)(resources.GetObject("btn_Test.Image")));
            this.btn_Test.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Test.Location = new System.Drawing.Point(8, 6);
            this.btn_Test.Name = "btn_Test";
            this.btn_Test.Size = new System.Drawing.Size(134, 60);
            this.btn_Test.TabIndex = 15;
            this.btn_Test.TabStop = false;
            this.btn_Test.Tag = "2";
            this.btn_Test.Text = "AXIS TEST";
            this.btn_Test.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Test.UseVisualStyleBackColor = false;
            this.btn_Test.Click += new System.EventHandler(this.btn_Test_Click);
            // 
            // btn_Return
            // 
            this.btn_Return.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_Return.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btn_Return.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Return.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Return.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Return.ForeColor = System.Drawing.Color.White;
            this.btn_Return.Image = ((System.Drawing.Image)(resources.GetObject("btn_Return.Image")));
            this.btn_Return.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Return.Location = new System.Drawing.Point(1117, 6);
            this.btn_Return.Name = "btn_Return";
            this.btn_Return.Size = new System.Drawing.Size(134, 60);
            this.btn_Return.TabIndex = 10;
            this.btn_Return.Text = "RETURN";
            this.btn_Return.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Return.UseVisualStyleBackColor = false;
            this.btn_Return.Click += new System.EventHandler(this.btn_Return_Click);
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_Save.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btn_Save.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Save.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Save.ForeColor = System.Drawing.Color.White;
            this.btn_Save.Image = ((System.Drawing.Image)(resources.GetObject("btn_Save.Image")));
            this.btn_Save.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Save.Location = new System.Drawing.Point(978, 6);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(134, 60);
            this.btn_Save.TabIndex = 9;
            this.btn_Save.Text = "SAVE";
            this.btn_Save.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // cob_MotionBoardType
            // 
            this.cob_MotionBoardType.FormattingEnabled = true;
            this.cob_MotionBoardType.Items.AddRange(new object[] {
            "AlphaMotion_MotionNet",
            "AlphaMotion_MotionPro",
            "AlphaMotion_MotionComposer",
            "Ajin_ECAT",
            "Paix"});
            this.cob_MotionBoardType.Location = new System.Drawing.Point(143, 35);
            this.cob_MotionBoardType.Name = "cob_MotionBoardType";
            this.cob_MotionBoardType.Size = new System.Drawing.Size(171, 25);
            this.cob_MotionBoardType.TabIndex = 719;
            this.cob_MotionBoardType.Text = "AlphaMotion_MotionNet";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Silver;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label1.Location = new System.Drawing.Point(7, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 25);
            this.label1.TabIndex = 721;
            this.label1.Text = "Motion Board Type";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Silver;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label5.Location = new System.Drawing.Point(317, 35);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 25);
            this.label5.TabIndex = 723;
            this.label5.Text = "I/O Board Type";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cob_IOBoardType
            // 
            this.cob_IOBoardType.FormattingEnabled = true;
            this.cob_IOBoardType.Items.AddRange(new object[] {
            "AlphaMotion_MotionNet",
            "AlphaMotion_DigitalPro",
            "Ajin_ECAT",
            "Paix"});
            this.cob_IOBoardType.Location = new System.Drawing.Point(453, 35);
            this.cob_IOBoardType.Name = "cob_IOBoardType";
            this.cob_IOBoardType.Size = new System.Drawing.Size(171, 25);
            this.cob_IOBoardType.TabIndex = 722;
            this.cob_IOBoardType.Text = "AlphaMotion_MotionNet";
            // 
            // txt_StartStNo
            // 
            this.txt_StartStNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_StartStNo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_StartStNo.Location = new System.Drawing.Point(741, 35);
            this.txt_StartStNo.Name = "txt_StartStNo";
            this.txt_StartStNo.Size = new System.Drawing.Size(61, 25);
            this.txt_StartStNo.TabIndex = 725;
            this.txt_StartStNo.TabStop = false;
            this.txt_StartStNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Silver;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label6.Location = new System.Drawing.Point(627, 35);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(112, 25);
            this.label6.TabIndex = 724;
            this.label6.Text = "I/O Start Station";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Silver;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label7.Location = new System.Drawing.Point(804, 35);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(169, 25);
            this.label7.TabIndex = 727;
            this.label7.Text = "Board Speed (Alpha Only)";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cob_BoardSpeed
            // 
            this.cob_BoardSpeed.FormattingEnabled = true;
            this.cob_BoardSpeed.Items.AddRange(new object[] {
            "2.5Mbps",
            "5Mbps",
            "10Mbps",
            "20Mbps"});
            this.cob_BoardSpeed.Location = new System.Drawing.Point(975, 35);
            this.cob_BoardSpeed.Name = "cob_BoardSpeed";
            this.cob_BoardSpeed.Size = new System.Drawing.Size(79, 25);
            this.cob_BoardSpeed.TabIndex = 726;
            this.cob_BoardSpeed.Text = "20Mbps";
            // 
            // chk_ParaFileReadMode
            // 
            this.chk_ParaFileReadMode.AutoSize = true;
            this.chk_ParaFileReadMode.ForeColor = System.Drawing.Color.White;
            this.chk_ParaFileReadMode.Location = new System.Drawing.Point(503, 9);
            this.chk_ParaFileReadMode.Name = "chk_ParaFileReadMode";
            this.chk_ParaFileReadMode.Size = new System.Drawing.Size(183, 21);
            this.chk_ParaFileReadMode.TabIndex = 728;
            this.chk_ParaFileReadMode.Text = "Parameter File Read Mode";
            this.chk_ParaFileReadMode.UseVisualStyleBackColor = true;
            // 
            // txt_PaixIPAddr
            // 
            this.txt_PaixIPAddr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_PaixIPAddr.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_PaixIPAddr.Location = new System.Drawing.Point(1114, 35);
            this.txt_PaixIPAddr.Name = "txt_PaixIPAddr";
            this.txt_PaixIPAddr.Size = new System.Drawing.Size(141, 25);
            this.txt_PaixIPAddr.TabIndex = 730;
            this.txt_PaixIPAddr.TabStop = false;
            this.txt_PaixIPAddr.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Silver;
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label8.Location = new System.Drawing.Point(1056, 35);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(57, 25);
            this.label8.TabIndex = 729;
            this.label8.Text = "IP (Paix)";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmAxisSetting
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(1258, 732);
            this.ControlBox = false;
            this.Controls.Add(this.txt_PaixIPAddr);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.chk_ParaFileReadMode);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cob_BoardSpeed);
            this.Controls.Add(this.txt_StartStNo);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cob_IOBoardType);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cob_MotionBoardType);
            this.Controls.Add(this.Pan_Bar);
            this.Controls.Add(this.DataGrid_Axis);
            this.Controls.Add(this.txt_OutputNum);
            this.Controls.Add(this.Label4);
            this.Controls.Add(this.txt_InputNum);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.txt_AxisNum);
            this.Controls.Add(this.Label2);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmAxisSetting";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AXIS SETTING";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmAxisSetting_FormClosed);
            this.Load += new System.EventHandler(this.frmAxisSetting_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmAxisSetting_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.DataGrid_Axis)).EndInit();
            this.Pan_Bar.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.TextBox txt_OutputNum;
        public System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.TextBox txt_InputNum;
        public System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.TextBox txt_AxisNum;
        public System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.DataGridView DataGrid_Axis;
        public System.Windows.Forms.Panel Pan_Bar;
        public System.Windows.Forms.Button btn_Test;
        public System.Windows.Forms.Button btn_Return;
        public System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.ComboBox cob_MotionBoardType;
        public System.Windows.Forms.Label label1;
        public System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cob_IOBoardType;
        internal System.Windows.Forms.TextBox txt_StartStNo;
        public System.Windows.Forms.Label label6;
        private System.Windows.Forms.ToolTip toolTip1;
        public System.Windows.Forms.Button btn_LoadDefault;
        public System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cob_BoardSpeed;
        private System.Windows.Forms.CheckBox chk_ParaFileReadMode;
        internal System.Windows.Forms.TextBox txt_PaixIPAddr;
        public System.Windows.Forms.Label label8;
    }
}