namespace Macro
{
    partial class frmCheckLotID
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
            this.txt_LotID = new System.Windows.Forms.TextBox();
            this.btn_OK = new System.Windows.Forms.Button();
            this.lbl_0 = new System.Windows.Forms.Label();
            this.btn_Stop = new System.Windows.Forms.Button();
            this.txt_EEEERCode = new System.Windows.Forms.TextBox();
            this.lbl_LotID = new System.Windows.Forms.Label();
            this.lbl_EEEER = new System.Windows.Forms.Label();
            this.btn_Retry = new System.Windows.Forms.Button();
            this.lbl_Msg = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txt_LotID
            // 
            this.txt_LotID.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txt_LotID.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_LotID.ForeColor = System.Drawing.Color.Black;
            this.txt_LotID.Location = new System.Drawing.Point(110, 79);
            this.txt_LotID.Name = "txt_LotID";
            this.txt_LotID.Size = new System.Drawing.Size(363, 34);
            this.txt_LotID.TabIndex = 54;
            this.txt_LotID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txt_LotID_KeyPress);
            // 
            // btn_OK
            // 
            this.btn_OK.BackColor = System.Drawing.Color.DarkRed;
            this.btn_OK.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_OK.ForeColor = System.Drawing.Color.White;
            this.btn_OK.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_OK.Location = new System.Drawing.Point(17, 217);
            this.btn_OK.Name = "btn_OK";
            this.btn_OK.Size = new System.Drawing.Size(135, 62);
            this.btn_OK.TabIndex = 53;
            this.btn_OK.TabStop = false;
            this.btn_OK.Text = "OK";
            this.btn_OK.UseVisualStyleBackColor = false;
            this.btn_OK.Click += new System.EventHandler(this.btn_OK_Click);
            // 
            // lbl_0
            // 
            this.lbl_0.BackColor = System.Drawing.Color.Transparent;
            this.lbl_0.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_0.ForeColor = System.Drawing.Color.White;
            this.lbl_0.Location = new System.Drawing.Point(3, 2);
            this.lbl_0.Name = "lbl_0";
            this.lbl_0.Size = new System.Drawing.Size(451, 57);
            this.lbl_0.TabIndex = 1814;
            this.lbl_0.Text = "1. OK BUTTON : MANUAL INPUT or BARCODE SCAN, NEXT RUNNING\r\n2. RETRY BUTTON : RETR" +
    "Y AGAIN\r\n3. STOP BUTTON : STOP THE AUTO SEQUENCE";
            this.lbl_0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_Stop
            // 
            this.btn_Stop.BackColor = System.Drawing.Color.DarkRed;
            this.btn_Stop.DialogResult = System.Windows.Forms.DialogResult.Abort;
            this.btn_Stop.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Stop.ForeColor = System.Drawing.Color.White;
            this.btn_Stop.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Stop.Location = new System.Drawing.Point(338, 217);
            this.btn_Stop.Name = "btn_Stop";
            this.btn_Stop.Size = new System.Drawing.Size(135, 62);
            this.btn_Stop.TabIndex = 1816;
            this.btn_Stop.TabStop = false;
            this.btn_Stop.Text = "CLOSE";
            this.btn_Stop.UseVisualStyleBackColor = false;
            this.btn_Stop.Click += new System.EventHandler(this.btn_Stop_Click);
            // 
            // txt_EEEERCode
            // 
            this.txt_EEEERCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txt_EEEERCode.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_EEEERCode.ForeColor = System.Drawing.Color.Black;
            this.txt_EEEERCode.Location = new System.Drawing.Point(110, 132);
            this.txt_EEEERCode.Name = "txt_EEEERCode";
            this.txt_EEEERCode.Size = new System.Drawing.Size(363, 34);
            this.txt_EEEERCode.TabIndex = 1817;
            // 
            // lbl_LotID
            // 
            this.lbl_LotID.BackColor = System.Drawing.Color.Transparent;
            this.lbl_LotID.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_LotID.ForeColor = System.Drawing.Color.White;
            this.lbl_LotID.Location = new System.Drawing.Point(14, 79);
            this.lbl_LotID.Name = "lbl_LotID";
            this.lbl_LotID.Size = new System.Drawing.Size(90, 34);
            this.lbl_LotID.TabIndex = 1818;
            this.lbl_LotID.Text = "SCAN LOT ID";
            this.lbl_LotID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_EEEER
            // 
            this.lbl_EEEER.BackColor = System.Drawing.Color.Transparent;
            this.lbl_EEEER.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_EEEER.ForeColor = System.Drawing.Color.White;
            this.lbl_EEEER.Location = new System.Drawing.Point(14, 132);
            this.lbl_EEEER.Name = "lbl_EEEER";
            this.lbl_EEEER.Size = new System.Drawing.Size(90, 34);
            this.lbl_EEEER.TabIndex = 1819;
            this.lbl_EEEER.Text = "SCAN EEEER";
            this.lbl_EEEER.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_Retry
            // 
            this.btn_Retry.BackColor = System.Drawing.Color.DarkRed;
            this.btn_Retry.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Retry.ForeColor = System.Drawing.Color.White;
            this.btn_Retry.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Retry.Location = new System.Drawing.Point(180, 217);
            this.btn_Retry.Name = "btn_Retry";
            this.btn_Retry.Size = new System.Drawing.Size(135, 62);
            this.btn_Retry.TabIndex = 1822;
            this.btn_Retry.TabStop = false;
            this.btn_Retry.Text = "RETRY";
            this.btn_Retry.UseVisualStyleBackColor = false;
            this.btn_Retry.Click += new System.EventHandler(this.btn_Retry_Click);
            // 
            // lbl_Msg
            // 
            this.lbl_Msg.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Msg.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_Msg.ForeColor = System.Drawing.Color.Yellow;
            this.lbl_Msg.Location = new System.Drawing.Point(6, 170);
            this.lbl_Msg.Name = "lbl_Msg";
            this.lbl_Msg.Size = new System.Drawing.Size(488, 42);
            this.lbl_Msg.TabIndex = 1823;
            this.lbl_Msg.Text = "ERROR MSG";
            this.lbl_Msg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmCheckLotID
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Red;
            this.ClientSize = new System.Drawing.Size(498, 284);
            this.ControlBox = false;
            this.Controls.Add(this.lbl_Msg);
            this.Controls.Add(this.btn_Retry);
            this.Controls.Add(this.lbl_EEEER);
            this.Controls.Add(this.lbl_LotID);
            this.Controls.Add(this.txt_EEEERCode);
            this.Controls.Add(this.btn_Stop);
            this.Controls.Add(this.lbl_0);
            this.Controls.Add(this.txt_LotID);
            this.Controls.Add(this.btn_OK);
            this.Name = "frmCheckLotID";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Check Lot ID";
            this.Load += new System.EventHandler(this.frmCheckLotID_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_LotID;
        public System.Windows.Forms.Button btn_OK;
        public System.Windows.Forms.Label lbl_0;
        public System.Windows.Forms.Button btn_Stop;
        private System.Windows.Forms.TextBox txt_EEEERCode;
        public System.Windows.Forms.Label lbl_LotID;
        public System.Windows.Forms.Label lbl_EEEER;
        public System.Windows.Forms.Button btn_Retry;
        public System.Windows.Forms.Label lbl_Msg;
    }
}