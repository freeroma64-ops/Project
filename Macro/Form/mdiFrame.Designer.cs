namespace Macro
{
    partial class mdiFrame
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(mdiFrame));
            this.Timer_Scan = new System.Windows.Forms.Timer(this.components);
            this.pan_Top = new System.Windows.Forms.Panel();
            this.lbl_OPID = new System.Windows.Forms.Label();
            this.lbl_RecipeColor = new System.Windows.Forms.Label();
            this.lbl_EQPID = new System.Windows.Forms.Label();
            this.lbl_Window = new System.Windows.Forms.Label();
            this.lbl_Status = new System.Windows.Forms.Label();
            this.lbl_WorkLvl = new System.Windows.Forms.Label();
            this.lbl_Device = new System.Windows.Forms.Label();
            this.lbl_Tower_Greed = new System.Windows.Forms.Label();
            this.lbl_Tower_Yellow = new System.Windows.Forms.Label();
            this.lbl_Tower_Red = new System.Windows.Forms.Label();
            this.lbl_Time = new System.Windows.Forms.Label();
            this.lbl_Date = new System.Windows.Forms.Label();
            this.lbl_Version = new System.Windows.Forms.Label();
            this.lbl_MCName = new System.Windows.Forms.Label();
            this.picLog = new System.Windows.Forms.PictureBox();
            this.pan_Top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLog)).BeginInit();
            this.SuspendLayout();
            // 
            // Timer_Scan
            // 
            this.Timer_Scan.Enabled = true;
            this.Timer_Scan.Interval = 10;
            this.Timer_Scan.Tick += new System.EventHandler(this.Timer_Scan_Tick);
            // 
            // pan_Top
            // 
            this.pan_Top.BackColor = System.Drawing.Color.Gray;
            this.pan_Top.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pan_Top.Controls.Add(this.lbl_OPID);
            this.pan_Top.Controls.Add(this.lbl_RecipeColor);
            this.pan_Top.Controls.Add(this.lbl_EQPID);
            this.pan_Top.Controls.Add(this.lbl_Window);
            this.pan_Top.Controls.Add(this.lbl_Status);
            this.pan_Top.Controls.Add(this.lbl_WorkLvl);
            this.pan_Top.Controls.Add(this.lbl_Device);
            this.pan_Top.Controls.Add(this.lbl_Tower_Greed);
            this.pan_Top.Controls.Add(this.lbl_Tower_Yellow);
            this.pan_Top.Controls.Add(this.lbl_Tower_Red);
            this.pan_Top.Controls.Add(this.lbl_Time);
            this.pan_Top.Controls.Add(this.lbl_Date);
            this.pan_Top.Controls.Add(this.lbl_Version);
            this.pan_Top.Controls.Add(this.lbl_MCName);
            this.pan_Top.Controls.Add(this.picLog);
            this.pan_Top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pan_Top.Location = new System.Drawing.Point(0, 0);
            this.pan_Top.Name = "pan_Top";
            this.pan_Top.Size = new System.Drawing.Size(1278, 72);
            this.pan_Top.TabIndex = 381;
            // 
            // lbl_OPID
            // 
            this.lbl_OPID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lbl_OPID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_OPID.Font = new System.Drawing.Font("Segoe UI Emoji", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_OPID.ForeColor = System.Drawing.Color.Black;
            this.lbl_OPID.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_OPID.Location = new System.Drawing.Point(1035, 0);
            this.lbl_OPID.Name = "lbl_OPID";
            this.lbl_OPID.Size = new System.Drawing.Size(91, 35);
            this.lbl_OPID.TabIndex = 406;
            this.lbl_OPID.Text = "0000";
            this.lbl_OPID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_RecipeColor
            // 
            this.lbl_RecipeColor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lbl_RecipeColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_RecipeColor.Font = new System.Drawing.Font("Segoe UI Emoji", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_RecipeColor.ForeColor = System.Drawing.Color.Black;
            this.lbl_RecipeColor.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_RecipeColor.Location = new System.Drawing.Point(1035, 35);
            this.lbl_RecipeColor.Name = "lbl_RecipeColor";
            this.lbl_RecipeColor.Size = new System.Drawing.Size(91, 35);
            this.lbl_RecipeColor.TabIndex = 405;
            this.lbl_RecipeColor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_EQPID
            // 
            this.lbl_EQPID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lbl_EQPID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_EQPID.Font = new System.Drawing.Font("Segoe UI Emoji", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_EQPID.ForeColor = System.Drawing.Color.Black;
            this.lbl_EQPID.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_EQPID.Location = new System.Drawing.Point(225, 35);
            this.lbl_EQPID.Name = "lbl_EQPID";
            this.lbl_EQPID.Size = new System.Drawing.Size(163, 35);
            this.lbl_EQPID.TabIndex = 404;
            this.lbl_EQPID.Text = "EQPID";
            this.lbl_EQPID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Window
            // 
            this.lbl_Window.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lbl_Window.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Window.Font = new System.Drawing.Font("Segoe UI Emoji", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_Window.ForeColor = System.Drawing.Color.Black;
            this.lbl_Window.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Window.Location = new System.Drawing.Point(388, 35);
            this.lbl_Window.Name = "lbl_Window";
            this.lbl_Window.Size = new System.Drawing.Size(150, 35);
            this.lbl_Window.TabIndex = 403;
            this.lbl_Window.Text = "MAIN";
            this.lbl_Window.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Status
            // 
            this.lbl_Status.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lbl_Status.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Status.Font = new System.Drawing.Font("Segoe UI Emoji", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_Status.ForeColor = System.Drawing.Color.Black;
            this.lbl_Status.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Status.Location = new System.Drawing.Point(538, 35);
            this.lbl_Status.Name = "lbl_Status";
            this.lbl_Status.Size = new System.Drawing.Size(188, 35);
            this.lbl_Status.TabIndex = 402;
            this.lbl_Status.Text = "NOT INITIAL..";
            this.lbl_Status.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_WorkLvl
            // 
            this.lbl_WorkLvl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lbl_WorkLvl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_WorkLvl.Font = new System.Drawing.Font("Segoe UI Emoji", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_WorkLvl.ForeColor = System.Drawing.Color.Black;
            this.lbl_WorkLvl.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_WorkLvl.Location = new System.Drawing.Point(941, 0);
            this.lbl_WorkLvl.Name = "lbl_WorkLvl";
            this.lbl_WorkLvl.Size = new System.Drawing.Size(94, 35);
            this.lbl_WorkLvl.TabIndex = 400;
            this.lbl_WorkLvl.Text = "OPERATOR";
            this.lbl_WorkLvl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Device
            // 
            this.lbl_Device.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lbl_Device.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Device.Font = new System.Drawing.Font("Segoe UI Emoji", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_Device.ForeColor = System.Drawing.Color.Black;
            this.lbl_Device.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Device.Location = new System.Drawing.Point(846, 35);
            this.lbl_Device.Name = "lbl_Device";
            this.lbl_Device.Size = new System.Drawing.Size(189, 35);
            this.lbl_Device.TabIndex = 399;
            this.lbl_Device.Text = "Device";
            this.lbl_Device.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Tower_Greed
            // 
            this.lbl_Tower_Greed.BackColor = System.Drawing.Color.Lime;
            this.lbl_Tower_Greed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Tower_Greed.Font = new System.Drawing.Font("Segoe UI Emoji", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Tower_Greed.ForeColor = System.Drawing.Color.Black;
            this.lbl_Tower_Greed.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Tower_Greed.Location = new System.Drawing.Point(1126, 46);
            this.lbl_Tower_Greed.Name = "lbl_Tower_Greed";
            this.lbl_Tower_Greed.Size = new System.Drawing.Size(149, 24);
            this.lbl_Tower_Greed.TabIndex = 398;
            this.lbl_Tower_Greed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Tower_Yellow
            // 
            this.lbl_Tower_Yellow.BackColor = System.Drawing.Color.Yellow;
            this.lbl_Tower_Yellow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Tower_Yellow.Font = new System.Drawing.Font("Segoe UI Emoji", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Tower_Yellow.ForeColor = System.Drawing.Color.Black;
            this.lbl_Tower_Yellow.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Tower_Yellow.Location = new System.Drawing.Point(1126, 23);
            this.lbl_Tower_Yellow.Name = "lbl_Tower_Yellow";
            this.lbl_Tower_Yellow.Size = new System.Drawing.Size(149, 24);
            this.lbl_Tower_Yellow.TabIndex = 397;
            this.lbl_Tower_Yellow.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Tower_Red
            // 
            this.lbl_Tower_Red.BackColor = System.Drawing.Color.Red;
            this.lbl_Tower_Red.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Tower_Red.Font = new System.Drawing.Font("Segoe UI Emoji", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Tower_Red.ForeColor = System.Drawing.Color.Black;
            this.lbl_Tower_Red.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Tower_Red.Location = new System.Drawing.Point(1126, 0);
            this.lbl_Tower_Red.Name = "lbl_Tower_Red";
            this.lbl_Tower_Red.Size = new System.Drawing.Size(149, 24);
            this.lbl_Tower_Red.TabIndex = 396;
            this.lbl_Tower_Red.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Time
            // 
            this.lbl_Time.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lbl_Time.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Time.Font = new System.Drawing.Font("Segoe UI Emoji", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_Time.ForeColor = System.Drawing.Color.Black;
            this.lbl_Time.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Time.Location = new System.Drawing.Point(726, 35);
            this.lbl_Time.Name = "lbl_Time";
            this.lbl_Time.Size = new System.Drawing.Size(120, 35);
            this.lbl_Time.TabIndex = 395;
            this.lbl_Time.Text = "TIME";
            this.lbl_Time.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Date
            // 
            this.lbl_Date.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lbl_Date.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Date.Font = new System.Drawing.Font("Segoe UI Emoji", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_Date.ForeColor = System.Drawing.Color.Black;
            this.lbl_Date.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Date.Location = new System.Drawing.Point(726, 0);
            this.lbl_Date.Name = "lbl_Date";
            this.lbl_Date.Size = new System.Drawing.Size(120, 35);
            this.lbl_Date.TabIndex = 394;
            this.lbl_Date.Text = "DATE";
            this.lbl_Date.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Version
            // 
            this.lbl_Version.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lbl_Version.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Version.Font = new System.Drawing.Font("Segoe UI Emoji", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_Version.ForeColor = System.Drawing.Color.Black;
            this.lbl_Version.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Version.Location = new System.Drawing.Point(846, 0);
            this.lbl_Version.Name = "lbl_Version";
            this.lbl_Version.Size = new System.Drawing.Size(95, 35);
            this.lbl_Version.TabIndex = 393;
            this.lbl_Version.Text = "Ver 1.0.0";
            this.lbl_Version.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_Version.DoubleClick += new System.EventHandler(this.lbl_Version_DoubleClick);
            // 
            // lbl_MCName
            // 
            this.lbl_MCName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.lbl_MCName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_MCName.Font = new System.Drawing.Font("Segoe UI Emoji", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_MCName.ForeColor = System.Drawing.Color.Black;
            this.lbl_MCName.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_MCName.Location = new System.Drawing.Point(225, 0);
            this.lbl_MCName.Name = "lbl_MCName";
            this.lbl_MCName.Size = new System.Drawing.Size(501, 35);
            this.lbl_MCName.TabIndex = 391;
            this.lbl_MCName.Text = "TRAY MARKING SYSTEM";
            this.lbl_MCName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picLog
            // 
            this.picLog.BackColor = System.Drawing.Color.White;
            this.picLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLog.Image = ((System.Drawing.Image)(resources.GetObject("picLog.Image")));
            this.picLog.Location = new System.Drawing.Point(0, 0);
            this.picLog.Name = "picLog";
            this.picLog.Size = new System.Drawing.Size(225, 70);
            this.picLog.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLog.TabIndex = 382;
            this.picLog.TabStop = false;
            this.picLog.DoubleClick += new System.EventHandler(this.lbl_Company_DoubleClick);
            // 
            // mdiFrame
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1278, 953);
            this.ControlBox = false;
            this.Controls.Add(this.pan_Top);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.Name = "mdiFrame";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Macro Machine";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.mdiFrame_FormClosing);
            this.Load += new System.EventHandler(this.mdiFrame_Load);
            this.Move += new System.EventHandler(this.mdiFrame_Move);
            this.pan_Top.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLog)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        public System.Windows.Forms.Timer Timer_Scan;
        public System.Windows.Forms.Panel pan_Top;
        private System.Windows.Forms.PictureBox picLog;
        internal System.Windows.Forms.Label lbl_Tower_Greed;
        internal System.Windows.Forms.Label lbl_Tower_Yellow;
        internal System.Windows.Forms.Label lbl_Tower_Red;
        internal System.Windows.Forms.Label lbl_Time;
        internal System.Windows.Forms.Label lbl_Date;
        internal System.Windows.Forms.Label lbl_Version;
        internal System.Windows.Forms.Label lbl_MCName;
        internal System.Windows.Forms.Label lbl_Device;
        internal System.Windows.Forms.Label lbl_WorkLvl;
        internal System.Windows.Forms.Label lbl_EQPID;
        internal System.Windows.Forms.Label lbl_Window;
        internal System.Windows.Forms.Label lbl_Status;
        internal System.Windows.Forms.Label lbl_RecipeColor;
        internal System.Windows.Forms.Label lbl_OPID;
    }
}

