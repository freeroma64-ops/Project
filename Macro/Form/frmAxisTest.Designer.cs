using System.Windows.Forms;

namespace Macro
{
    partial class frmAxisTest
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

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            Keys key = keyData;

            // 버튼 에 Focus 되어 있을 시 Enter Key 인터락
            if (key == Keys.Enter || key == Keys.Space)
            {
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAxisTest));
            this.Timer_Scan = new System.Windows.Forms.Timer(this.components);
            this.DataGrid_Axis = new System.Windows.Forms.DataGridView();
            this.Pan_Bar = new System.Windows.Forms.Panel();
            this.btn_AllAlarmReset = new System.Windows.Forms.Button();
            this.btn_AllServoOn = new System.Windows.Forms.Button();
            this.btn_AllStop = new System.Windows.Forms.Button();
            this.btn_Return = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DataGrid_Axis)).BeginInit();
            this.Pan_Bar.SuspendLayout();
            this.SuspendLayout();
            // 
            // Timer_Scan
            // 
            this.Timer_Scan.Interval = 1;
            this.Timer_Scan.Tick += new System.EventHandler(this.Timer_Scan_Tick);
            // 
            // DataGrid_Axis
            // 
            this.DataGrid_Axis.AllowUserToAddRows = false;
            this.DataGrid_Axis.AllowUserToDeleteRows = false;
            this.DataGrid_Axis.AllowUserToResizeColumns = false;
            this.DataGrid_Axis.AllowUserToResizeRows = false;
            this.DataGrid_Axis.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DataGrid_Axis.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.DataGrid_Axis.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.DataGrid_Axis.Location = new System.Drawing.Point(3, 3);
            this.DataGrid_Axis.MultiSelect = false;
            this.DataGrid_Axis.Name = "DataGrid_Axis";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.Gray;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DataGrid_Axis.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.DataGrid_Axis.RowHeadersWidth = 40;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.Black;
            this.DataGrid_Axis.RowsDefaultCellStyle = dataGridViewCellStyle9;
            this.DataGrid_Axis.RowTemplate.Height = 23;
            this.DataGrid_Axis.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.DataGrid_Axis.Size = new System.Drawing.Size(863, 684);
            this.DataGrid_Axis.TabIndex = 716;
            this.DataGrid_Axis.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGrid_Axis_CellClick);
            this.DataGrid_Axis.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.DataGrid_Axis_CellMouseDown);
            this.DataGrid_Axis.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGrid_Axis_CellMouseLeave);
            this.DataGrid_Axis.CellMouseUp += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.DataGrid_Axis_CellMouseUp);
            this.DataGrid_Axis.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGrid_Axis_CellValueChanged);
            this.DataGrid_Axis.CurrentCellDirtyStateChanged += new System.EventHandler(this.DataGrid_Axis_CurrentCellDirtyStateChanged);
            // 
            // Pan_Bar
            // 
            this.Pan_Bar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Pan_Bar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Pan_Bar.Controls.Add(this.btn_AllAlarmReset);
            this.Pan_Bar.Controls.Add(this.btn_AllServoOn);
            this.Pan_Bar.Controls.Add(this.btn_AllStop);
            this.Pan_Bar.Controls.Add(this.btn_Return);
            this.Pan_Bar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.Pan_Bar.Location = new System.Drawing.Point(0, 691);
            this.Pan_Bar.Name = "Pan_Bar";
            this.Pan_Bar.Size = new System.Drawing.Size(869, 75);
            this.Pan_Bar.TabIndex = 717;
            this.Pan_Bar.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel_Paint);
            // 
            // btn_AllAlarmReset
            // 
            this.btn_AllAlarmReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_AllAlarmReset.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btn_AllAlarmReset.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_AllAlarmReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AllAlarmReset.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btn_AllAlarmReset.ForeColor = System.Drawing.Color.White;
            this.btn_AllAlarmReset.Image = ((System.Drawing.Image)(resources.GetObject("btn_AllAlarmReset.Image")));
            this.btn_AllAlarmReset.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_AllAlarmReset.Location = new System.Drawing.Point(142, 6);
            this.btn_AllAlarmReset.Name = "btn_AllAlarmReset";
            this.btn_AllAlarmReset.Size = new System.Drawing.Size(132, 60);
            this.btn_AllAlarmReset.TabIndex = 14;
            this.btn_AllAlarmReset.TabStop = false;
            this.btn_AllAlarmReset.Text = "ALL ALARM RESET";
            this.btn_AllAlarmReset.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_AllAlarmReset.UseVisualStyleBackColor = false;
            this.btn_AllAlarmReset.Click += new System.EventHandler(this.btn_AllAlarmReset_Click);
            // 
            // btn_AllServoOn
            // 
            this.btn_AllServoOn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_AllServoOn.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btn_AllServoOn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_AllServoOn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AllServoOn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btn_AllServoOn.ForeColor = System.Drawing.Color.White;
            this.btn_AllServoOn.Image = ((System.Drawing.Image)(resources.GetObject("btn_AllServoOn.Image")));
            this.btn_AllServoOn.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_AllServoOn.Location = new System.Drawing.Point(6, 6);
            this.btn_AllServoOn.Name = "btn_AllServoOn";
            this.btn_AllServoOn.Size = new System.Drawing.Size(132, 60);
            this.btn_AllServoOn.TabIndex = 13;
            this.btn_AllServoOn.TabStop = false;
            this.btn_AllServoOn.Text = "ALL SERVO ON";
            this.btn_AllServoOn.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_AllServoOn.UseVisualStyleBackColor = false;
            this.btn_AllServoOn.Click += new System.EventHandler(this.btn_AllServoOn_Click);
            // 
            // btn_AllStop
            // 
            this.btn_AllStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_AllStop.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btn_AllStop.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_AllStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AllStop.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btn_AllStop.ForeColor = System.Drawing.Color.White;
            this.btn_AllStop.Image = ((System.Drawing.Image)(resources.GetObject("btn_AllStop.Image")));
            this.btn_AllStop.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_AllStop.Location = new System.Drawing.Point(594, 6);
            this.btn_AllStop.Name = "btn_AllStop";
            this.btn_AllStop.Size = new System.Drawing.Size(132, 60);
            this.btn_AllStop.TabIndex = 12;
            this.btn_AllStop.TabStop = false;
            this.btn_AllStop.Text = "ALL STOP";
            this.btn_AllStop.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_AllStop.UseVisualStyleBackColor = false;
            this.btn_AllStop.Click += new System.EventHandler(this.btn_AllStop_Click);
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
            this.btn_Return.Location = new System.Drawing.Point(730, 6);
            this.btn_Return.Name = "btn_Return";
            this.btn_Return.Size = new System.Drawing.Size(132, 60);
            this.btn_Return.TabIndex = 11;
            this.btn_Return.TabStop = false;
            this.btn_Return.Text = "RETURN";
            this.btn_Return.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Return.UseVisualStyleBackColor = false;
            this.btn_Return.Click += new System.EventHandler(this.btn_Return_Click);
            // 
            // frmAxisTest
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(869, 766);
            this.ControlBox = false;
            this.Controls.Add(this.Pan_Bar);
            this.Controls.Add(this.DataGrid_Axis);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAxisTest";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AXIS TEST";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmAxisTest_FormClosing);
            this.Load += new System.EventHandler(this.frmAxisTest_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmAxisTest_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.DataGrid_Axis)).EndInit();
            this.Pan_Bar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Timer Timer_Scan;
        internal DataGridView DataGrid_Axis;
        public Panel Pan_Bar;
        public Button btn_AllStop;
        public Button btn_Return;
        public Button btn_AllAlarmReset;
        public Button btn_AllServoOn;
    }
}