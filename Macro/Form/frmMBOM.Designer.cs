namespace Macro
{
    partial class frmMBOM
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMBOM));
            this.grp_MBOMList = new System.Windows.Forms.GroupBox();
            this.btn_Delete = new System.Windows.Forms.Button();
            this.btn_Add = new System.Windows.Forms.Button();
            this.lbl_MBOMInfo = new System.Windows.Forms.Label();
            this.dgv_MBOM = new System.Windows.Forms.DataGridView();
            this.Use = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ConfigCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ConfigName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LENSID1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LENSID2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VCMID1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VCMID2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FILTERID1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FILTERID2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FLEXID1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FLEXID2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.STIFFENERID1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.STIFFENERID2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_Save = new System.Windows.Forms.Button();
            this.btn_Return = new System.Windows.Forms.Button();
            this.grp_MBOMList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_MBOM)).BeginInit();
            this.SuspendLayout();
            // 
            // grp_MBOMList
            // 
            this.grp_MBOMList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.grp_MBOMList.Controls.Add(this.btn_Delete);
            this.grp_MBOMList.Controls.Add(this.btn_Add);
            this.grp_MBOMList.Controls.Add(this.lbl_MBOMInfo);
            this.grp_MBOMList.Controls.Add(this.dgv_MBOM);
            this.grp_MBOMList.ForeColor = System.Drawing.Color.White;
            this.grp_MBOMList.Location = new System.Drawing.Point(12, 12);
            this.grp_MBOMList.Name = "grp_MBOMList";
            this.grp_MBOMList.Size = new System.Drawing.Size(1120, 450);
            this.grp_MBOMList.TabIndex = 1;
            this.grp_MBOMList.TabStop = false;
            this.grp_MBOMList.Text = "MBOM 리스트";
            // 
            // btn_Delete
            // 
            this.btn_Delete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.btn_Delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Delete.ForeColor = System.Drawing.Color.White;
            this.btn_Delete.Location = new System.Drawing.Point(100, 410);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new System.Drawing.Size(80, 30);
            this.btn_Delete.TabIndex = 2;
            this.btn_Delete.Text = "삭제";
            this.btn_Delete.UseVisualStyleBackColor = false;
            this.btn_Delete.Click += new System.EventHandler(this.btn_Delete_Click);
            // 
            // btn_Add
            // 
            this.btn_Add.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.btn_Add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Add.ForeColor = System.Drawing.Color.White;
            this.btn_Add.Location = new System.Drawing.Point(10, 410);
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.Size = new System.Drawing.Size(80, 30);
            this.btn_Add.TabIndex = 1;
            this.btn_Add.Text = "추가";
            this.btn_Add.UseVisualStyleBackColor = false;
            this.btn_Add.Click += new System.EventHandler(this.btn_Add_Click);
            // 
            // lbl_MBOMInfo
            // 
            this.lbl_MBOMInfo.AutoSize = true;
            this.lbl_MBOMInfo.ForeColor = System.Drawing.Color.White;
            this.lbl_MBOMInfo.Location = new System.Drawing.Point(10, 25);
            this.lbl_MBOMInfo.Name = "lbl_MBOMInfo";
            this.lbl_MBOMInfo.Size = new System.Drawing.Size(240, 12);
            this.lbl_MBOMInfo.TabIndex = 3;
            this.lbl_MBOMInfo.Text = "※ ID 배열 중에 있는 값 항목만 비교합니다.";
            // 
            // dgv_MBOM
            // 
            this.dgv_MBOM.AllowUserToAddRows = false;
            this.dgv_MBOM.AllowUserToDeleteRows = false;
            this.dgv_MBOM.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.dgv_MBOM.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_MBOM.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_MBOM.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_MBOM.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Use,
            this.ConfigCode,
            this.ConfigName,
            this.LENSID1,
            this.LENSID2,
            this.VCMID1,
            this.VCMID2,
            this.FILTERID1,
            this.FILTERID2,
            this.FLEXID1,
            this.FLEXID2,
            this.STIFFENERID1,
            this.STIFFENERID2});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Blue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_MBOM.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_MBOM.GridColor = System.Drawing.Color.Gray;
            this.dgv_MBOM.Location = new System.Drawing.Point(6, 45);
            this.dgv_MBOM.MultiSelect = false;
            this.dgv_MBOM.Name = "dgv_MBOM";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_MBOM.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_MBOM.RowHeadersWidth = 25;
            this.dgv_MBOM.RowTemplate.Height = 23;
            this.dgv_MBOM.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgv_MBOM.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_MBOM.Size = new System.Drawing.Size(1108, 355);
            this.dgv_MBOM.TabIndex = 0;
            // 
            // Use
            // 
            this.Use.HeaderText = "사용";
            this.Use.Name = "Use";
            this.Use.Width = 50;
            // 
            // ConfigCode
            // 
            this.ConfigCode.HeaderText = "Config Code";
            this.ConfigCode.Name = "ConfigCode";
            this.ConfigCode.Width = 88;
            // 
            // ConfigName
            // 
            this.ConfigName.HeaderText = "Config Name";
            this.ConfigName.Name = "ConfigName";
            this.ConfigName.Width = 88;
            // 
            // LENSID1
            // 
            this.LENSID1.HeaderText = "LENS ID [1]";
            this.LENSID1.Name = "LENSID1";
            this.LENSID1.Width = 86;
            // 
            // LENSID2
            // 
            this.LENSID2.HeaderText = "LENS ID [2]";
            this.LENSID2.Name = "LENSID2";
            this.LENSID2.Width = 86;
            // 
            // VCMID1
            // 
            this.VCMID1.HeaderText = "VCM ID [1]";
            this.VCMID1.Name = "VCMID1";
            this.VCMID1.Width = 86;
            // 
            // VCMID2
            // 
            this.VCMID2.HeaderText = "VCM ID [2]";
            this.VCMID2.Name = "VCMID2";
            this.VCMID2.Width = 86;
            // 
            // FILTERID1
            // 
            this.FILTERID1.HeaderText = "FILTER ID [1]";
            this.FILTERID1.Name = "FILTERID1";
            this.FILTERID1.Width = 86;
            // 
            // FILTERID2
            // 
            this.FILTERID2.HeaderText = "FILTER ID [2]";
            this.FILTERID2.Name = "FILTERID2";
            this.FILTERID2.Width = 86;
            // 
            // FLEXID1
            // 
            this.FLEXID1.HeaderText = "FLEX ID [1]";
            this.FLEXID1.Name = "FLEXID1";
            this.FLEXID1.Width = 86;
            // 
            // FLEXID2
            // 
            this.FLEXID2.HeaderText = "FLEX ID [2]";
            this.FLEXID2.Name = "FLEXID2";
            this.FLEXID2.Width = 86;
            // 
            // STIFFENERID1
            // 
            this.STIFFENERID1.HeaderText = "STIFFENER ID [1]";
            this.STIFFENERID1.Name = "STIFFENERID1";
            this.STIFFENERID1.Width = 86;
            // 
            // STIFFENERID2
            // 
            this.STIFFENERID2.HeaderText = "STIFFENER ID [2]";
            this.STIFFENERID2.Name = "STIFFENERID2";
            this.STIFFENERID2.Width = 86;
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
            this.btn_Save.Location = new System.Drawing.Point(872, 470);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(127, 60);
            this.btn_Save.TabIndex = 21;
            this.btn_Save.TabStop = false;
            this.btn_Save.Tag = "0";
            this.btn_Save.Text = "저장";
            this.btn_Save.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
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
            this.btn_Return.Location = new System.Drawing.Point(1005, 470);
            this.btn_Return.Name = "btn_Return";
            this.btn_Return.Size = new System.Drawing.Size(127, 60);
            this.btn_Return.TabIndex = 22;
            this.btn_Return.TabStop = false;
            this.btn_Return.Tag = "1";
            this.btn_Return.Text = "닫기";
            this.btn_Return.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Return.UseVisualStyleBackColor = false;
            this.btn_Return.Click += new System.EventHandler(this.btn_Return_Click);
            // 
            // frmMBOM
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.ClientSize = new System.Drawing.Size(1144, 538);
            this.Controls.Add(this.btn_Return);
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.grp_MBOMList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMBOM";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "MBOM 관리";
            this.Load += new System.EventHandler(this.frmMBOM_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmMBOM_KeyDown);
            this.grp_MBOMList.ResumeLayout(false);
            this.grp_MBOMList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_MBOM)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox grp_MBOMList;
        private System.Windows.Forms.Button btn_Delete;
        private System.Windows.Forms.Button btn_Add;
        private System.Windows.Forms.Label lbl_MBOMInfo;
        private System.Windows.Forms.DataGridView dgv_MBOM;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Use;
        private System.Windows.Forms.DataGridViewTextBoxColumn ConfigCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn ConfigName;
        private System.Windows.Forms.DataGridViewTextBoxColumn LENSID1;
        private System.Windows.Forms.DataGridViewTextBoxColumn LENSID2;
        private System.Windows.Forms.DataGridViewTextBoxColumn VCMID1;
        private System.Windows.Forms.DataGridViewTextBoxColumn VCMID2;
        private System.Windows.Forms.DataGridViewTextBoxColumn FILTERID1;
        private System.Windows.Forms.DataGridViewTextBoxColumn FILTERID2;
        private System.Windows.Forms.DataGridViewTextBoxColumn FLEXID1;
        private System.Windows.Forms.DataGridViewTextBoxColumn FLEXID2;
        private System.Windows.Forms.DataGridViewTextBoxColumn STIFFENERID1;
        private System.Windows.Forms.DataGridViewTextBoxColumn STIFFENERID2;
        public System.Windows.Forms.Button btn_Save;
        public System.Windows.Forms.Button btn_Return;
    }
}