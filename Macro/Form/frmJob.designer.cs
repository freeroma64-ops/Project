namespace Macro
{
    partial class frmJob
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmJob));
            this.btn_Caution_Ok = new System.Windows.Forms.Button();
            this.txt_FileName = new System.Windows.Forms.TextBox();
            this.lbl_Msg = new System.Windows.Forms.Label();
            this.btn_Caution_Cancle = new System.Windows.Forms.Button();
            this.lbl_Device = new System.Windows.Forms.Label();
            this.job_List = new System.Windows.Forms.ListBox();
            this.Panel2 = new System.Windows.Forms.Panel();
            this.grp_Caution = new System.Windows.Forms.GroupBox();
            this.lbl_Device_Title = new System.Windows.Forms.Label();
            this.btn_Return = new System.Windows.Forms.Button();
            this.btn_Delete = new System.Windows.Forms.Button();
            this.btn_Save = new System.Windows.Forms.Button();
            this.btn_Open = new System.Windows.Forms.Button();
            this.Panel2.SuspendLayout();
            this.grp_Caution.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_Caution_Ok
            // 
            this.btn_Caution_Ok.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_Caution_Ok.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btn_Caution_Ok.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Caution_Ok.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Caution_Ok.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Caution_Ok.ForeColor = System.Drawing.Color.White;
            this.btn_Caution_Ok.Location = new System.Drawing.Point(60, 81);
            this.btn_Caution_Ok.Name = "btn_Caution_Ok";
            this.btn_Caution_Ok.Size = new System.Drawing.Size(82, 42);
            this.btn_Caution_Ok.TabIndex = 2;
            this.btn_Caution_Ok.Text = "OK";
            this.btn_Caution_Ok.UseVisualStyleBackColor = false;
            this.btn_Caution_Ok.Click += new System.EventHandler(this.btn_Caution_Ok_Click);
            // 
            // txt_FileName
            // 
            this.txt_FileName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_FileName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_FileName.Location = new System.Drawing.Point(11, 47);
            this.txt_FileName.Name = "txt_FileName";
            this.txt_FileName.Size = new System.Drawing.Size(268, 25);
            this.txt_FileName.TabIndex = 1;
            this.txt_FileName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_FileName.DoubleClick += new System.EventHandler(this.txt_FileName_DoubleClick);
            // 
            // lbl_Msg
            // 
            this.lbl_Msg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_Msg.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbl_Msg.ForeColor = System.Drawing.Color.Yellow;
            this.lbl_Msg.Location = new System.Drawing.Point(11, 20);
            this.lbl_Msg.Name = "lbl_Msg";
            this.lbl_Msg.Size = new System.Drawing.Size(270, 24);
            this.lbl_Msg.TabIndex = 0;
            this.lbl_Msg.Text = "Message";
            this.lbl_Msg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_Caution_Cancle
            // 
            this.btn_Caution_Cancle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_Caution_Cancle.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btn_Caution_Cancle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Caution_Cancle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Caution_Cancle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Caution_Cancle.ForeColor = System.Drawing.Color.White;
            this.btn_Caution_Cancle.Location = new System.Drawing.Point(148, 81);
            this.btn_Caution_Cancle.Name = "btn_Caution_Cancle";
            this.btn_Caution_Cancle.Size = new System.Drawing.Size(82, 42);
            this.btn_Caution_Cancle.TabIndex = 3;
            this.btn_Caution_Cancle.Text = "CANCLE";
            this.btn_Caution_Cancle.UseVisualStyleBackColor = false;
            this.btn_Caution_Cancle.Click += new System.EventHandler(this.btn_Caution_Cancle_Click);
            // 
            // lbl_Device
            // 
            this.lbl_Device.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_Device.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Device.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbl_Device.ForeColor = System.Drawing.Color.White;
            this.lbl_Device.Location = new System.Drawing.Point(87, 7);
            this.lbl_Device.Name = "lbl_Device";
            this.lbl_Device.Size = new System.Drawing.Size(314, 24);
            this.lbl_Device.TabIndex = 4;
            this.lbl_Device.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // job_List
            // 
            this.job_List.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.job_List.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.job_List.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.job_List.ForeColor = System.Drawing.Color.White;
            this.job_List.FormattingEnabled = true;
            this.job_List.ItemHeight = 21;
            this.job_List.Location = new System.Drawing.Point(7, 34);
            this.job_List.Name = "job_List";
            this.job_List.Size = new System.Drawing.Size(394, 254);
            this.job_List.TabIndex = 5;
            this.job_List.SelectedIndexChanged += new System.EventHandler(this.job_List_SelectedIndexChanged);
            // 
            // Panel2
            // 
            this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Panel2.Controls.Add(this.grp_Caution);
            this.Panel2.Controls.Add(this.lbl_Device);
            this.Panel2.Controls.Add(this.lbl_Device_Title);
            this.Panel2.Controls.Add(this.job_List);
            this.Panel2.Location = new System.Drawing.Point(9, 10);
            this.Panel2.Name = "Panel2";
            this.Panel2.Size = new System.Drawing.Size(411, 299);
            this.Panel2.TabIndex = 18;
            // 
            // grp_Caution
            // 
            this.grp_Caution.Controls.Add(this.btn_Caution_Cancle);
            this.grp_Caution.Controls.Add(this.btn_Caution_Ok);
            this.grp_Caution.Controls.Add(this.txt_FileName);
            this.grp_Caution.Controls.Add(this.lbl_Msg);
            this.grp_Caution.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grp_Caution.ForeColor = System.Drawing.Color.White;
            this.grp_Caution.Location = new System.Drawing.Point(55, 95);
            this.grp_Caution.Name = "grp_Caution";
            this.grp_Caution.Size = new System.Drawing.Size(289, 138);
            this.grp_Caution.TabIndex = 4;
            this.grp_Caution.TabStop = false;
            this.grp_Caution.Visible = false;
            // 
            // lbl_Device_Title
            // 
            this.lbl_Device_Title.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_Device_Title.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Device_Title.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbl_Device_Title.ForeColor = System.Drawing.Color.White;
            this.lbl_Device_Title.Location = new System.Drawing.Point(7, 7);
            this.lbl_Device_Title.Name = "lbl_Device_Title";
            this.lbl_Device_Title.Size = new System.Drawing.Size(74, 24);
            this.lbl_Device_Title.TabIndex = 3;
            this.lbl_Device_Title.Text = "DEVICE";
            this.lbl_Device_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.btn_Return.Location = new System.Drawing.Point(426, 254);
            this.btn_Return.Name = "btn_Return";
            this.btn_Return.Size = new System.Drawing.Size(98, 55);
            this.btn_Return.TabIndex = 17;
            this.btn_Return.Text = "닫기";
            this.btn_Return.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Return.UseVisualStyleBackColor = false;
            this.btn_Return.Click += new System.EventHandler(this.btn_Return_Click);
            // 
            // btn_Delete
            // 
            this.btn_Delete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_Delete.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btn_Delete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Delete.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Delete.ForeColor = System.Drawing.Color.White;
            this.btn_Delete.Image = ((System.Drawing.Image)(resources.GetObject("btn_Delete.Image")));
            this.btn_Delete.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Delete.Location = new System.Drawing.Point(426, 167);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new System.Drawing.Size(98, 55);
            this.btn_Delete.TabIndex = 16;
            this.btn_Delete.Text = "삭제";
            this.btn_Delete.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Delete.UseVisualStyleBackColor = false;
            this.btn_Delete.Click += new System.EventHandler(this.btn_Delete_Click);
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
            this.btn_Save.Location = new System.Drawing.Point(426, 106);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(98, 55);
            this.btn_Save.TabIndex = 15;
            this.btn_Save.Text = "새로 생성";
            this.btn_Save.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // btn_Open
            // 
            this.btn_Open.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_Open.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btn_Open.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Open.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Open.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Open.ForeColor = System.Drawing.Color.White;
            this.btn_Open.Image = ((System.Drawing.Image)(resources.GetObject("btn_Open.Image")));
            this.btn_Open.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Open.Location = new System.Drawing.Point(426, 45);
            this.btn_Open.Name = "btn_Open";
            this.btn_Open.Size = new System.Drawing.Size(98, 55);
            this.btn_Open.TabIndex = 14;
            this.btn_Open.Text = "열기";
            this.btn_Open.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Open.UseVisualStyleBackColor = false;
            this.btn_Open.Click += new System.EventHandler(this.btn_Open_Click);
            // 
            // frmJob
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(531, 315);
            this.ControlBox = false;
            this.Controls.Add(this.Panel2);
            this.Controls.Add(this.btn_Return);
            this.Controls.Add(this.btn_Delete);
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.btn_Open);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmJob";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "JOB SCREEN";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmJob_FormClosed);
            this.Load += new System.EventHandler(this.frmJob_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmJob_KeyDown);
            this.Panel2.ResumeLayout(false);
            this.grp_Caution.ResumeLayout(false);
            this.grp_Caution.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Button btn_Caution_Ok;
        public System.Windows.Forms.TextBox txt_FileName;
        public System.Windows.Forms.Label lbl_Msg;
        public System.Windows.Forms.Button btn_Caution_Cancle;
        public System.Windows.Forms.Label lbl_Device;
        internal System.Windows.Forms.ListBox job_List;
        internal System.Windows.Forms.Panel Panel2;
        public System.Windows.Forms.Label lbl_Device_Title;
        public System.Windows.Forms.Button btn_Return;
        public System.Windows.Forms.Button btn_Delete;
        public System.Windows.Forms.Button btn_Save;
        public System.Windows.Forms.Button btn_Open;
        private System.Windows.Forms.GroupBox grp_Caution;
    }
}