namespace Macro
{
    partial class frmIOEdit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmIOEdit));
            this.btn_Return = new System.Windows.Forms.Button();
            this.btn_Save = new System.Windows.Forms.Button();
            this.btn_Enter = new System.Windows.Forms.Button();
            this.lbl_0 = new System.Windows.Forms.Label();
            this.com_Type = new System.Windows.Forms.ComboBox();
            this.txt_Num_0 = new System.Windows.Forms.TextBox();
            this.txt_Name = new System.Windows.Forms.TextBox();
            this.lbl_3 = new System.Windows.Forms.Label();
            this.lbl_2 = new System.Windows.Forms.Label();
            this.lbl_1 = new System.Windows.Forms.Label();
            this.txt_Num_1 = new System.Windows.Forms.TextBox();
            this.lbl_IO = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btn_Return
            // 
            this.btn_Return.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_Return.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btn_Return.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Return.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Return.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btn_Return.ForeColor = System.Drawing.Color.White;
            this.btn_Return.Image = ((System.Drawing.Image)(resources.GetObject("btn_Return.Image")));
            this.btn_Return.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Return.Location = new System.Drawing.Point(265, 167);
            this.btn_Return.Name = "btn_Return";
            this.btn_Return.Size = new System.Drawing.Size(134, 60);
            this.btn_Return.TabIndex = 34;
            this.btn_Return.Text = "닫기";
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
            this.btn_Save.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btn_Save.ForeColor = System.Drawing.Color.White;
            this.btn_Save.Image = ((System.Drawing.Image)(resources.GetObject("btn_Save.Image")));
            this.btn_Save.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Save.Location = new System.Drawing.Point(125, 167);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(134, 60);
            this.btn_Save.TabIndex = 33;
            this.btn_Save.Text = "저장";
            this.btn_Save.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // btn_Enter
            // 
            this.btn_Enter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_Enter.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Enter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Enter.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Enter.ForeColor = System.Drawing.Color.White;
            this.btn_Enter.Location = new System.Drawing.Point(265, 38);
            this.btn_Enter.Name = "btn_Enter";
            this.btn_Enter.Size = new System.Drawing.Size(97, 51);
            this.btn_Enter.TabIndex = 32;
            this.btn_Enter.Text = "보기";
            this.btn_Enter.UseVisualStyleBackColor = false;
            this.btn_Enter.Click += new System.EventHandler(this.btn_Enter_Click);
            // 
            // lbl_0
            // 
            this.lbl_0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_0.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_0.ForeColor = System.Drawing.Color.White;
            this.lbl_0.Location = new System.Drawing.Point(7, 9);
            this.lbl_0.Name = "lbl_0";
            this.lbl_0.Size = new System.Drawing.Size(523, 24);
            this.lbl_0.TabIndex = 31;
            this.lbl_0.Text = "I/O 수정";
            this.lbl_0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // com_Type
            // 
            this.com_Type.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.com_Type.FormattingEnabled = true;
            this.com_Type.Location = new System.Drawing.Point(116, 38);
            this.com_Type.Name = "com_Type";
            this.com_Type.Size = new System.Drawing.Size(137, 25);
            this.com_Type.TabIndex = 30;
            this.com_Type.SelectedIndexChanged += new System.EventHandler(this.com_Type_SelectedIndexChanged);
            // 
            // txt_Num_0
            // 
            this.txt_Num_0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Num_0.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Num_0.Location = new System.Drawing.Point(116, 66);
            this.txt_Num_0.Name = "txt_Num_0";
            this.txt_Num_0.Size = new System.Drawing.Size(45, 25);
            this.txt_Num_0.TabIndex = 29;
            this.txt_Num_0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_Num_0.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_Num_KeyDown);
            // 
            // txt_Name
            // 
            this.txt_Name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Name.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Name.Location = new System.Drawing.Point(7, 136);
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.Size = new System.Drawing.Size(523, 25);
            this.txt_Name.TabIndex = 28;
            this.txt_Name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_3
            // 
            this.lbl_3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_3.ForeColor = System.Drawing.Color.White;
            this.lbl_3.Location = new System.Drawing.Point(7, 110);
            this.lbl_3.Name = "lbl_3";
            this.lbl_3.Size = new System.Drawing.Size(106, 23);
            this.lbl_3.TabIndex = 27;
            this.lbl_3.Text = "IO 명";
            this.lbl_3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_2
            // 
            this.lbl_2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_2.ForeColor = System.Drawing.Color.White;
            this.lbl_2.Location = new System.Drawing.Point(7, 66);
            this.lbl_2.Name = "lbl_2";
            this.lbl_2.Size = new System.Drawing.Size(106, 23);
            this.lbl_2.TabIndex = 26;
            this.lbl_2.Text = "I/O 번호";
            this.lbl_2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_1
            // 
            this.lbl_1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_1.ForeColor = System.Drawing.Color.White;
            this.lbl_1.Location = new System.Drawing.Point(7, 38);
            this.lbl_1.Name = "lbl_1";
            this.lbl_1.Size = new System.Drawing.Size(106, 24);
            this.lbl_1.TabIndex = 25;
            this.lbl_1.Text = "IN/OUT 타입";
            this.lbl_1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Num_1
            // 
            this.txt_Num_1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Num_1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_Num_1.Location = new System.Drawing.Point(208, 66);
            this.txt_Num_1.Name = "txt_Num_1";
            this.txt_Num_1.Size = new System.Drawing.Size(45, 25);
            this.txt_Num_1.TabIndex = 35;
            this.txt_Num_1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_IO
            // 
            this.lbl_IO.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_IO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_IO.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_IO.ForeColor = System.Drawing.Color.White;
            this.lbl_IO.Location = new System.Drawing.Point(163, 66);
            this.lbl_IO.Name = "lbl_IO";
            this.lbl_IO.Size = new System.Drawing.Size(43, 24);
            this.lbl_IO.TabIndex = 36;
            this.lbl_IO.Text = "IN";
            this.lbl_IO.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frmIOEdit
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(537, 235);
            this.ControlBox = false;
            this.Controls.Add(this.lbl_IO);
            this.Controls.Add(this.txt_Num_1);
            this.Controls.Add(this.btn_Return);
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.btn_Enter);
            this.Controls.Add(this.lbl_0);
            this.Controls.Add(this.com_Type);
            this.Controls.Add(this.txt_Num_0);
            this.Controls.Add(this.txt_Name);
            this.Controls.Add(this.lbl_3);
            this.Controls.Add(this.lbl_2);
            this.Controls.Add(this.lbl_1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmIOEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "IO EDIT SCREEN";
            this.Load += new System.EventHandler(this.frmIOEdit_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmIOEdit_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.Button btn_Return;
        public System.Windows.Forms.Button btn_Save;
        public System.Windows.Forms.Button btn_Enter;
        public System.Windows.Forms.Label lbl_0;
        public System.Windows.Forms.ComboBox com_Type;
        internal System.Windows.Forms.TextBox txt_Num_0;
        internal System.Windows.Forms.TextBox txt_Name;
        public System.Windows.Forms.Label lbl_3;
        public System.Windows.Forms.Label lbl_2;
        public System.Windows.Forms.Label lbl_1;
        internal System.Windows.Forms.TextBox txt_Num_1;
        public System.Windows.Forms.Label lbl_IO;
    }
}