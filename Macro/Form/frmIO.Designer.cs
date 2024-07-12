namespace Macro
{
    partial class frmIO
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmIO));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.IO_INPUT = new System.Windows.Forms.TabPage();
            this.In_DataView = new System.Windows.Forms.DataGridView();
            this.Tab_Input = new System.Windows.Forms.TabControl();
            this.Out_DataView_0 = new System.Windows.Forms.DataGridView();
            this.Pan_Bar = new System.Windows.Forms.Panel();
            this.btn_Test = new System.Windows.Forms.Button();
            this.btn_Edit = new System.Windows.Forms.Button();
            this.btn_Return = new System.Windows.Forms.Button();
            this.Timer_Scan = new System.Windows.Forms.Timer(this.components);
            this.Tab_Output = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.IO_INPUT.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.In_DataView)).BeginInit();
            this.Tab_Input.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Out_DataView_0)).BeginInit();
            this.Pan_Bar.SuspendLayout();
            this.Tab_Output.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // IO_INPUT
            // 
            this.IO_INPUT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.IO_INPUT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.IO_INPUT.Controls.Add(this.In_DataView);
            resources.ApplyResources(this.IO_INPUT, "IO_INPUT");
            this.IO_INPUT.Name = "IO_INPUT";
            // 
            // In_DataView
            // 
            this.In_DataView.AllowUserToResizeColumns = false;
            this.In_DataView.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            this.In_DataView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.In_DataView.BackgroundColor = System.Drawing.Color.White;
            this.In_DataView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.In_DataView.ColumnHeadersVisible = false;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.In_DataView.DefaultCellStyle = dataGridViewCellStyle2;
            this.In_DataView.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            resources.ApplyResources(this.In_DataView, "In_DataView");
            this.In_DataView.MultiSelect = false;
            this.In_DataView.Name = "In_DataView";
            this.In_DataView.ReadOnly = true;
            this.In_DataView.RowHeadersVisible = false;
            this.In_DataView.RowTemplate.Height = 23;
            this.In_DataView.RowTemplate.ReadOnly = true;
            // 
            // Tab_Input
            // 
            this.Tab_Input.Controls.Add(this.IO_INPUT);
            resources.ApplyResources(this.Tab_Input, "Tab_Input");
            this.Tab_Input.Name = "Tab_Input";
            this.Tab_Input.SelectedIndex = 0;
            this.Tab_Input.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.Tab_Input.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.TabControl_DrawItem);
            // 
            // Out_DataView_0
            // 
            this.Out_DataView_0.AllowUserToResizeColumns = false;
            this.Out_DataView_0.AllowUserToResizeRows = false;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Out_DataView_0.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.Out_DataView_0.BackgroundColor = System.Drawing.Color.White;
            this.Out_DataView_0.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.Out_DataView_0.ColumnHeadersVisible = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.Out_DataView_0.DefaultCellStyle = dataGridViewCellStyle4;
            this.Out_DataView_0.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            resources.ApplyResources(this.Out_DataView_0, "Out_DataView_0");
            this.Out_DataView_0.MultiSelect = false;
            this.Out_DataView_0.Name = "Out_DataView_0";
            this.Out_DataView_0.ReadOnly = true;
            this.Out_DataView_0.RowHeadersVisible = false;
            this.Out_DataView_0.RowTemplate.Height = 23;
            this.Out_DataView_0.RowTemplate.ReadOnly = true;
            this.Out_DataView_0.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Out_DataView_CellClick);
            // 
            // Pan_Bar
            // 
            this.Pan_Bar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Pan_Bar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Pan_Bar.Controls.Add(this.btn_Test);
            this.Pan_Bar.Controls.Add(this.btn_Edit);
            this.Pan_Bar.Controls.Add(this.btn_Return);
            resources.ApplyResources(this.Pan_Bar, "Pan_Bar");
            this.Pan_Bar.Name = "Pan_Bar";
            this.Pan_Bar.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel_Paint);
            // 
            // btn_Test
            // 
            this.btn_Test.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_Test.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btn_Test.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            resources.ApplyResources(this.btn_Test, "btn_Test");
            this.btn_Test.ForeColor = System.Drawing.Color.White;
            this.btn_Test.Name = "btn_Test";
            this.btn_Test.TabStop = false;
            this.btn_Test.UseVisualStyleBackColor = false;
            this.btn_Test.Click += new System.EventHandler(this.btn_Test_Click);
            // 
            // btn_Edit
            // 
            this.btn_Edit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_Edit.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btn_Edit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            resources.ApplyResources(this.btn_Edit, "btn_Edit");
            this.btn_Edit.ForeColor = System.Drawing.Color.White;
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.TabStop = false;
            this.btn_Edit.UseVisualStyleBackColor = false;
            this.btn_Edit.Click += new System.EventHandler(this.btn_Edit_Click);
            // 
            // btn_Return
            // 
            this.btn_Return.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_Return.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btn_Return.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            resources.ApplyResources(this.btn_Return, "btn_Return");
            this.btn_Return.ForeColor = System.Drawing.Color.White;
            this.btn_Return.Name = "btn_Return";
            this.btn_Return.TabStop = false;
            this.btn_Return.UseVisualStyleBackColor = false;
            this.btn_Return.Click += new System.EventHandler(this.btn_Return_Click);
            // 
            // Timer_Scan
            // 
            this.Timer_Scan.Enabled = true;
            this.Timer_Scan.Tick += new System.EventHandler(this.Timer_Scan_Tick);
            // 
            // Tab_Output
            // 
            this.Tab_Output.Controls.Add(this.tabPage2);
            resources.ApplyResources(this.Tab_Output, "Tab_Output");
            this.Tab_Output.Name = "Tab_Output";
            this.Tab_Output.SelectedIndex = 0;
            this.Tab_Output.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.Tab_Output.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.TabControl_DrawItem);
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.tabPage2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage2.Controls.Add(this.Out_DataView_0);
            resources.ApplyResources(this.tabPage2, "tabPage2");
            this.tabPage2.Name = "tabPage2";
            // 
            // frmIO
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            resources.ApplyResources(this, "$this");
            this.ControlBox = false;
            this.Controls.Add(this.Tab_Output);
            this.Controls.Add(this.Tab_Input);
            this.Controls.Add(this.Pan_Bar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmIO";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.frmIO_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmIO_KeyDown);
            this.IO_INPUT.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.In_DataView)).EndInit();
            this.Tab_Input.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Out_DataView_0)).EndInit();
            this.Pan_Bar.ResumeLayout(false);
            this.Tab_Output.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.TabPage IO_INPUT;
        public System.Windows.Forms.TabControl Tab_Input;
        public System.Windows.Forms.Button btn_Edit;
        public System.Windows.Forms.Button btn_Return;
        public System.Windows.Forms.Button btn_Test;
        public System.Windows.Forms.Panel Pan_Bar;
        internal System.Windows.Forms.Timer Timer_Scan;
        internal System.Windows.Forms.DataGridView Out_DataView_0;
        internal System.Windows.Forms.DataGridView In_DataView;
        public System.Windows.Forms.TabControl Tab_Output;
        public System.Windows.Forms.TabPage tabPage2;
    }
}