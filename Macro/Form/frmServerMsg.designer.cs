namespace Macro
{
    partial class frmServerMsg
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmServerMsg));
            this.btn_BuzzerOff = new System.Windows.Forms.Button();
            this.btn_OK = new System.Windows.Forms.Button();
            this.lbl_Msg = new System.Windows.Forms.Label();
            this.lbl_Title = new System.Windows.Forms.Label();
            this.list_TerminalMsg = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // btn_BuzzerOff
            // 
            this.btn_BuzzerOff.BackColor = System.Drawing.Color.White;
            this.btn_BuzzerOff.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_BuzzerOff.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_BuzzerOff.Location = new System.Drawing.Point(2, 146);
            this.btn_BuzzerOff.Name = "btn_BuzzerOff";
            this.btn_BuzzerOff.Size = new System.Drawing.Size(135, 59);
            this.btn_BuzzerOff.TabIndex = 56;
            this.btn_BuzzerOff.TabStop = false;
            this.btn_BuzzerOff.Text = "BUZZER OFF";
            this.btn_BuzzerOff.UseVisualStyleBackColor = false;
            this.btn_BuzzerOff.Click += new System.EventHandler(this.btn_BuzzerOff_Click);
            // 
            // btn_OK
            // 
            this.btn_OK.BackColor = System.Drawing.Color.White;
            this.btn_OK.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_OK.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_OK.Location = new System.Drawing.Point(518, 146);
            this.btn_OK.Name = "btn_OK";
            this.btn_OK.Size = new System.Drawing.Size(135, 59);
            this.btn_OK.TabIndex = 55;
            this.btn_OK.TabStop = false;
            this.btn_OK.Text = "OK";
            this.btn_OK.UseVisualStyleBackColor = false;
            this.btn_OK.Click += new System.EventHandler(this.btn_OK_Click);
            // 
            // lbl_Msg
            // 
            this.lbl_Msg.BackColor = System.Drawing.Color.White;
            this.lbl_Msg.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lbl_Msg.Location = new System.Drawing.Point(2, 44);
            this.lbl_Msg.Name = "lbl_Msg";
            this.lbl_Msg.Size = new System.Drawing.Size(654, 92);
            this.lbl_Msg.TabIndex = 54;
            this.lbl_Msg.Text = "MSG";
            this.lbl_Msg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Title
            // 
            this.lbl_Title.BackColor = System.Drawing.Color.DarkRed;
            this.lbl_Title.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Title.ForeColor = System.Drawing.Color.White;
            this.lbl_Title.Location = new System.Drawing.Point(2, 4);
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Size = new System.Drawing.Size(654, 34);
            this.lbl_Title.TabIndex = 53;
            this.lbl_Title.Text = "TITLE";
            this.lbl_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // list_TerminalMsg
            // 
            this.list_TerminalMsg.BackColor = System.Drawing.Color.Black;
            this.list_TerminalMsg.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.list_TerminalMsg.ForeColor = System.Drawing.Color.Yellow;
            this.list_TerminalMsg.FormattingEnabled = true;
            this.list_TerminalMsg.ItemHeight = 20;
            this.list_TerminalMsg.Location = new System.Drawing.Point(2, 211);
            this.list_TerminalMsg.Name = "list_TerminalMsg";
            this.list_TerminalMsg.Size = new System.Drawing.Size(654, 124);
            this.list_TerminalMsg.TabIndex = 398;
            // 
            // frmServerMsg
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(659, 337);
            this.ControlBox = false;
            this.Controls.Add(this.list_TerminalMsg);
            this.Controls.Add(this.btn_BuzzerOff);
            this.Controls.Add(this.btn_OK);
            this.Controls.Add(this.lbl_Msg);
            this.Controls.Add(this.lbl_Title);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmServerMsg";
            this.Text = "Host Message";
            this.Load += new System.EventHandler(this.frmServerMsg_Load);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Button btn_BuzzerOff;
        public System.Windows.Forms.Button btn_OK;
        internal System.Windows.Forms.Label lbl_Msg;
        internal System.Windows.Forms.Label lbl_Title;
        internal System.Windows.Forms.ListBox list_TerminalMsg;
    }
}