using System.Windows.Forms;

namespace Macro
{
    partial class frmTeach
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTeach));
            this.GroupBox3 = new System.Windows.Forms.GroupBox();
            this.btn_Dummy = new System.Windows.Forms.Button();
            this.lbl_Dummy = new System.Windows.Forms.Label();
            this.txt_Dummy = new System.Windows.Forms.TextBox();
            this.chk_Dummy = new System.Windows.Forms.CheckBox();
            this.TabTeach = new System.Windows.Forms.TabControl();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.tab_Camera = new System.Windows.Forms.TabControl();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.pan_Cam_0 = new System.Windows.Forms.Panel();
            this.tabPage7 = new System.Windows.Forms.TabPage();
            this.pan_Cam_1 = new System.Windows.Forms.Panel();
            this.tab_Device = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.txt_EEEERCode = new System.Windows.Forms.TextBox();
            this.lbl_68 = new System.Windows.Forms.Label();
            this.lbl_67 = new System.Windows.Forms.Label();
            this.txt_YSize = new System.Windows.Forms.TextBox();
            this.label47 = new System.Windows.Forms.Label();
            this.txt_LaserOffset_Y = new System.Windows.Forms.TextBox();
            this.lbl_3 = new System.Windows.Forms.Label();
            this.txt_XSize = new System.Windows.Forms.TextBox();
            this.txt_LaserOffset_T = new System.Windows.Forms.TextBox();
            this.txt_ModelCodeStartPos = new System.Windows.Forms.TextBox();
            this.txt_ConfigCodeLength = new System.Windows.Forms.TextBox();
            this.txt_LaserOffset_X = new System.Windows.Forms.TextBox();
            this.label45 = new System.Windows.Forms.Label();
            this.txt_ConfigCodeStartPos = new System.Windows.Forms.TextBox();
            this.label51 = new System.Windows.Forms.Label();
            this.txt_ModelCode = new System.Windows.Forms.TextBox();
            this.label50 = new System.Windows.Forms.Label();
            this.lbl_2 = new System.Windows.Forms.Label();
            this.txt_Laser_Recipe = new System.Windows.Forms.TextBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label108 = new System.Windows.Forms.Label();
            this.label113 = new System.Windows.Forms.Label();
            this.label124 = new System.Windows.Forms.Label();
            this.label129 = new System.Windows.Forms.Label();
            this.lbl_RecipeColor = new System.Windows.Forms.Label();
            this.txt_LaserTextLength = new System.Windows.Forms.TextBox();
            this.lbl_11 = new System.Windows.Forms.Label();
            this.lbl_14 = new System.Windows.Forms.Label();
            this.txt_YTray = new System.Windows.Forms.TextBox();
            this.txt_LaserTextLength_1 = new System.Windows.Forms.TextBox();
            this.lbl_7 = new System.Windows.Forms.Label();
            this.lbl_18 = new System.Windows.Forms.Label();
            this.label127 = new System.Windows.Forms.Label();
            this.txt_LaserTextLength_2 = new System.Windows.Forms.TextBox();
            this.txt_ModelCodeLength = new System.Windows.Forms.TextBox();
            this.lbl_13 = new System.Windows.Forms.Label();
            this.label123 = new System.Windows.Forms.Label();
            this.lbl_17 = new System.Windows.Forms.Label();
            this.lbl_0 = new System.Windows.Forms.Label();
            this.txt_LaserBarcodeSelect = new System.Windows.Forms.TextBox();
            this.lbl_12 = new System.Windows.Forms.Label();
            this.lbl_15 = new System.Windows.Forms.Label();
            this.lbl_1 = new System.Windows.Forms.Label();
            this.lbl_20 = new System.Windows.Forms.Label();
            this.lbl_8 = new System.Windows.Forms.Label();
            this.txt_LaserTextLength_0 = new System.Windows.Forms.TextBox();
            this.txt_PitchMoveXVel = new System.Windows.Forms.TextBox();
            this.cob_LaserTextCnt = new System.Windows.Forms.ComboBox();
            this.txt_CompanyCodeLength = new System.Windows.Forms.TextBox();
            this.lbl_16 = new System.Windows.Forms.Label();
            this.txt_YTrayPitch = new System.Windows.Forms.TextBox();
            this.txt_LaserTextSelect = new System.Windows.Forms.TextBox();
            this.txt_CompanyCodeStartPos = new System.Windows.Forms.TextBox();
            this.lbl_19 = new System.Windows.Forms.Label();
            this.txt_PitchMoveYVel = new System.Windows.Forms.TextBox();
            this.lbl_10 = new System.Windows.Forms.Label();
            this.txt_XTrayPitch = new System.Windows.Forms.TextBox();
            this.lbl_6 = new System.Windows.Forms.Label();
            this.lbl_4 = new System.Windows.Forms.Label();
            this.txt_EEEERCodeLength = new System.Windows.Forms.TextBox();
            this.txt_EEEERCodeStartPos = new System.Windows.Forms.TextBox();
            this.txt_XTray = new System.Windows.Forms.TextBox();
            this.lbl_9 = new System.Windows.Forms.Label();
            this.label42 = new System.Windows.Forms.Label();
            this.lbl_5 = new System.Windows.Forms.Label();
            this.tab_Manual = new System.Windows.Forms.TabControl();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.btn_Manu_2 = new System.Windows.Forms.Button();
            this.btn_Manu_3 = new System.Windows.Forms.Button();
            this.btn_Manu_0 = new System.Windows.Forms.Button();
            this.chk_MarkingTest_UseTopVision = new System.Windows.Forms.CheckBox();
            this.chk_MarkingTest_UseTrayBarcode = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label46 = new System.Windows.Forms.Label();
            this.lbl_MarkResult_T = new System.Windows.Forms.Label();
            this.lbl_MarkResult_Y = new System.Windows.Forms.Label();
            this.btn_Manu_10 = new System.Windows.Forms.Button();
            this.label529 = new System.Windows.Forms.Label();
            this.label530 = new System.Windows.Forms.Label();
            this.lbl_MarkResult_X = new System.Windows.Forms.Label();
            this.chk_MarkingTest_UseLotMarkingData = new System.Windows.Forms.CheckBox();
            this.chk_MarkingTest_UseVisionDecode = new System.Windows.Forms.CheckBox();
            this.chk_MarkingTest_UseLaser = new System.Windows.Forms.CheckBox();
            this.chk_MarkingTest_UseVisionAlign = new System.Windows.Forms.CheckBox();
            this.btn_Manu_1 = new System.Windows.Forms.Button();
            this.picStrip = new System.Windows.Forms.PictureBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.lbl_61 = new System.Windows.Forms.Label();
            this.lbl_59 = new System.Windows.Forms.Label();
            this.lbl_65 = new System.Windows.Forms.Label();
            this.lbl_64 = new System.Windows.Forms.Label();
            this.lbl_47 = new System.Windows.Forms.Label();
            this.lbl_43 = new System.Windows.Forms.Label();
            this.lbl_39 = new System.Windows.Forms.Label();
            this.lbl_35 = new System.Windows.Forms.Label();
            this.lbl_31 = new System.Windows.Forms.Label();
            this.lbl_27 = new System.Windows.Forms.Label();
            this.lbl_23 = new System.Windows.Forms.Label();
            this.lbl_66 = new System.Windows.Forms.Label();
            this.lbl_48 = new System.Windows.Forms.Label();
            this.lbl_44 = new System.Windows.Forms.Label();
            this.lbl_40 = new System.Windows.Forms.Label();
            this.txt_Pos_8 = new System.Windows.Forms.TextBox();
            this.btn_Move_4 = new System.Windows.Forms.Button();
            this.btn_Set_4 = new System.Windows.Forms.Button();
            this.lbl_36 = new System.Windows.Forms.Label();
            this.txt_Pos_4 = new System.Windows.Forms.TextBox();
            this.txt_Vel_8 = new System.Windows.Forms.TextBox();
            this.txt_Vel_4 = new System.Windows.Forms.TextBox();
            this.lbl_32 = new System.Windows.Forms.Label();
            this.txt_Acl_4 = new System.Windows.Forms.TextBox();
            this.txt_Acl_8 = new System.Windows.Forms.TextBox();
            this.lbl_28 = new System.Windows.Forms.Label();
            this.btn_Set_8 = new System.Windows.Forms.Button();
            this.lbl_24 = new System.Windows.Forms.Label();
            this.btn_Move_8 = new System.Windows.Forms.Button();
            this.lbl_63 = new System.Windows.Forms.Label();
            this.lbl_62 = new System.Windows.Forms.Label();
            this.txt_Pos_10 = new System.Windows.Forms.TextBox();
            this.btn_Set_12 = new System.Windows.Forms.Button();
            this.lbl_60 = new System.Windows.Forms.Label();
            this.btn_Move_12 = new System.Windows.Forms.Button();
            this.txt_Acl_12 = new System.Windows.Forms.TextBox();
            this.txt_Vel_10 = new System.Windows.Forms.TextBox();
            this.txt_Vel_12 = new System.Windows.Forms.TextBox();
            this.lbl_46 = new System.Windows.Forms.Label();
            this.lbl_42 = new System.Windows.Forms.Label();
            this.txt_Pos_12 = new System.Windows.Forms.TextBox();
            this.txt_Acl_10 = new System.Windows.Forms.TextBox();
            this.btn_Move_13 = new System.Windows.Forms.Button();
            this.lbl_38 = new System.Windows.Forms.Label();
            this.btn_Set_13 = new System.Windows.Forms.Button();
            this.btn_Move_10 = new System.Windows.Forms.Button();
            this.txt_Pos_13 = new System.Windows.Forms.TextBox();
            this.lbl_34 = new System.Windows.Forms.Label();
            this.lbl_30 = new System.Windows.Forms.Label();
            this.txt_Vel_13 = new System.Windows.Forms.TextBox();
            this.lbl_26 = new System.Windows.Forms.Label();
            this.txt_Acl_13 = new System.Windows.Forms.TextBox();
            this.btn_Set_10 = new System.Windows.Forms.Button();
            this.txt_Acl_5 = new System.Windows.Forms.TextBox();
            this.lbl_22 = new System.Windows.Forms.Label();
            this.txt_Vel_5 = new System.Windows.Forms.TextBox();
            this.lbl_58 = new System.Windows.Forms.Label();
            this.txt_Pos_5 = new System.Windows.Forms.TextBox();
            this.lbl_57 = new System.Windows.Forms.Label();
            this.lbl_56 = new System.Windows.Forms.Label();
            this.lbl_55 = new System.Windows.Forms.Label();
            this.lbl_45 = new System.Windows.Forms.Label();
            this.lbl_41 = new System.Windows.Forms.Label();
            this.lbl_37 = new System.Windows.Forms.Label();
            this.txt_Pos_0 = new System.Windows.Forms.TextBox();
            this.txt_Acl_2 = new System.Windows.Forms.TextBox();
            this.lbl_33 = new System.Windows.Forms.Label();
            this.lbl_29 = new System.Windows.Forms.Label();
            this.txt_Acl_6 = new System.Windows.Forms.TextBox();
            this.lbl_25 = new System.Windows.Forms.Label();
            this.txt_Vel_6 = new System.Windows.Forms.TextBox();
            this.txt_Vel_2 = new System.Windows.Forms.TextBox();
            this.txt_Pos_6 = new System.Windows.Forms.TextBox();
            this.lbl_21 = new System.Windows.Forms.Label();
            this.txt_Pos_7 = new System.Windows.Forms.TextBox();
            this.btn_Set_0 = new System.Windows.Forms.Button();
            this.txt_Vel_7 = new System.Windows.Forms.TextBox();
            this.tab_Jog = new System.Windows.Forms.TabControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btn_Home_3 = new System.Windows.Forms.Button();
            this.lbl_53 = new System.Windows.Forms.Label();
            this.btn_Home_2 = new System.Windows.Forms.Button();
            this.btn_Home_1 = new System.Windows.Forms.Button();
            this.btn_Home_0 = new System.Windows.Forms.Button();
            this.lbl_APos_1 = new System.Windows.Forms.Label();
            this.lbl_52 = new System.Windows.Forms.Label();
            this.btn_LASER_Y_Jog_0 = new System.Windows.Forms.Button();
            this.btn_LASER_Y_Jog_1 = new System.Windows.Forms.Button();
            this.lbl_APos_2 = new System.Windows.Forms.Label();
            this.lbl_51 = new System.Windows.Forms.Label();
            this.btn_CAM_Y_Jog_1 = new System.Windows.Forms.Button();
            this.btn_CAM_Y_Jog_0 = new System.Windows.Forms.Button();
            this.btn_SHUTTLE_X_Jog_0 = new System.Windows.Forms.Button();
            this.btn_SHUTTLE_X_Jog_1 = new System.Windows.Forms.Button();
            this.lbl_APos_3 = new System.Windows.Forms.Label();
            this.lbl_APos_0 = new System.Windows.Forms.Label();
            this.btn_LD_TRAY_Z_Jog_0 = new System.Windows.Forms.Button();
            this.btn_LD_TRAY_Z_Jog_1 = new System.Windows.Forms.Button();
            this.lbl_50 = new System.Windows.Forms.Label();
            this.lbl_54 = new System.Windows.Forms.Label();
            this.rdo_Jog_5 = new System.Windows.Forms.RadioButton();
            this.txt_JogVel = new System.Windows.Forms.TextBox();
            this.txt_JogDistance = new System.Windows.Forms.TextBox();
            this.rdo_Jog_4 = new System.Windows.Forms.RadioButton();
            this.rdo_Jog_3 = new System.Windows.Forms.RadioButton();
            this.rdo_Jog_2 = new System.Windows.Forms.RadioButton();
            this.rdo_Jog_1 = new System.Windows.Forms.RadioButton();
            this.rdo_Jog_0 = new System.Windows.Forms.RadioButton();
            this.lbl_49 = new System.Windows.Forms.Label();
            this.txt_Acl_7 = new System.Windows.Forms.TextBox();
            this.txt_Pos_2 = new System.Windows.Forms.TextBox();
            this.btn_Set_7 = new System.Windows.Forms.Button();
            this.tab_IO = new System.Windows.Forms.TabControl();
            this.tabPage46 = new System.Windows.Forms.TabPage();
            this.lbl_Input_5 = new System.Windows.Forms.Label();
            this.lbl_Input_15 = new System.Windows.Forms.Label();
            this.lbl_Output_12 = new System.Windows.Forms.Label();
            this.lbl_Output_8 = new System.Windows.Forms.Label();
            this.lbl_Input_14 = new System.Windows.Forms.Label();
            this.lbl_Input_2 = new System.Windows.Forms.Label();
            this.lbl_Input_13 = new System.Windows.Forms.Label();
            this.lbl_Input_25 = new System.Windows.Forms.Label();
            this.lbl_Input_12 = new System.Windows.Forms.Label();
            this.lbl_Input_16 = new System.Windows.Forms.Label();
            this.lbl_Input_11 = new System.Windows.Forms.Label();
            this.lbl_Input_24 = new System.Windows.Forms.Label();
            this.lbl_Input_10 = new System.Windows.Forms.Label();
            this.lbl_Input_17 = new System.Windows.Forms.Label();
            this.lbl_Input_9 = new System.Windows.Forms.Label();
            this.lbl_Input_23 = new System.Windows.Forms.Label();
            this.lbl_Input_8 = new System.Windows.Forms.Label();
            this.lbl_Input_18 = new System.Windows.Forms.Label();
            this.lbl_Input_22 = new System.Windows.Forms.Label();
            this.lbl_Input_6 = new System.Windows.Forms.Label();
            this.lbl_Input_19 = new System.Windows.Forms.Label();
            this.lbl_Input_21 = new System.Windows.Forms.Label();
            this.lbl_Input_20 = new System.Windows.Forms.Label();
            this.lbl_Output_13 = new System.Windows.Forms.Label();
            this.lbl_Output_11 = new System.Windows.Forms.Label();
            this.btn_Move_6 = new System.Windows.Forms.Button();
            this.btn_Move_0 = new System.Windows.Forms.Button();
            this.btn_Move_7 = new System.Windows.Forms.Button();
            this.txt_Acl_1 = new System.Windows.Forms.TextBox();
            this.btn_Set_6 = new System.Windows.Forms.Button();
            this.txt_Acl_0 = new System.Windows.Forms.TextBox();
            this.txt_Vel_0 = new System.Windows.Forms.TextBox();
            this.txt_Vel_1 = new System.Windows.Forms.TextBox();
            this.btn_Set_3 = new System.Windows.Forms.Button();
            this.btn_Move_1 = new System.Windows.Forms.Button();
            this.btn_Move_2 = new System.Windows.Forms.Button();
            this.btn_Move_5 = new System.Windows.Forms.Button();
            this.btn_Move_3 = new System.Windows.Forms.Button();
            this.btn_Set_5 = new System.Windows.Forms.Button();
            this.txt_Pos_1 = new System.Windows.Forms.TextBox();
            this.btn_Set_2 = new System.Windows.Forms.Button();
            this.btn_Set_1 = new System.Windows.Forms.Button();
            this.txt_Pos_3 = new System.Windows.Forms.TextBox();
            this.txt_Acl_3 = new System.Windows.Forms.TextBox();
            this.txt_Vel_3 = new System.Windows.Forms.TextBox();
            this.lbl_Output_10 = new System.Windows.Forms.Label();
            this.lbl_Output_6 = new System.Windows.Forms.Label();
            this.lbl_Output_14 = new System.Windows.Forms.Label();
            this.lbl_Input_26 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.lbl_Output_7 = new System.Windows.Forms.Label();
            this.lbl_Output_15 = new System.Windows.Forms.Label();
            this.Timer_Scan = new System.Windows.Forms.Timer(this.components);
            this.Pan_Bottom = new System.Windows.Forms.Panel();
            this.btn_AllStop = new System.Windows.Forms.Button();
            this.btn_CamView = new System.Windows.Forms.Button();
            this.btn_OPStop = new System.Windows.Forms.Button();
            this.btn_Motion = new System.Windows.Forms.Button();
            this.btn_Return = new System.Windows.Forms.Button();
            this.btn_Save = new System.Windows.Forms.Button();
            this.ContextMenuUnit = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.Menu_SelectAll = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.Menu_SelectRow = new System.Windows.Forms.ToolStripMenuItem();
            this.Menu_SelectColumn = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.lbl_Output_9 = new System.Windows.Forms.Label();
            this.lbl_Output_5 = new System.Windows.Forms.Label();
            this.lbl_Output_4 = new System.Windows.Forms.Label();
            this.lbl_Output_3 = new System.Windows.Forms.Label();
            this.lbl_Output_2 = new System.Windows.Forms.Label();
            this.lbl_Output_1 = new System.Windows.Forms.Label();
            this.lbl_Output_0 = new System.Windows.Forms.Label();
            this.pan_Input = new System.Windows.Forms.Panel();
            this.lbl_Input_31 = new System.Windows.Forms.Label();
            this.lbl_Input_30 = new System.Windows.Forms.Label();
            this.lbl_Input_29 = new System.Windows.Forms.Label();
            this.lbl_Input_28 = new System.Windows.Forms.Label();
            this.lbl_Input_27 = new System.Windows.Forms.Label();
            this.lbl_Input_7 = new System.Windows.Forms.Label();
            this.lbl_Input_4 = new System.Windows.Forms.Label();
            this.lbl_Input_3 = new System.Windows.Forms.Label();
            this.lbl_Input_1 = new System.Windows.Forms.Label();
            this.lbl_Input_0 = new System.Windows.Forms.Label();
            this.label427 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabPage31 = new System.Windows.Forms.TabPage();
            this.lbl_Pos_9 = new System.Windows.Forms.Label();
            this.lbl_Pos_8 = new System.Windows.Forms.Label();
            this.lbl_Pos_3 = new System.Windows.Forms.Label();
            this.lbl_Pos_7 = new System.Windows.Forms.Label();
            this.lbl_Pos_2 = new System.Windows.Forms.Label();
            this.lbl_Pos_6 = new System.Windows.Forms.Label();
            this.lbl_Pos_1 = new System.Windows.Forms.Label();
            this.lbl_Pos_0 = new System.Windows.Forms.Label();
            this.lbl_Pos_4 = new System.Windows.Forms.Label();
            this.lbl_Pos_5 = new System.Windows.Forms.Label();
            this.txt_Pos_9 = new System.Windows.Forms.TextBox();
            this.txt_Vel_9 = new System.Windows.Forms.TextBox();
            this.txt_Acl_9 = new System.Windows.Forms.TextBox();
            this.btn_Set_9 = new System.Windows.Forms.Button();
            this.btn_Move_9 = new System.Windows.Forms.Button();
            this.tabPage32 = new System.Windows.Forms.TabPage();
            this.lbl_Pos_19 = new System.Windows.Forms.Label();
            this.lbl_Pos_18 = new System.Windows.Forms.Label();
            this.lbl_Pos_13 = new System.Windows.Forms.Label();
            this.lbl_Pos_17 = new System.Windows.Forms.Label();
            this.lbl_Pos_12 = new System.Windows.Forms.Label();
            this.lbl_Pos_16 = new System.Windows.Forms.Label();
            this.lbl_Pos_11 = new System.Windows.Forms.Label();
            this.lbl_Pos_10 = new System.Windows.Forms.Label();
            this.lbl_Pos_14 = new System.Windows.Forms.Label();
            this.lbl_Pos_15 = new System.Windows.Forms.Label();
            this.txt_Acl_11 = new System.Windows.Forms.TextBox();
            this.btn_Move_14 = new System.Windows.Forms.Button();
            this.btn_Set_14 = new System.Windows.Forms.Button();
            this.txt_Pos_11 = new System.Windows.Forms.TextBox();
            this.txt_Pos_14 = new System.Windows.Forms.TextBox();
            this.txt_Vel_14 = new System.Windows.Forms.TextBox();
            this.txt_Vel_11 = new System.Windows.Forms.TextBox();
            this.txt_Acl_14 = new System.Windows.Forms.TextBox();
            this.btn_Set_18 = new System.Windows.Forms.Button();
            this.btn_Set_11 = new System.Windows.Forms.Button();
            this.btn_Move_18 = new System.Windows.Forms.Button();
            this.btn_Move_11 = new System.Windows.Forms.Button();
            this.txt_Acl_18 = new System.Windows.Forms.TextBox();
            this.btn_Move_15 = new System.Windows.Forms.Button();
            this.btn_Set_15 = new System.Windows.Forms.Button();
            this.txt_Vel_18 = new System.Windows.Forms.TextBox();
            this.txt_Acl_15 = new System.Windows.Forms.TextBox();
            this.txt_Vel_15 = new System.Windows.Forms.TextBox();
            this.txt_Pos_15 = new System.Windows.Forms.TextBox();
            this.btn_Set_19 = new System.Windows.Forms.Button();
            this.txt_Pos_18 = new System.Windows.Forms.TextBox();
            this.btn_Move_19 = new System.Windows.Forms.Button();
            this.btn_Set_17 = new System.Windows.Forms.Button();
            this.btn_Move_17 = new System.Windows.Forms.Button();
            this.txt_Pos_17 = new System.Windows.Forms.TextBox();
            this.txt_Vel_17 = new System.Windows.Forms.TextBox();
            this.txt_Acl_19 = new System.Windows.Forms.TextBox();
            this.txt_Acl_17 = new System.Windows.Forms.TextBox();
            this.txt_Pos_19 = new System.Windows.Forms.TextBox();
            this.txt_Vel_19 = new System.Windows.Forms.TextBox();
            this.btn_Move_16 = new System.Windows.Forms.Button();
            this.btn_Set_16 = new System.Windows.Forms.Button();
            this.txt_Pos_16 = new System.Windows.Forms.TextBox();
            this.txt_Acl_16 = new System.Windows.Forms.TextBox();
            this.txt_Vel_16 = new System.Windows.Forms.TextBox();
<<<<<<< HEAD
<<<<<<< HEAD
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btn_MarkingTestOption = new System.Windows.Forms.Button();
=======
            this.txt_ConfigCode = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
>>>>>>> 2d263d9901e968179343557bec1d7aef7a2a77a9
=======
            this.txt_ConfigCode = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
=======
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btn_MarkingTestOption = new System.Windows.Forms.Button();
>>>>>>> origin/main
>>>>>>> origin/Edit
            this.GroupBox3.SuspendLayout();
            this.TabTeach.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tab_Camera.SuspendLayout();
            this.tabPage6.SuspendLayout();
            this.tabPage7.SuspendLayout();
            this.tab_Device.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.tab_Manual.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picStrip)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.tab_Jog.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tab_IO.SuspendLayout();
            this.tabPage46.SuspendLayout();
            this.Pan_Bottom.SuspendLayout();
            this.ContextMenuUnit.SuspendLayout();
            this.panel2.SuspendLayout();
            this.pan_Input.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.tabPage31.SuspendLayout();
            this.tabPage32.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // GroupBox3
            // 
            this.GroupBox3.Controls.Add(this.btn_Dummy);
            this.GroupBox3.Controls.Add(this.lbl_Dummy);
            this.GroupBox3.Controls.Add(this.txt_Dummy);
            this.GroupBox3.Controls.Add(this.chk_Dummy);
            this.GroupBox3.Location = new System.Drawing.Point(465, 15);
            this.GroupBox3.Name = "GroupBox3";
            this.GroupBox3.Size = new System.Drawing.Size(181, 44);
            this.GroupBox3.TabIndex = 24;
            this.GroupBox3.TabStop = false;
            this.GroupBox3.Text = "배열 더미";
            this.GroupBox3.Visible = false;
            // 
            // btn_Dummy
            // 
            this.btn_Dummy.BackColor = System.Drawing.Color.White;
            this.btn_Dummy.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Dummy.Location = new System.Drawing.Point(190, 20);
            this.btn_Dummy.Name = "btn_Dummy";
            this.btn_Dummy.Size = new System.Drawing.Size(59, 25);
            this.btn_Dummy.TabIndex = 431;
            this.btn_Dummy.Text = "설정";
            this.btn_Dummy.UseVisualStyleBackColor = false;
            // 
            // lbl_Dummy
            // 
            this.lbl_Dummy.AutoSize = true;
            this.lbl_Dummy.Location = new System.Drawing.Point(104, 23);
            this.lbl_Dummy.Name = "lbl_Dummy";
            this.lbl_Dummy.Size = new System.Drawing.Size(29, 17);
            this.lbl_Dummy.TabIndex = 375;
            this.lbl_Dummy.Text = "212";
            this.lbl_Dummy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Dummy
            // 
            this.txt_Dummy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Dummy.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Dummy.Location = new System.Drawing.Point(6, 14);
            this.txt_Dummy.Name = "txt_Dummy";
            this.txt_Dummy.Size = new System.Drawing.Size(33, 25);
            this.txt_Dummy.TabIndex = 374;
            this.txt_Dummy.Text = "0";
            this.txt_Dummy.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_Dummy.Visible = false;
            // 
            // chk_Dummy
            // 
            this.chk_Dummy.AutoSize = true;
            this.chk_Dummy.Location = new System.Drawing.Point(47, 20);
            this.chk_Dummy.Name = "chk_Dummy";
            this.chk_Dummy.Size = new System.Drawing.Size(48, 21);
            this.chk_Dummy.TabIndex = 323;
            this.chk_Dummy.Text = "345";
            this.chk_Dummy.UseVisualStyleBackColor = true;
            // 
            // TabTeach
            // 
            this.TabTeach.Controls.Add(this.tabPage4);
            this.TabTeach.Controls.Add(this.tabPage2);
            this.TabTeach.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TabTeach.ItemSize = new System.Drawing.Size(310, 30);
            this.TabTeach.Location = new System.Drawing.Point(2, 2);
            this.TabTeach.Margin = new System.Windows.Forms.Padding(1);
            this.TabTeach.Multiline = true;
            this.TabTeach.Name = "TabTeach";
            this.TabTeach.SelectedIndex = 0;
            this.TabTeach.Size = new System.Drawing.Size(1269, 796);
            this.TabTeach.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.TabTeach.TabIndex = 15;
            this.TabTeach.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.TabControl_DrawItem);
            // 
            // tabPage4
            // 
            this.tabPage4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.tabPage4.Controls.Add(this.tab_Camera);
            this.tabPage4.Controls.Add(this.tab_Device);
            this.tabPage4.Controls.Add(this.tab_Manual);
            this.tabPage4.Controls.Add(this.picStrip);
            this.tabPage4.ForeColor = System.Drawing.Color.White;
            this.tabPage4.Location = new System.Drawing.Point(4, 34);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(1261, 758);
            this.tabPage4.TabIndex = 22;
            this.tabPage4.Text = "모델 설정 및 수동 동작";
            // 
            // tab_Camera
            // 
            this.tab_Camera.Controls.Add(this.tabPage6);
            this.tab_Camera.Controls.Add(this.tabPage7);
            this.tab_Camera.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.tab_Camera.ItemSize = new System.Drawing.Size(200, 25);
            this.tab_Camera.Location = new System.Drawing.Point(8, 384);
            this.tab_Camera.Margin = new System.Windows.Forms.Padding(1);
            this.tab_Camera.Name = "tab_Camera";
            this.tab_Camera.SelectedIndex = 0;
            this.tab_Camera.Size = new System.Drawing.Size(475, 367);
            this.tab_Camera.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tab_Camera.TabIndex = 1805;
            this.tab_Camera.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.TabControl_DrawItem);
            // 
            // tabPage6
            // 
            this.tabPage6.BackColor = System.Drawing.Color.Black;
            this.tabPage6.Controls.Add(this.pan_Cam_0);
            this.tabPage6.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.tabPage6.ForeColor = System.Drawing.Color.White;
            this.tabPage6.Location = new System.Drawing.Point(4, 29);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Size = new System.Drawing.Size(467, 334);
            this.tabPage6.TabIndex = 4;
            this.tabPage6.Text = "마킹 카메라";
            // 
            // pan_Cam_0
            // 
            this.pan_Cam_0.AutoScroll = true;
            this.pan_Cam_0.BackColor = System.Drawing.Color.Black;
            this.pan_Cam_0.Location = new System.Drawing.Point(3, 4);
            this.pan_Cam_0.Name = "pan_Cam_0";
            this.pan_Cam_0.Size = new System.Drawing.Size(460, 326);
            this.pan_Cam_0.TabIndex = 1321;
            // 
            // tabPage7
            // 
            this.tabPage7.BackColor = System.Drawing.Color.Black;
            this.tabPage7.Controls.Add(this.pan_Cam_1);
            this.tabPage7.Location = new System.Drawing.Point(4, 29);
            this.tabPage7.Name = "tabPage7";
            this.tabPage7.Size = new System.Drawing.Size(467, 334);
            this.tabPage7.TabIndex = 5;
            this.tabPage7.Text = "상부 카메라";
            // 
            // pan_Cam_1
            // 
            this.pan_Cam_1.AutoScroll = true;
            this.pan_Cam_1.BackColor = System.Drawing.Color.Black;
            this.pan_Cam_1.Location = new System.Drawing.Point(3, 4);
            this.pan_Cam_1.Name = "pan_Cam_1";
            this.pan_Cam_1.Size = new System.Drawing.Size(460, 326);
            this.pan_Cam_1.TabIndex = 1322;
            // 
            // tab_Device
            // 
            this.tab_Device.Controls.Add(this.tabPage1);
            this.tab_Device.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.tab_Device.ItemSize = new System.Drawing.Size(150, 25);
            this.tab_Device.Location = new System.Drawing.Point(492, 4);
            this.tab_Device.Margin = new System.Windows.Forms.Padding(1);
            this.tab_Device.Name = "tab_Device";
            this.tab_Device.SelectedIndex = 0;
            this.tab_Device.Size = new System.Drawing.Size(765, 385);
            this.tab_Device.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tab_Device.TabIndex = 1745;
            this.tab_Device.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.TabControl_DrawItem);
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.tabPage1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage1.Controls.Add(this.txt_ConfigCode);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.txt_EEEERCode);
            this.tabPage1.Controls.Add(this.lbl_68);
            this.tabPage1.Controls.Add(this.lbl_67);
            this.tabPage1.Controls.Add(this.txt_YSize);
            this.tabPage1.Controls.Add(this.label47);
            this.tabPage1.Controls.Add(this.txt_LaserOffset_Y);
            this.tabPage1.Controls.Add(this.lbl_3);
            this.tabPage1.Controls.Add(this.txt_XSize);
            this.tabPage1.Controls.Add(this.txt_LaserOffset_T);
            this.tabPage1.Controls.Add(this.txt_ModelCodeStartPos);
            this.tabPage1.Controls.Add(this.txt_ConfigCodeLength);
            this.tabPage1.Controls.Add(this.txt_LaserOffset_X);
            this.tabPage1.Controls.Add(this.label45);
            this.tabPage1.Controls.Add(this.txt_ConfigCodeStartPos);
            this.tabPage1.Controls.Add(this.label51);
            this.tabPage1.Controls.Add(this.txt_ModelCode);
            this.tabPage1.Controls.Add(this.label50);
            this.tabPage1.Controls.Add(this.lbl_2);
            this.tabPage1.Controls.Add(this.txt_Laser_Recipe);
            this.tabPage1.Controls.Add(this.panel4);
            this.tabPage1.Controls.Add(this.lbl_RecipeColor);
            this.tabPage1.Controls.Add(this.txt_LaserTextLength);
            this.tabPage1.Controls.Add(this.lbl_11);
            this.tabPage1.Controls.Add(this.lbl_14);
            this.tabPage1.Controls.Add(this.txt_YTray);
            this.tabPage1.Controls.Add(this.txt_LaserTextLength_1);
            this.tabPage1.Controls.Add(this.lbl_7);
            this.tabPage1.Controls.Add(this.lbl_18);
            this.tabPage1.Controls.Add(this.label127);
            this.tabPage1.Controls.Add(this.txt_LaserTextLength_2);
            this.tabPage1.Controls.Add(this.txt_ModelCodeLength);
            this.tabPage1.Controls.Add(this.lbl_13);
            this.tabPage1.Controls.Add(this.label123);
            this.tabPage1.Controls.Add(this.lbl_17);
            this.tabPage1.Controls.Add(this.lbl_0);
            this.tabPage1.Controls.Add(this.txt_LaserBarcodeSelect);
            this.tabPage1.Controls.Add(this.lbl_12);
            this.tabPage1.Controls.Add(this.lbl_15);
            this.tabPage1.Controls.Add(this.lbl_1);
            this.tabPage1.Controls.Add(this.lbl_20);
            this.tabPage1.Controls.Add(this.lbl_8);
            this.tabPage1.Controls.Add(this.txt_LaserTextLength_0);
            this.tabPage1.Controls.Add(this.txt_PitchMoveXVel);
            this.tabPage1.Controls.Add(this.cob_LaserTextCnt);
            this.tabPage1.Controls.Add(this.txt_CompanyCodeLength);
            this.tabPage1.Controls.Add(this.lbl_16);
            this.tabPage1.Controls.Add(this.txt_YTrayPitch);
            this.tabPage1.Controls.Add(this.txt_LaserTextSelect);
            this.tabPage1.Controls.Add(this.txt_CompanyCodeStartPos);
            this.tabPage1.Controls.Add(this.lbl_19);
            this.tabPage1.Controls.Add(this.txt_PitchMoveYVel);
            this.tabPage1.Controls.Add(this.lbl_10);
            this.tabPage1.Controls.Add(this.txt_XTrayPitch);
            this.tabPage1.Controls.Add(this.lbl_6);
            this.tabPage1.Controls.Add(this.lbl_4);
            this.tabPage1.Controls.Add(this.txt_EEEERCodeLength);
            this.tabPage1.Controls.Add(this.txt_EEEERCodeStartPos);
            this.tabPage1.Controls.Add(this.txt_XTray);
            this.tabPage1.Controls.Add(this.lbl_9);
            this.tabPage1.Controls.Add(this.label42);
            this.tabPage1.Controls.Add(this.lbl_5);
            this.tabPage1.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.tabPage1.ForeColor = System.Drawing.Color.White;
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(757, 352);
            this.tabPage1.TabIndex = 4;
            this.tabPage1.Text = "모델 설정";
            // 
            // txt_EEEERCode
            // 
            this.txt_EEEERCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_EEEERCode.Font = new System.Drawing.Font("Segoe UI", 9.75F);
<<<<<<< HEAD
<<<<<<< HEAD
            this.txt_EEEERCode.Location = new System.Drawing.Point(325, 233);
=======
            this.txt_EEEERCode.Location = new System.Drawing.Point(324, 198);
>>>>>>> 2d263d9901e968179343557bec1d7aef7a2a77a9
=======
            this.txt_EEEERCode.Location = new System.Drawing.Point(324, 198);
=======
            this.txt_EEEERCode.Location = new System.Drawing.Point(325, 233);
>>>>>>> origin/main
>>>>>>> origin/Edit
            this.txt_EEEERCode.Name = "txt_EEEERCode";
            this.txt_EEEERCode.Size = new System.Drawing.Size(65, 25);
            this.txt_EEEERCode.TabIndex = 1870;
            this.txt_EEEERCode.Tag = "3";
            this.txt_EEEERCode.Text = "0";
            this.txt_EEEERCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_68
            // 
            this.lbl_68.BackColor = System.Drawing.Color.Transparent;
            this.lbl_68.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_68.ForeColor = System.Drawing.Color.White;
<<<<<<< HEAD
<<<<<<< HEAD
            this.lbl_68.Location = new System.Drawing.Point(172, 236);
=======
            this.lbl_68.Location = new System.Drawing.Point(171, 203);
>>>>>>> 2d263d9901e968179343557bec1d7aef7a2a77a9
=======
            this.lbl_68.Location = new System.Drawing.Point(171, 203);
=======
            this.lbl_68.Location = new System.Drawing.Point(172, 236);
>>>>>>> origin/main
>>>>>>> origin/Edit
            this.lbl_68.Name = "lbl_68";
            this.lbl_68.Size = new System.Drawing.Size(150, 17);
            this.lbl_68.TabIndex = 1871;
            this.lbl_68.Tag = "0";
            this.lbl_68.Text = "EEEER Code";
            this.lbl_68.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_67
            // 
            this.lbl_67.BackColor = System.Drawing.Color.Transparent;
            this.lbl_67.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_67.ForeColor = System.Drawing.Color.White;
            this.lbl_67.Location = new System.Drawing.Point(420, 240);
            this.lbl_67.Name = "lbl_67";
            this.lbl_67.Size = new System.Drawing.Size(177, 20);
            this.lbl_67.TabIndex = 1745;
            this.lbl_67.Tag = "0";
            this.lbl_67.Text = "마킹 오프셋 X";
            this.lbl_67.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_YSize
            // 
            this.txt_YSize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_YSize.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_YSize.Location = new System.Drawing.Point(325, 3);
            this.txt_YSize.Name = "txt_YSize";
            this.txt_YSize.Size = new System.Drawing.Size(65, 25);
            this.txt_YSize.TabIndex = 1867;
            this.txt_YSize.Tag = "2";
            this.txt_YSize.Text = "0";
            this.txt_YSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label47
            // 
            this.label47.AutoSize = true;
            this.label47.BackColor = System.Drawing.Color.Transparent;
            this.label47.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label47.ForeColor = System.Drawing.Color.White;
            this.label47.Location = new System.Drawing.Point(306, 11);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(15, 17);
            this.label47.TabIndex = 1869;
            this.label47.Tag = "0";
            this.label47.Text = "Y";
            this.label47.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_LaserOffset_Y
            // 
            this.txt_LaserOffset_Y.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_LaserOffset_Y.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_LaserOffset_Y.Location = new System.Drawing.Point(602, 266);
            this.txt_LaserOffset_Y.Name = "txt_LaserOffset_Y";
            this.txt_LaserOffset_Y.Size = new System.Drawing.Size(65, 25);
            this.txt_LaserOffset_Y.TabIndex = 1742;
            this.txt_LaserOffset_Y.Tag = "3";
            this.txt_LaserOffset_Y.Text = "0";
            this.txt_LaserOffset_Y.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_3
            // 
            this.lbl_3.BackColor = System.Drawing.Color.Transparent;
            this.lbl_3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_3.ForeColor = System.Drawing.Color.White;
            this.lbl_3.Location = new System.Drawing.Point(44, 5);
            this.lbl_3.Name = "lbl_3";
            this.lbl_3.Size = new System.Drawing.Size(156, 20);
            this.lbl_3.TabIndex = 1868;
            this.lbl_3.Tag = "0";
            this.lbl_3.Text = "모듈 크기 X";
            this.lbl_3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_XSize
            // 
            this.txt_XSize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_XSize.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_XSize.Location = new System.Drawing.Point(206, 3);
            this.txt_XSize.Name = "txt_XSize";
            this.txt_XSize.Size = new System.Drawing.Size(65, 25);
            this.txt_XSize.TabIndex = 1866;
            this.txt_XSize.Tag = "0";
            this.txt_XSize.Text = "0";
            this.txt_XSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_LaserOffset_T
            // 
            this.txt_LaserOffset_T.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_LaserOffset_T.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_LaserOffset_T.Location = new System.Drawing.Point(602, 294);
            this.txt_LaserOffset_T.Name = "txt_LaserOffset_T";
            this.txt_LaserOffset_T.Size = new System.Drawing.Size(65, 25);
            this.txt_LaserOffset_T.TabIndex = 1743;
            this.txt_LaserOffset_T.Tag = "3";
            this.txt_LaserOffset_T.Text = "0";
            this.txt_LaserOffset_T.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_ModelCodeStartPos
            // 
            this.txt_ModelCodeStartPos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_ModelCodeStartPos.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_ModelCodeStartPos.Location = new System.Drawing.Point(205, 314);
            this.txt_ModelCodeStartPos.Name = "txt_ModelCodeStartPos";
            this.txt_ModelCodeStartPos.Size = new System.Drawing.Size(65, 25);
            this.txt_ModelCodeStartPos.TabIndex = 1860;
            this.txt_ModelCodeStartPos.Tag = "3";
            this.txt_ModelCodeStartPos.Text = "0";
            this.txt_ModelCodeStartPos.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_ConfigCodeLength
            // 
            this.txt_ConfigCodeLength.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_ConfigCodeLength.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_ConfigCodeLength.Location = new System.Drawing.Point(324, 256);
            this.txt_ConfigCodeLength.Name = "txt_ConfigCodeLength";
            this.txt_ConfigCodeLength.Size = new System.Drawing.Size(65, 25);
            this.txt_ConfigCodeLength.TabIndex = 1865;
            this.txt_ConfigCodeLength.Tag = "2";
            this.txt_ConfigCodeLength.Text = "0";
            this.txt_ConfigCodeLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_LaserOffset_X
            // 
            this.txt_LaserOffset_X.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_LaserOffset_X.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_LaserOffset_X.Location = new System.Drawing.Point(602, 238);
            this.txt_LaserOffset_X.Name = "txt_LaserOffset_X";
            this.txt_LaserOffset_X.Size = new System.Drawing.Size(65, 25);
            this.txt_LaserOffset_X.TabIndex = 1739;
            this.txt_LaserOffset_X.Tag = "2";
            this.txt_LaserOffset_X.Text = "0";
            this.txt_LaserOffset_X.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label45
            // 
            this.label45.BackColor = System.Drawing.Color.Transparent;
            this.label45.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label45.ForeColor = System.Drawing.Color.White;
            this.label45.Location = new System.Drawing.Point(162, 119);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(156, 20);
            this.label45.TabIndex = 1731;
            this.label45.Tag = "0";
            this.label45.Text = "Color";
            this.label45.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_ConfigCodeStartPos
            // 
            this.txt_ConfigCodeStartPos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_ConfigCodeStartPos.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_ConfigCodeStartPos.Location = new System.Drawing.Point(205, 254);
            this.txt_ConfigCodeStartPos.Name = "txt_ConfigCodeStartPos";
            this.txt_ConfigCodeStartPos.Size = new System.Drawing.Size(65, 25);
            this.txt_ConfigCodeStartPos.TabIndex = 1864;
            this.txt_ConfigCodeStartPos.Tag = "3";
            this.txt_ConfigCodeStartPos.Text = "0";
            this.txt_ConfigCodeStartPos.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label51
            // 
            this.label51.BackColor = System.Drawing.Color.Transparent;
            this.label51.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label51.ForeColor = System.Drawing.Color.White;
            this.label51.Location = new System.Drawing.Point(540, 294);
            this.label51.Name = "label51";
            this.label51.Size = new System.Drawing.Size(56, 20);
            this.label51.TabIndex = 1741;
            this.label51.Tag = "0";
            this.label51.Text = "T";
            this.label51.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_ModelCode
            // 
            this.txt_ModelCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_ModelCode.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_ModelCode.Location = new System.Drawing.Point(324, 140);
            this.txt_ModelCode.Name = "txt_ModelCode";
            this.txt_ModelCode.Size = new System.Drawing.Size(65, 25);
            this.txt_ModelCode.TabIndex = 1730;
            this.txt_ModelCode.Tag = "3";
            this.txt_ModelCode.Text = "0";
            this.txt_ModelCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label50
            // 
            this.label50.BackColor = System.Drawing.Color.Transparent;
            this.label50.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label50.ForeColor = System.Drawing.Color.White;
            this.label50.Location = new System.Drawing.Point(540, 267);
            this.label50.Name = "label50";
            this.label50.Size = new System.Drawing.Size(56, 20);
            this.label50.TabIndex = 1740;
            this.label50.Tag = "0";
            this.label50.Text = "Y";
            this.label50.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_2
            // 
            this.lbl_2.BackColor = System.Drawing.Color.Transparent;
            this.lbl_2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_2.ForeColor = System.Drawing.Color.White;
            this.lbl_2.Location = new System.Drawing.Point(171, 148);
            this.lbl_2.Name = "lbl_2";
            this.lbl_2.Size = new System.Drawing.Size(150, 17);
            this.lbl_2.TabIndex = 1737;
            this.lbl_2.Tag = "0";
            this.lbl_2.Text = "모델 Code";
            this.lbl_2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_Laser_Recipe
            // 
            this.txt_Laser_Recipe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Laser_Recipe.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.txt_Laser_Recipe.Location = new System.Drawing.Point(530, 16);
            this.txt_Laser_Recipe.Name = "txt_Laser_Recipe";
            this.txt_Laser_Recipe.Size = new System.Drawing.Size(220, 25);
            this.txt_Laser_Recipe.TabIndex = 1725;
            this.txt_Laser_Recipe.Tag = "0";
            this.txt_Laser_Recipe.Text = "0";
            this.txt_Laser_Recipe.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // panel4
            // 
            this.panel4.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel4.BackgroundImage")));
            this.panel4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.label108);
            this.panel4.Controls.Add(this.label113);
            this.panel4.Controls.Add(this.label124);
            this.panel4.Controls.Add(this.label129);
            this.panel4.Location = new System.Drawing.Point(671, 241);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(78, 76);
            this.panel4.TabIndex = 1744;
            // 
            // label108
            // 
            this.label108.AutoSize = true;
            this.label108.BackColor = System.Drawing.Color.Transparent;
            this.label108.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label108.ForeColor = System.Drawing.Color.White;
            this.label108.Location = new System.Drawing.Point(53, 20);
            this.label108.Name = "label108";
            this.label108.Size = new System.Drawing.Size(25, 17);
            this.label108.TabIndex = 1637;
            this.label108.Tag = "0";
            this.label108.Text = "X+";
            this.label108.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label113
            // 
            this.label113.AutoSize = true;
            this.label113.BackColor = System.Drawing.Color.Transparent;
            this.label113.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label113.ForeColor = System.Drawing.Color.White;
            this.label113.Location = new System.Drawing.Point(-1, 20);
            this.label113.Name = "label113";
            this.label113.Size = new System.Drawing.Size(21, 17);
            this.label113.TabIndex = 1636;
            this.label113.Tag = "0";
            this.label113.Text = "X-";
            this.label113.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label124
            // 
            this.label124.AutoSize = true;
            this.label124.BackColor = System.Drawing.Color.Transparent;
            this.label124.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label124.ForeColor = System.Drawing.Color.White;
            this.label124.Location = new System.Drawing.Point(38, 56);
            this.label124.Name = "label124";
            this.label124.Size = new System.Drawing.Size(20, 17);
            this.label124.TabIndex = 1635;
            this.label124.Tag = "0";
            this.label124.Text = "Y-";
            this.label124.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label129
            // 
            this.label129.AutoSize = true;
            this.label129.BackColor = System.Drawing.Color.Transparent;
            this.label129.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label129.ForeColor = System.Drawing.Color.White;
            this.label129.Location = new System.Drawing.Point(38, 0);
            this.label129.Name = "label129";
            this.label129.Size = new System.Drawing.Size(24, 17);
            this.label129.TabIndex = 1634;
            this.label129.Tag = "0";
            this.label129.Text = "Y+";
            this.label129.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_RecipeColor
            // 
            this.lbl_RecipeColor.BackColor = System.Drawing.Color.Blue;
            this.lbl_RecipeColor.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.lbl_RecipeColor.ForeColor = System.Drawing.Color.White;
            this.lbl_RecipeColor.Location = new System.Drawing.Point(325, 115);
            this.lbl_RecipeColor.Name = "lbl_RecipeColor";
            this.lbl_RecipeColor.Size = new System.Drawing.Size(65, 21);
            this.lbl_RecipeColor.TabIndex = 1730;
            this.lbl_RecipeColor.Tag = "0";
            this.lbl_RecipeColor.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_RecipeColor.Click += new System.EventHandler(this.lbl_RecipeColor_Click);
            // 
            // txt_LaserTextLength
            // 
            this.txt_LaserTextLength.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_LaserTextLength.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_LaserTextLength.Location = new System.Drawing.Point(685, 43);
            this.txt_LaserTextLength.Name = "txt_LaserTextLength";
            this.txt_LaserTextLength.Size = new System.Drawing.Size(65, 25);
            this.txt_LaserTextLength.TabIndex = 1731;
            this.txt_LaserTextLength.Tag = "3";
            this.txt_LaserTextLength.Text = "0";
            this.txt_LaserTextLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_11
            // 
            this.lbl_11.BackColor = System.Drawing.Color.Transparent;
            this.lbl_11.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.lbl_11.ForeColor = System.Drawing.Color.White;
            this.lbl_11.Location = new System.Drawing.Point(259, 258);
            this.lbl_11.Name = "lbl_11";
            this.lbl_11.Size = new System.Drawing.Size(61, 20);
            this.lbl_11.TabIndex = 1863;
            this.lbl_11.Tag = "0";
            this.lbl_11.Text = "길이";
            this.lbl_11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_14
            // 
            this.lbl_14.BackColor = System.Drawing.Color.Transparent;
            this.lbl_14.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_14.ForeColor = System.Drawing.Color.White;
            this.lbl_14.Location = new System.Drawing.Point(467, 47);
            this.lbl_14.Name = "lbl_14";
            this.lbl_14.Size = new System.Drawing.Size(215, 17);
            this.lbl_14.TabIndex = 1738;
            this.lbl_14.Tag = "0";
            this.lbl_14.Text = "마킹 문자 길이";
            this.lbl_14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_YTray
            // 
            this.txt_YTray.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_YTray.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_YTray.Location = new System.Drawing.Point(325, 31);
            this.txt_YTray.Name = "txt_YTray";
            this.txt_YTray.Size = new System.Drawing.Size(65, 25);
            this.txt_YTray.TabIndex = 348;
            this.txt_YTray.Tag = "2";
            this.txt_YTray.Text = "0";
            this.txt_YTray.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_LaserTextLength_1
            // 
            this.txt_LaserTextLength_1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_LaserTextLength_1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_LaserTextLength_1.Location = new System.Drawing.Point(685, 126);
            this.txt_LaserTextLength_1.Name = "txt_LaserTextLength_1";
            this.txt_LaserTextLength_1.Size = new System.Drawing.Size(65, 25);
            this.txt_LaserTextLength_1.TabIndex = 1728;
            this.txt_LaserTextLength_1.Tag = "3";
            this.txt_LaserTextLength_1.Text = "0";
            this.txt_LaserTextLength_1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_7
            // 
            this.lbl_7.BackColor = System.Drawing.Color.Transparent;
            this.lbl_7.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.lbl_7.ForeColor = System.Drawing.Color.White;
            this.lbl_7.Location = new System.Drawing.Point(14, 257);
            this.lbl_7.Name = "lbl_7";
            this.lbl_7.Size = new System.Drawing.Size(189, 20);
            this.lbl_7.TabIndex = 1862;
            this.lbl_7.Tag = "0";
            this.lbl_7.Text = "Config Code 시작위치";
            this.lbl_7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_18
            // 
            this.lbl_18.BackColor = System.Drawing.Color.Transparent;
            this.lbl_18.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_18.ForeColor = System.Drawing.Color.White;
            this.lbl_18.Location = new System.Drawing.Point(534, 157);
            this.lbl_18.Name = "lbl_18";
            this.lbl_18.Size = new System.Drawing.Size(150, 17);
            this.lbl_18.TabIndex = 1736;
            this.lbl_18.Tag = "0";
            this.lbl_18.Text = "텍스트 3열 문자 길이";
            this.lbl_18.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label127
            // 
            this.label127.AutoSize = true;
            this.label127.BackColor = System.Drawing.Color.Transparent;
            this.label127.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label127.ForeColor = System.Drawing.Color.White;
            this.label127.Location = new System.Drawing.Point(306, 39);
            this.label127.Name = "label127";
            this.label127.Size = new System.Drawing.Size(15, 17);
            this.label127.TabIndex = 1698;
            this.label127.Tag = "0";
            this.label127.Text = "Y";
            this.label127.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_LaserTextLength_2
            // 
            this.txt_LaserTextLength_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_LaserTextLength_2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_LaserTextLength_2.Location = new System.Drawing.Point(685, 154);
            this.txt_LaserTextLength_2.Name = "txt_LaserTextLength_2";
            this.txt_LaserTextLength_2.Size = new System.Drawing.Size(65, 25);
            this.txt_LaserTextLength_2.TabIndex = 1729;
            this.txt_LaserTextLength_2.Tag = "3";
            this.txt_LaserTextLength_2.Text = "0";
            this.txt_LaserTextLength_2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_ModelCodeLength
            // 
            this.txt_ModelCodeLength.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_ModelCodeLength.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_ModelCodeLength.Location = new System.Drawing.Point(324, 314);
            this.txt_ModelCodeLength.Name = "txt_ModelCodeLength";
            this.txt_ModelCodeLength.Size = new System.Drawing.Size(65, 25);
            this.txt_ModelCodeLength.TabIndex = 1861;
            this.txt_ModelCodeLength.Tag = "2";
            this.txt_ModelCodeLength.Text = "0";
            this.txt_ModelCodeLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_13
            // 
            this.lbl_13.BackColor = System.Drawing.Color.Transparent;
            this.lbl_13.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.lbl_13.ForeColor = System.Drawing.Color.White;
            this.lbl_13.Location = new System.Drawing.Point(396, 19);
            this.lbl_13.Name = "lbl_13";
            this.lbl_13.Size = new System.Drawing.Size(132, 20);
            this.lbl_13.TabIndex = 1732;
            this.lbl_13.Tag = "0";
            this.lbl_13.Text = "레이저 레시피 명";
            this.lbl_13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label123
            // 
            this.label123.AutoSize = true;
            this.label123.BackColor = System.Drawing.Color.Transparent;
            this.label123.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label123.ForeColor = System.Drawing.Color.White;
            this.label123.Location = new System.Drawing.Point(306, 67);
            this.label123.Name = "label123";
            this.label123.Size = new System.Drawing.Size(15, 17);
            this.label123.TabIndex = 1697;
            this.label123.Tag = "0";
            this.label123.Text = "Y";
            this.label123.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_17
            // 
            this.lbl_17.BackColor = System.Drawing.Color.Transparent;
            this.lbl_17.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_17.ForeColor = System.Drawing.Color.White;
            this.lbl_17.Location = new System.Drawing.Point(534, 129);
            this.lbl_17.Name = "lbl_17";
            this.lbl_17.Size = new System.Drawing.Size(150, 17);
            this.lbl_17.TabIndex = 1735;
            this.lbl_17.Tag = "0";
            this.lbl_17.Text = "텍스트 2열 문자 길이";
            this.lbl_17.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_0
            // 
            this.lbl_0.BackColor = System.Drawing.Color.Transparent;
            this.lbl_0.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_0.ForeColor = System.Drawing.Color.White;
            this.lbl_0.Location = new System.Drawing.Point(44, 33);
            this.lbl_0.Name = "lbl_0";
            this.lbl_0.Size = new System.Drawing.Size(156, 20);
            this.lbl_0.TabIndex = 1696;
            this.lbl_0.Tag = "0";
            this.lbl_0.Text = "트레이 X 갯수";
            this.lbl_0.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_LaserBarcodeSelect
            // 
            this.txt_LaserBarcodeSelect.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_LaserBarcodeSelect.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.txt_LaserBarcodeSelect.Location = new System.Drawing.Point(647, 182);
            this.txt_LaserBarcodeSelect.Name = "txt_LaserBarcodeSelect";
            this.txt_LaserBarcodeSelect.Size = new System.Drawing.Size(103, 25);
            this.txt_LaserBarcodeSelect.TabIndex = 1721;
            this.txt_LaserBarcodeSelect.Tag = "0";
            this.txt_LaserBarcodeSelect.Text = "0";
            this.txt_LaserBarcodeSelect.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_12
            // 
            this.lbl_12.BackColor = System.Drawing.Color.Transparent;
            this.lbl_12.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.lbl_12.ForeColor = System.Drawing.Color.White;
            this.lbl_12.Location = new System.Drawing.Point(259, 313);
            this.lbl_12.Name = "lbl_12";
            this.lbl_12.Size = new System.Drawing.Size(61, 20);
            this.lbl_12.TabIndex = 1859;
            this.lbl_12.Tag = "0";
            this.lbl_12.Text = "길이";
            this.lbl_12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_15
            // 
            this.lbl_15.BackColor = System.Drawing.Color.Transparent;
            this.lbl_15.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_15.ForeColor = System.Drawing.Color.White;
            this.lbl_15.Location = new System.Drawing.Point(470, 72);
            this.lbl_15.Name = "lbl_15";
            this.lbl_15.Size = new System.Drawing.Size(195, 20);
            this.lbl_15.TabIndex = 1734;
            this.lbl_15.Tag = "0";
            this.lbl_15.Text = "텍스트 마킹";
            this.lbl_15.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_1
            // 
            this.lbl_1.BackColor = System.Drawing.Color.Transparent;
            this.lbl_1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_1.ForeColor = System.Drawing.Color.White;
            this.lbl_1.Location = new System.Drawing.Point(44, 61);
            this.lbl_1.Name = "lbl_1";
            this.lbl_1.Size = new System.Drawing.Size(156, 20);
            this.lbl_1.TabIndex = 1695;
            this.lbl_1.Tag = "0";
            this.lbl_1.Text = "트레이 X 피치";
            this.lbl_1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_20
            // 
            this.lbl_20.BackColor = System.Drawing.Color.Transparent;
            this.lbl_20.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.lbl_20.ForeColor = System.Drawing.Color.White;
            this.lbl_20.Location = new System.Drawing.Point(530, 212);
            this.lbl_20.Name = "lbl_20";
            this.lbl_20.Size = new System.Drawing.Size(112, 20);
            this.lbl_20.TabIndex = 1724;
            this.lbl_20.Tag = "0";
            this.lbl_20.Text = "텍스트 선택";
            this.lbl_20.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_8
            // 
            this.lbl_8.BackColor = System.Drawing.Color.Transparent;
            this.lbl_8.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.lbl_8.ForeColor = System.Drawing.Color.White;
            this.lbl_8.Location = new System.Drawing.Point(14, 317);
            this.lbl_8.Name = "lbl_8";
            this.lbl_8.Size = new System.Drawing.Size(189, 20);
            this.lbl_8.TabIndex = 1858;
            this.lbl_8.Tag = "0";
            this.lbl_8.Text = "Model Code 시작위치";
            this.lbl_8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_LaserTextLength_0
            // 
            this.txt_LaserTextLength_0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_LaserTextLength_0.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_LaserTextLength_0.Location = new System.Drawing.Point(685, 98);
            this.txt_LaserTextLength_0.Name = "txt_LaserTextLength_0";
            this.txt_LaserTextLength_0.Size = new System.Drawing.Size(65, 25);
            this.txt_LaserTextLength_0.TabIndex = 1726;
            this.txt_LaserTextLength_0.Tag = "3";
            this.txt_LaserTextLength_0.Text = "0";
            this.txt_LaserTextLength_0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_PitchMoveXVel
            // 
            this.txt_PitchMoveXVel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_PitchMoveXVel.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_PitchMoveXVel.Location = new System.Drawing.Point(206, 87);
            this.txt_PitchMoveXVel.Name = "txt_PitchMoveXVel";
            this.txt_PitchMoveXVel.Size = new System.Drawing.Size(65, 25);
            this.txt_PitchMoveXVel.TabIndex = 1699;
            this.txt_PitchMoveXVel.Tag = "1";
            this.txt_PitchMoveXVel.Text = "0";
            this.txt_PitchMoveXVel.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // cob_LaserTextCnt
            // 
            this.cob_LaserTextCnt.FormattingEnabled = true;
            this.cob_LaserTextCnt.Items.AddRange(new object[] {
            "SKIP",
            "1 LINE",
            "2 LINES",
            "3 LINES"});
            this.cob_LaserTextCnt.Location = new System.Drawing.Point(667, 70);
            this.cob_LaserTextCnt.Name = "cob_LaserTextCnt";
            this.cob_LaserTextCnt.Size = new System.Drawing.Size(83, 25);
            this.cob_LaserTextCnt.TabIndex = 1727;
            this.cob_LaserTextCnt.Text = "SKIP";
            // 
            // txt_CompanyCodeLength
            // 
            this.txt_CompanyCodeLength.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_CompanyCodeLength.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_CompanyCodeLength.Location = new System.Drawing.Point(324, 227);
            this.txt_CompanyCodeLength.Name = "txt_CompanyCodeLength";
            this.txt_CompanyCodeLength.Size = new System.Drawing.Size(65, 25);
            this.txt_CompanyCodeLength.TabIndex = 1857;
            this.txt_CompanyCodeLength.Tag = "2";
            this.txt_CompanyCodeLength.Text = "0";
            this.txt_CompanyCodeLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_16
            // 
            this.lbl_16.BackColor = System.Drawing.Color.Transparent;
            this.lbl_16.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_16.ForeColor = System.Drawing.Color.White;
            this.lbl_16.Location = new System.Drawing.Point(534, 101);
            this.lbl_16.Name = "lbl_16";
            this.lbl_16.Size = new System.Drawing.Size(150, 17);
            this.lbl_16.TabIndex = 1733;
            this.lbl_16.Tag = "0";
            this.lbl_16.Text = "텍스트 1열 문자 길이";
            this.lbl_16.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_YTrayPitch
            // 
            this.txt_YTrayPitch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_YTrayPitch.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_YTrayPitch.Location = new System.Drawing.Point(325, 59);
            this.txt_YTrayPitch.Name = "txt_YTrayPitch";
            this.txt_YTrayPitch.Size = new System.Drawing.Size(65, 25);
            this.txt_YTrayPitch.TabIndex = 349;
            this.txt_YTrayPitch.Tag = "3";
            this.txt_YTrayPitch.Text = "0";
            this.txt_YTrayPitch.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_LaserTextSelect
            // 
            this.txt_LaserTextSelect.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_LaserTextSelect.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.txt_LaserTextSelect.Location = new System.Drawing.Point(647, 210);
            this.txt_LaserTextSelect.Name = "txt_LaserTextSelect";
            this.txt_LaserTextSelect.Size = new System.Drawing.Size(103, 25);
            this.txt_LaserTextSelect.TabIndex = 1722;
            this.txt_LaserTextSelect.Tag = "0";
            this.txt_LaserTextSelect.Text = "0";
            this.txt_LaserTextSelect.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_CompanyCodeStartPos
            // 
            this.txt_CompanyCodeStartPos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_CompanyCodeStartPos.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_CompanyCodeStartPos.Location = new System.Drawing.Point(205, 226);
            this.txt_CompanyCodeStartPos.Name = "txt_CompanyCodeStartPos";
            this.txt_CompanyCodeStartPos.Size = new System.Drawing.Size(65, 25);
            this.txt_CompanyCodeStartPos.TabIndex = 1856;
            this.txt_CompanyCodeStartPos.Tag = "3";
            this.txt_CompanyCodeStartPos.Text = "0";
            this.txt_CompanyCodeStartPos.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_19
            // 
            this.lbl_19.BackColor = System.Drawing.Color.Transparent;
            this.lbl_19.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.lbl_19.ForeColor = System.Drawing.Color.White;
            this.lbl_19.Location = new System.Drawing.Point(530, 184);
            this.lbl_19.Name = "lbl_19";
            this.lbl_19.Size = new System.Drawing.Size(112, 20);
            this.lbl_19.TabIndex = 1723;
            this.lbl_19.Tag = "0";
            this.lbl_19.Text = "바코드 선택";
            this.lbl_19.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_PitchMoveYVel
            // 
            this.txt_PitchMoveYVel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_PitchMoveYVel.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_PitchMoveYVel.Location = new System.Drawing.Point(325, 87);
            this.txt_PitchMoveYVel.Name = "txt_PitchMoveYVel";
            this.txt_PitchMoveYVel.Size = new System.Drawing.Size(65, 25);
            this.txt_PitchMoveYVel.TabIndex = 1700;
            this.txt_PitchMoveYVel.Tag = "3";
            this.txt_PitchMoveYVel.Text = "0";
            this.txt_PitchMoveYVel.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_10
            // 
            this.lbl_10.BackColor = System.Drawing.Color.Transparent;
            this.lbl_10.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.lbl_10.ForeColor = System.Drawing.Color.White;
            this.lbl_10.Location = new System.Drawing.Point(259, 229);
            this.lbl_10.Name = "lbl_10";
            this.lbl_10.Size = new System.Drawing.Size(61, 20);
            this.lbl_10.TabIndex = 1855;
            this.lbl_10.Tag = "0";
            this.lbl_10.Text = "길이";
            this.lbl_10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_XTrayPitch
            // 
            this.txt_XTrayPitch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_XTrayPitch.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_XTrayPitch.Location = new System.Drawing.Point(206, 59);
            this.txt_XTrayPitch.Name = "txt_XTrayPitch";
            this.txt_XTrayPitch.Size = new System.Drawing.Size(65, 25);
            this.txt_XTrayPitch.TabIndex = 347;
            this.txt_XTrayPitch.Tag = "1";
            this.txt_XTrayPitch.Text = "0";
            this.txt_XTrayPitch.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_6
            // 
            this.lbl_6.BackColor = System.Drawing.Color.Transparent;
            this.lbl_6.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.lbl_6.ForeColor = System.Drawing.Color.White;
            this.lbl_6.Location = new System.Drawing.Point(14, 229);
            this.lbl_6.Name = "lbl_6";
            this.lbl_6.Size = new System.Drawing.Size(189, 20);
            this.lbl_6.TabIndex = 1854;
            this.lbl_6.Tag = "0";
            this.lbl_6.Text = "Company Code 시작위치";
            this.lbl_6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_4
            // 
            this.lbl_4.BackColor = System.Drawing.Color.Transparent;
            this.lbl_4.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_4.ForeColor = System.Drawing.Color.White;
            this.lbl_4.Location = new System.Drawing.Point(44, 89);
            this.lbl_4.Name = "lbl_4";
            this.lbl_4.Size = new System.Drawing.Size(156, 20);
            this.lbl_4.TabIndex = 1701;
            this.lbl_4.Tag = "0";
            this.lbl_4.Text = "피치 이동 속도 X";
            this.lbl_4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_EEEERCodeLength
            // 
            this.txt_EEEERCodeLength.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_EEEERCodeLength.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_EEEERCodeLength.Location = new System.Drawing.Point(324, 169);
            this.txt_EEEERCodeLength.Name = "txt_EEEERCodeLength";
            this.txt_EEEERCodeLength.Size = new System.Drawing.Size(65, 25);
            this.txt_EEEERCodeLength.TabIndex = 1853;
            this.txt_EEEERCodeLength.Tag = "2";
            this.txt_EEEERCodeLength.Text = "0";
            this.txt_EEEERCodeLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_EEEERCodeStartPos
            // 
            this.txt_EEEERCodeStartPos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_EEEERCodeStartPos.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_EEEERCodeStartPos.Location = new System.Drawing.Point(205, 168);
            this.txt_EEEERCodeStartPos.Name = "txt_EEEERCodeStartPos";
            this.txt_EEEERCodeStartPos.Size = new System.Drawing.Size(65, 25);
            this.txt_EEEERCodeStartPos.TabIndex = 1852;
            this.txt_EEEERCodeStartPos.Tag = "3";
            this.txt_EEEERCodeStartPos.Text = "0";
            this.txt_EEEERCodeStartPos.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_XTray
            // 
            this.txt_XTray.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_XTray.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_XTray.Location = new System.Drawing.Point(206, 31);
            this.txt_XTray.Name = "txt_XTray";
            this.txt_XTray.Size = new System.Drawing.Size(65, 25);
            this.txt_XTray.TabIndex = 0;
            this.txt_XTray.Tag = "0";
            this.txt_XTray.Text = "0";
            this.txt_XTray.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_9
            // 
            this.lbl_9.BackColor = System.Drawing.Color.Transparent;
            this.lbl_9.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.lbl_9.ForeColor = System.Drawing.Color.White;
            this.lbl_9.Location = new System.Drawing.Point(259, 174);
            this.lbl_9.Name = "lbl_9";
            this.lbl_9.Size = new System.Drawing.Size(61, 20);
            this.lbl_9.TabIndex = 1851;
            this.lbl_9.Tag = "0";
            this.lbl_9.Text = "길이";
            this.lbl_9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label42
            // 
            this.label42.AutoSize = true;
            this.label42.BackColor = System.Drawing.Color.Transparent;
            this.label42.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label42.ForeColor = System.Drawing.Color.White;
            this.label42.Location = new System.Drawing.Point(306, 93);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(15, 17);
            this.label42.TabIndex = 1702;
            this.label42.Tag = "0";
            this.label42.Text = "Y";
            this.label42.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_5
            // 
            this.lbl_5.BackColor = System.Drawing.Color.Transparent;
            this.lbl_5.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.lbl_5.ForeColor = System.Drawing.Color.White;
            this.lbl_5.Location = new System.Drawing.Point(14, 171);
            this.lbl_5.Name = "lbl_5";
            this.lbl_5.Size = new System.Drawing.Size(189, 20);
            this.lbl_5.TabIndex = 1850;
            this.lbl_5.Tag = "0";
            this.lbl_5.Text = "EEEER Code 시작위치";
            this.lbl_5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tab_Manual
            // 
            this.tab_Manual.Controls.Add(this.tabPage5);
            this.tab_Manual.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.tab_Manual.ItemSize = new System.Drawing.Size(150, 25);
            this.tab_Manual.Location = new System.Drawing.Point(492, 394);
            this.tab_Manual.Margin = new System.Windows.Forms.Padding(1);
            this.tab_Manual.Name = "tab_Manual";
            this.tab_Manual.SelectedIndex = 0;
            this.tab_Manual.Size = new System.Drawing.Size(765, 357);
            this.tab_Manual.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tab_Manual.TabIndex = 1506;
            this.tab_Manual.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.TabControl_DrawItem);
            // 
            // tabPage5
            // 
            this.tabPage5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.tabPage5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage5.Controls.Add(this.btn_MarkingTestOption);
            this.tabPage5.Controls.Add(this.groupBox2);
            this.tabPage5.Controls.Add(this.btn_Manu_2);
            this.tabPage5.Controls.Add(this.btn_Manu_3);
            this.tabPage5.Controls.Add(this.btn_Manu_0);
            this.tabPage5.Controls.Add(this.groupBox1);
            this.tabPage5.Controls.Add(this.btn_Manu_1);
            this.tabPage5.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.tabPage5.ForeColor = System.Drawing.Color.White;
            this.tabPage5.Location = new System.Drawing.Point(4, 29);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Size = new System.Drawing.Size(757, 324);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "수동 테스트";
            // 
            // btn_Manu_2
            // 
            this.btn_Manu_2.BackColor = System.Drawing.Color.Gray;
            this.btn_Manu_2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Manu_2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Manu_2.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.btn_Manu_2.ForeColor = System.Drawing.Color.White;
            this.btn_Manu_2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Manu_2.Location = new System.Drawing.Point(10, 16);
            this.btn_Manu_2.Name = "btn_Manu_2";
            this.btn_Manu_2.Size = new System.Drawing.Size(194, 44);
            this.btn_Manu_2.TabIndex = 1629;
            this.btn_Manu_2.Text = "로더 트레이 투입";
            this.btn_Manu_2.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_Manu_2.UseVisualStyleBackColor = false;
            this.btn_Manu_2.Click += new System.EventHandler(this.btn_Manu_0_Click);
            // 
            // btn_Manu_3
            // 
            this.btn_Manu_3.BackColor = System.Drawing.Color.Gray;
            this.btn_Manu_3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Manu_3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Manu_3.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.btn_Manu_3.ForeColor = System.Drawing.Color.White;
            this.btn_Manu_3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Manu_3.Location = new System.Drawing.Point(556, 16);
            this.btn_Manu_3.Name = "btn_Manu_3";
            this.btn_Manu_3.Size = new System.Drawing.Size(194, 44);
            this.btn_Manu_3.TabIndex = 1630;
            this.btn_Manu_3.Text = "언로더 트레이 배출";
            this.btn_Manu_3.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_Manu_3.UseVisualStyleBackColor = false;
            this.btn_Manu_3.Click += new System.EventHandler(this.btn_Manu_0_Click);
            // 
            // btn_Manu_0
            // 
            this.btn_Manu_0.BackColor = System.Drawing.Color.Gray;
            this.btn_Manu_0.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Manu_0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Manu_0.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.btn_Manu_0.ForeColor = System.Drawing.Color.White;
            this.btn_Manu_0.Image = ((System.Drawing.Image)(resources.GetObject("btn_Manu_0.Image")));
            this.btn_Manu_0.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Manu_0.Location = new System.Drawing.Point(556, 273);
            this.btn_Manu_0.Name = "btn_Manu_0";
            this.btn_Manu_0.Size = new System.Drawing.Size(194, 44);
            this.btn_Manu_0.TabIndex = 1458;
            this.btn_Manu_0.Text = "수동 테스트 중단";
            this.btn_Manu_0.UseVisualStyleBackColor = false;
            this.btn_Manu_0.Click += new System.EventHandler(this.btn_Manu_0_Click);
            // 
            // chk_MarkingTest_UseTopVision
            // 
            this.chk_MarkingTest_UseTopVision.AutoSize = true;
            this.chk_MarkingTest_UseTopVision.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chk_MarkingTest_UseTopVision.Location = new System.Drawing.Point(15, 51);
            this.chk_MarkingTest_UseTopVision.Name = "chk_MarkingTest_UseTopVision";
            this.chk_MarkingTest_UseTopVision.Size = new System.Drawing.Size(143, 21);
            this.chk_MarkingTest_UseTopVision.TabIndex = 1682;
            this.chk_MarkingTest_UseTopVision.Text = "상부 비전 검사 사용";
            this.chk_MarkingTest_UseTopVision.UseVisualStyleBackColor = true;
            // 
            // chk_MarkingTest_UseTrayBarcode
            // 
            this.chk_MarkingTest_UseTrayBarcode.AutoSize = true;
            this.chk_MarkingTest_UseTrayBarcode.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chk_MarkingTest_UseTrayBarcode.Location = new System.Drawing.Point(15, 24);
            this.chk_MarkingTest_UseTrayBarcode.Name = "chk_MarkingTest_UseTrayBarcode";
            this.chk_MarkingTest_UseTrayBarcode.Size = new System.Drawing.Size(169, 21);
            this.chk_MarkingTest_UseTrayBarcode.TabIndex = 1681;
            this.chk_MarkingTest_UseTrayBarcode.Text = "트레이 바코드 리딩 사용";
            this.chk_MarkingTest_UseTrayBarcode.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.label46);
            this.groupBox1.Controls.Add(this.lbl_MarkResult_T);
            this.groupBox1.Controls.Add(this.lbl_MarkResult_Y);
            this.groupBox1.Controls.Add(this.btn_Manu_10);
            this.groupBox1.Controls.Add(this.label529);
            this.groupBox1.Controls.Add(this.label530);
            this.groupBox1.Controls.Add(this.lbl_MarkResult_X);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(556, 78);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(142, 165);
            this.groupBox1.TabIndex = 1680;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "마킹 측정 결과";
            // 
            // label46
            // 
            this.label46.AutoSize = true;
            this.label46.BackColor = System.Drawing.Color.Transparent;
            this.label46.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label46.ForeColor = System.Drawing.Color.White;
            this.label46.Location = new System.Drawing.Point(14, 22);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(16, 17);
            this.label46.TabIndex = 1656;
            this.label46.Tag = "0";
            this.label46.Text = "X";
            this.label46.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_MarkResult_T
            // 
            this.lbl_MarkResult_T.BackColor = System.Drawing.Color.Gray;
            this.lbl_MarkResult_T.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_MarkResult_T.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_MarkResult_T.ForeColor = System.Drawing.Color.White;
            this.lbl_MarkResult_T.Location = new System.Drawing.Point(35, 74);
            this.lbl_MarkResult_T.Name = "lbl_MarkResult_T";
            this.lbl_MarkResult_T.Size = new System.Drawing.Size(86, 23);
            this.lbl_MarkResult_T.TabIndex = 1645;
            this.lbl_MarkResult_T.Text = "0";
            this.lbl_MarkResult_T.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_MarkResult_T.Visible = false;
            // 
            // lbl_MarkResult_Y
            // 
            this.lbl_MarkResult_Y.BackColor = System.Drawing.Color.Gray;
            this.lbl_MarkResult_Y.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_MarkResult_Y.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_MarkResult_Y.ForeColor = System.Drawing.Color.White;
            this.lbl_MarkResult_Y.Location = new System.Drawing.Point(35, 47);
            this.lbl_MarkResult_Y.Name = "lbl_MarkResult_Y";
            this.lbl_MarkResult_Y.Size = new System.Drawing.Size(86, 23);
            this.lbl_MarkResult_Y.TabIndex = 1644;
            this.lbl_MarkResult_Y.Text = "0";
            this.lbl_MarkResult_Y.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_Manu_10
            // 
            this.btn_Manu_10.BackColor = System.Drawing.Color.Gray;
            this.btn_Manu_10.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Manu_10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Manu_10.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.btn_Manu_10.ForeColor = System.Drawing.Color.White;
            this.btn_Manu_10.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Manu_10.Location = new System.Drawing.Point(14, 109);
            this.btn_Manu_10.Name = "btn_Manu_10";
            this.btn_Manu_10.Size = new System.Drawing.Size(111, 44);
            this.btn_Manu_10.TabIndex = 1643;
            this.btn_Manu_10.Text = "오프셋 적용";
            this.btn_Manu_10.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_Manu_10.UseVisualStyleBackColor = false;
            this.btn_Manu_10.Click += new System.EventHandler(this.btn_Manu_0_Click);
            // 
            // label529
            // 
            this.label529.AutoSize = true;
            this.label529.BackColor = System.Drawing.Color.Transparent;
            this.label529.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label529.ForeColor = System.Drawing.Color.White;
            this.label529.Location = new System.Drawing.Point(14, 76);
            this.label529.Name = "label529";
            this.label529.Size = new System.Drawing.Size(15, 17);
            this.label529.TabIndex = 1642;
            this.label529.Tag = "0";
            this.label529.Text = "T";
            this.label529.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label529.Visible = false;
            // 
            // label530
            // 
            this.label530.AutoSize = true;
            this.label530.BackColor = System.Drawing.Color.Transparent;
            this.label530.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label530.ForeColor = System.Drawing.Color.White;
            this.label530.Location = new System.Drawing.Point(14, 48);
            this.label530.Name = "label530";
            this.label530.Size = new System.Drawing.Size(15, 17);
            this.label530.TabIndex = 1638;
            this.label530.Tag = "0";
            this.label530.Text = "Y";
            this.label530.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_MarkResult_X
            // 
            this.lbl_MarkResult_X.BackColor = System.Drawing.Color.Gray;
            this.lbl_MarkResult_X.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_MarkResult_X.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_MarkResult_X.ForeColor = System.Drawing.Color.White;
            this.lbl_MarkResult_X.Location = new System.Drawing.Point(35, 20);
            this.lbl_MarkResult_X.Name = "lbl_MarkResult_X";
            this.lbl_MarkResult_X.Size = new System.Drawing.Size(86, 23);
            this.lbl_MarkResult_X.TabIndex = 1379;
            this.lbl_MarkResult_X.Text = "0";
            this.lbl_MarkResult_X.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chk_MarkingTest_UseLotMarkingData
            // 
            this.chk_MarkingTest_UseLotMarkingData.AutoSize = true;
            this.chk_MarkingTest_UseLotMarkingData.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chk_MarkingTest_UseLotMarkingData.Location = new System.Drawing.Point(15, 167);
            this.chk_MarkingTest_UseLotMarkingData.Name = "chk_MarkingTest_UseLotMarkingData";
            this.chk_MarkingTest_UseLotMarkingData.Size = new System.Drawing.Size(195, 21);
            this.chk_MarkingTest_UseLotMarkingData.TabIndex = 1640;
            this.chk_MarkingTest_UseLotMarkingData.Text = "무전산 LOT 마킹 데이터 사용";
            this.chk_MarkingTest_UseLotMarkingData.UseVisualStyleBackColor = true;
            // 
            // chk_MarkingTest_UseVisionDecode
            // 
            this.chk_MarkingTest_UseVisionDecode.AutoSize = true;
            this.chk_MarkingTest_UseVisionDecode.Checked = true;
            this.chk_MarkingTest_UseVisionDecode.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_MarkingTest_UseVisionDecode.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chk_MarkingTest_UseVisionDecode.Location = new System.Drawing.Point(15, 138);
            this.chk_MarkingTest_UseVisionDecode.Name = "chk_MarkingTest_UseVisionDecode";
            this.chk_MarkingTest_UseVisionDecode.Size = new System.Drawing.Size(183, 21);
            this.chk_MarkingTest_UseVisionDecode.TabIndex = 1638;
            this.chk_MarkingTest_UseVisionDecode.Text = "비전 디코드/치수검사 사용";
            this.chk_MarkingTest_UseVisionDecode.UseVisualStyleBackColor = true;
            // 
            // chk_MarkingTest_UseLaser
            // 
            this.chk_MarkingTest_UseLaser.AutoSize = true;
            this.chk_MarkingTest_UseLaser.Checked = true;
            this.chk_MarkingTest_UseLaser.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_MarkingTest_UseLaser.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chk_MarkingTest_UseLaser.Location = new System.Drawing.Point(15, 109);
            this.chk_MarkingTest_UseLaser.Name = "chk_MarkingTest_UseLaser";
            this.chk_MarkingTest_UseLaser.Size = new System.Drawing.Size(96, 21);
            this.chk_MarkingTest_UseLaser.TabIndex = 1637;
            this.chk_MarkingTest_UseLaser.Text = "레이저 사용";
            this.chk_MarkingTest_UseLaser.UseVisualStyleBackColor = true;
            // 
            // chk_MarkingTest_UseVisionAlign
            // 
            this.chk_MarkingTest_UseVisionAlign.AutoSize = true;
            this.chk_MarkingTest_UseVisionAlign.Checked = true;
            this.chk_MarkingTest_UseVisionAlign.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_MarkingTest_UseVisionAlign.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chk_MarkingTest_UseVisionAlign.Location = new System.Drawing.Point(15, 80);
            this.chk_MarkingTest_UseVisionAlign.Name = "chk_MarkingTest_UseVisionAlign";
            this.chk_MarkingTest_UseVisionAlign.Size = new System.Drawing.Size(126, 21);
            this.chk_MarkingTest_UseVisionAlign.TabIndex = 1636;
            this.chk_MarkingTest_UseVisionAlign.Text = "비전 얼라인 사용";
            this.chk_MarkingTest_UseVisionAlign.UseVisualStyleBackColor = true;
            // 
            // btn_Manu_1
            // 
            this.btn_Manu_1.BackColor = System.Drawing.Color.Gray;
            this.btn_Manu_1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Manu_1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Manu_1.Font = new System.Drawing.Font("맑은 고딕", 9.75F);
            this.btn_Manu_1.ForeColor = System.Drawing.Color.White;
            this.btn_Manu_1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Manu_1.Location = new System.Drawing.Point(285, 16);
            this.btn_Manu_1.Name = "btn_Manu_1";
            this.btn_Manu_1.Size = new System.Drawing.Size(194, 44);
            this.btn_Manu_1.TabIndex = 1628;
            this.btn_Manu_1.Text = "마킹 테스트";
            this.btn_Manu_1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_Manu_1.UseVisualStyleBackColor = false;
            this.btn_Manu_1.Click += new System.EventHandler(this.btn_Manu_0_Click);
            // 
            // picStrip
            // 
            this.picStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.picStrip.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picStrip.Location = new System.Drawing.Point(7, 8);
            this.picStrip.Name = "picStrip";
            this.picStrip.Size = new System.Drawing.Size(476, 368);
            this.picStrip.TabIndex = 1517;
            this.picStrip.TabStop = false;
            this.picStrip.MouseClick += new System.Windows.Forms.MouseEventHandler(this.picStrip_MouseClick);
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.tabPage2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage2.Controls.Add(this.lbl_61);
            this.tabPage2.Controls.Add(this.lbl_59);
            this.tabPage2.Controls.Add(this.lbl_65);
            this.tabPage2.Controls.Add(this.lbl_64);
            this.tabPage2.Controls.Add(this.lbl_47);
            this.tabPage2.Controls.Add(this.lbl_43);
            this.tabPage2.Controls.Add(this.lbl_39);
            this.tabPage2.Controls.Add(this.lbl_35);
            this.tabPage2.Controls.Add(this.lbl_31);
            this.tabPage2.Controls.Add(this.lbl_27);
            this.tabPage2.Controls.Add(this.lbl_23);
            this.tabPage2.Controls.Add(this.lbl_66);
            this.tabPage2.Controls.Add(this.lbl_48);
            this.tabPage2.Controls.Add(this.lbl_44);
            this.tabPage2.Controls.Add(this.lbl_40);
            this.tabPage2.Controls.Add(this.txt_Pos_8);
            this.tabPage2.Controls.Add(this.btn_Move_4);
            this.tabPage2.Controls.Add(this.btn_Set_4);
            this.tabPage2.Controls.Add(this.lbl_36);
            this.tabPage2.Controls.Add(this.txt_Pos_4);
            this.tabPage2.Controls.Add(this.txt_Vel_8);
            this.tabPage2.Controls.Add(this.txt_Vel_4);
            this.tabPage2.Controls.Add(this.lbl_32);
            this.tabPage2.Controls.Add(this.txt_Acl_4);
            this.tabPage2.Controls.Add(this.txt_Acl_8);
            this.tabPage2.Controls.Add(this.lbl_28);
            this.tabPage2.Controls.Add(this.btn_Set_8);
            this.tabPage2.Controls.Add(this.lbl_24);
            this.tabPage2.Controls.Add(this.btn_Move_8);
            this.tabPage2.Controls.Add(this.lbl_63);
            this.tabPage2.Controls.Add(this.lbl_62);
            this.tabPage2.Controls.Add(this.txt_Pos_10);
            this.tabPage2.Controls.Add(this.btn_Set_12);
            this.tabPage2.Controls.Add(this.lbl_60);
            this.tabPage2.Controls.Add(this.btn_Move_12);
            this.tabPage2.Controls.Add(this.txt_Acl_12);
            this.tabPage2.Controls.Add(this.txt_Vel_10);
            this.tabPage2.Controls.Add(this.txt_Vel_12);
            this.tabPage2.Controls.Add(this.lbl_46);
            this.tabPage2.Controls.Add(this.lbl_42);
            this.tabPage2.Controls.Add(this.txt_Pos_12);
            this.tabPage2.Controls.Add(this.txt_Acl_10);
            this.tabPage2.Controls.Add(this.btn_Move_13);
            this.tabPage2.Controls.Add(this.lbl_38);
            this.tabPage2.Controls.Add(this.btn_Set_13);
            this.tabPage2.Controls.Add(this.btn_Move_10);
            this.tabPage2.Controls.Add(this.txt_Pos_13);
            this.tabPage2.Controls.Add(this.lbl_34);
            this.tabPage2.Controls.Add(this.lbl_30);
            this.tabPage2.Controls.Add(this.txt_Vel_13);
            this.tabPage2.Controls.Add(this.lbl_26);
            this.tabPage2.Controls.Add(this.txt_Acl_13);
            this.tabPage2.Controls.Add(this.btn_Set_10);
            this.tabPage2.Controls.Add(this.txt_Acl_5);
            this.tabPage2.Controls.Add(this.lbl_22);
            this.tabPage2.Controls.Add(this.txt_Vel_5);
            this.tabPage2.Controls.Add(this.lbl_58);
            this.tabPage2.Controls.Add(this.txt_Pos_5);
            this.tabPage2.Controls.Add(this.lbl_57);
            this.tabPage2.Controls.Add(this.lbl_56);
            this.tabPage2.Controls.Add(this.lbl_55);
            this.tabPage2.Controls.Add(this.lbl_45);
            this.tabPage2.Controls.Add(this.lbl_41);
            this.tabPage2.Controls.Add(this.lbl_37);
            this.tabPage2.Controls.Add(this.txt_Pos_0);
            this.tabPage2.Controls.Add(this.txt_Acl_2);
            this.tabPage2.Controls.Add(this.lbl_33);
            this.tabPage2.Controls.Add(this.lbl_29);
            this.tabPage2.Controls.Add(this.txt_Acl_6);
            this.tabPage2.Controls.Add(this.lbl_25);
            this.tabPage2.Controls.Add(this.txt_Vel_6);
            this.tabPage2.Controls.Add(this.txt_Vel_2);
            this.tabPage2.Controls.Add(this.txt_Pos_6);
            this.tabPage2.Controls.Add(this.lbl_21);
            this.tabPage2.Controls.Add(this.txt_Pos_7);
            this.tabPage2.Controls.Add(this.btn_Set_0);
            this.tabPage2.Controls.Add(this.txt_Vel_7);
            this.tabPage2.Controls.Add(this.tab_Jog);
            this.tabPage2.Controls.Add(this.txt_Acl_7);
            this.tabPage2.Controls.Add(this.txt_Pos_2);
            this.tabPage2.Controls.Add(this.btn_Set_7);
            this.tabPage2.Controls.Add(this.tab_IO);
            this.tabPage2.Controls.Add(this.btn_Move_6);
            this.tabPage2.Controls.Add(this.btn_Move_0);
            this.tabPage2.Controls.Add(this.btn_Move_7);
            this.tabPage2.Controls.Add(this.txt_Acl_1);
            this.tabPage2.Controls.Add(this.btn_Set_6);
            this.tabPage2.Controls.Add(this.txt_Acl_0);
            this.tabPage2.Controls.Add(this.txt_Vel_0);
            this.tabPage2.Controls.Add(this.txt_Vel_1);
            this.tabPage2.Controls.Add(this.btn_Set_3);
            this.tabPage2.Controls.Add(this.btn_Move_1);
            this.tabPage2.Controls.Add(this.btn_Move_2);
            this.tabPage2.Controls.Add(this.btn_Move_5);
            this.tabPage2.Controls.Add(this.btn_Move_3);
            this.tabPage2.Controls.Add(this.btn_Set_5);
            this.tabPage2.Controls.Add(this.txt_Pos_1);
            this.tabPage2.Controls.Add(this.btn_Set_2);
            this.tabPage2.Controls.Add(this.btn_Set_1);
            this.tabPage2.Controls.Add(this.txt_Pos_3);
            this.tabPage2.Controls.Add(this.txt_Acl_3);
            this.tabPage2.Controls.Add(this.txt_Vel_3);
            this.tabPage2.ForeColor = System.Drawing.Color.White;
            this.tabPage2.Location = new System.Drawing.Point(4, 34);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(1261, 758);
            this.tabPage2.TabIndex = 16;
            this.tabPage2.Text = "축 위치 설정";
            // 
            // lbl_61
            // 
            this.lbl_61.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_61.ForeColor = System.Drawing.Color.White;
            this.lbl_61.Location = new System.Drawing.Point(14, 293);
            this.lbl_61.Name = "lbl_61";
            this.lbl_61.Size = new System.Drawing.Size(188, 20);
            this.lbl_61.TabIndex = 1754;
            this.lbl_61.Text = "상부 카메라 검사";
            this.lbl_61.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_59
            // 
            this.lbl_59.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_59.ForeColor = System.Drawing.Color.White;
            this.lbl_59.Location = new System.Drawing.Point(14, 236);
            this.lbl_59.Name = "lbl_59";
            this.lbl_59.Size = new System.Drawing.Size(188, 20);
            this.lbl_59.TabIndex = 1753;
            this.lbl_59.Text = "로더 트레이";
            this.lbl_59.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_65
            // 
            this.lbl_65.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_65.ForeColor = System.Drawing.Color.White;
            this.lbl_65.Location = new System.Drawing.Point(14, 470);
            this.lbl_65.Name = "lbl_65";
            this.lbl_65.Size = new System.Drawing.Size(188, 20);
            this.lbl_65.TabIndex = 1751;
            this.lbl_65.Text = "1번 모듈 마킹";
            this.lbl_65.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_64
            // 
            this.lbl_64.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_64.ForeColor = System.Drawing.Color.White;
            this.lbl_64.Location = new System.Drawing.Point(14, 442);
            this.lbl_64.Name = "lbl_64";
            this.lbl_64.Size = new System.Drawing.Size(188, 20);
            this.lbl_64.TabIndex = 1752;
            this.lbl_64.Text = "트레이 바코드 리딩";
            this.lbl_64.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_47
            // 
            this.lbl_47.BackColor = System.Drawing.Color.Gray;
            this.lbl_47.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_47.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_47.ForeColor = System.Drawing.Color.White;
            this.lbl_47.Location = new System.Drawing.Point(473, 417);
            this.lbl_47.Name = "lbl_47";
            this.lbl_47.Size = new System.Drawing.Size(59, 20);
            this.lbl_47.TabIndex = 1750;
            this.lbl_47.Text = "이동";
            this.lbl_47.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_43
            // 
            this.lbl_43.BackColor = System.Drawing.Color.Gray;
            this.lbl_43.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_43.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_43.ForeColor = System.Drawing.Color.White;
            this.lbl_43.Location = new System.Drawing.Point(412, 417);
            this.lbl_43.Name = "lbl_43";
            this.lbl_43.Size = new System.Drawing.Size(59, 20);
            this.lbl_43.TabIndex = 1749;
            this.lbl_43.Text = "설정";
            this.lbl_43.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_39
            // 
            this.lbl_39.BackColor = System.Drawing.Color.Gray;
            this.lbl_39.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_39.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_39.ForeColor = System.Drawing.Color.White;
            this.lbl_39.Location = new System.Drawing.Point(343, 417);
            this.lbl_39.Name = "lbl_39";
            this.lbl_39.Size = new System.Drawing.Size(66, 20);
            this.lbl_39.TabIndex = 1748;
            this.lbl_39.Text = "가속도";
            this.lbl_39.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_35
            // 
            this.lbl_35.BackColor = System.Drawing.Color.Gray;
            this.lbl_35.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_35.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_35.ForeColor = System.Drawing.Color.White;
            this.lbl_35.Location = new System.Drawing.Point(274, 417);
            this.lbl_35.Name = "lbl_35";
            this.lbl_35.Size = new System.Drawing.Size(66, 20);
            this.lbl_35.TabIndex = 1747;
            this.lbl_35.Text = "속도";
            this.lbl_35.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_31
            // 
            this.lbl_31.BackColor = System.Drawing.Color.Gray;
            this.lbl_31.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_31.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_31.ForeColor = System.Drawing.Color.White;
            this.lbl_31.Location = new System.Drawing.Point(205, 417);
            this.lbl_31.Name = "lbl_31";
            this.lbl_31.Size = new System.Drawing.Size(66, 20);
            this.lbl_31.TabIndex = 1746;
            this.lbl_31.Text = "위치";
            this.lbl_31.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_27
            // 
            this.lbl_27.BackColor = System.Drawing.Color.Gray;
            this.lbl_27.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_27.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_27.ForeColor = System.Drawing.Color.White;
            this.lbl_27.Location = new System.Drawing.Point(10, 417);
            this.lbl_27.Name = "lbl_27";
            this.lbl_27.Size = new System.Drawing.Size(192, 20);
            this.lbl_27.TabIndex = 1745;
            this.lbl_27.Text = "위치명";
            this.lbl_27.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_23
            // 
            this.lbl_23.BackColor = System.Drawing.Color.Gray;
            this.lbl_23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_23.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_23.ForeColor = System.Drawing.Color.White;
            this.lbl_23.Location = new System.Drawing.Point(10, 389);
            this.lbl_23.Name = "lbl_23";
            this.lbl_23.Size = new System.Drawing.Size(523, 26);
            this.lbl_23.TabIndex = 1744;
            this.lbl_23.Text = "레이저 Y 축";
            this.lbl_23.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_23.Paint += new System.Windows.Forms.PaintEventHandler(this.Label_Paint);
            // 
            // lbl_66
            // 
            this.lbl_66.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_66.ForeColor = System.Drawing.Color.White;
            this.lbl_66.Location = new System.Drawing.Point(15, 565);
            this.lbl_66.Name = "lbl_66";
            this.lbl_66.Size = new System.Drawing.Size(188, 20);
            this.lbl_66.TabIndex = 1743;
            this.lbl_66.Text = "검사";
            this.lbl_66.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_48
            // 
            this.lbl_48.BackColor = System.Drawing.Color.Gray;
            this.lbl_48.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_48.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_48.ForeColor = System.Drawing.Color.White;
            this.lbl_48.Location = new System.Drawing.Point(474, 540);
            this.lbl_48.Name = "lbl_48";
            this.lbl_48.Size = new System.Drawing.Size(59, 20);
            this.lbl_48.TabIndex = 1742;
            this.lbl_48.Text = "이동";
            this.lbl_48.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_44
            // 
            this.lbl_44.BackColor = System.Drawing.Color.Gray;
            this.lbl_44.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_44.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_44.ForeColor = System.Drawing.Color.White;
            this.lbl_44.Location = new System.Drawing.Point(413, 540);
            this.lbl_44.Name = "lbl_44";
            this.lbl_44.Size = new System.Drawing.Size(59, 20);
            this.lbl_44.TabIndex = 1741;
            this.lbl_44.Text = "설정";
            this.lbl_44.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_40
            // 
            this.lbl_40.BackColor = System.Drawing.Color.Gray;
            this.lbl_40.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_40.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_40.ForeColor = System.Drawing.Color.White;
            this.lbl_40.Location = new System.Drawing.Point(344, 540);
            this.lbl_40.Name = "lbl_40";
            this.lbl_40.Size = new System.Drawing.Size(66, 20);
            this.lbl_40.TabIndex = 1740;
            this.lbl_40.Text = "가속도";
            this.lbl_40.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Pos_8
            // 
            this.txt_Pos_8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Pos_8.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Pos_8.Location = new System.Drawing.Point(205, 348);
            this.txt_Pos_8.Name = "txt_Pos_8";
            this.txt_Pos_8.Size = new System.Drawing.Size(66, 25);
            this.txt_Pos_8.TabIndex = 464;
            this.txt_Pos_8.Text = "0";
            this.txt_Pos_8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_Move_4
            // 
            this.btn_Move_4.BackColor = System.Drawing.Color.Gray;
            this.btn_Move_4.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Move_4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move_4.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Move_4.ForeColor = System.Drawing.Color.White;
            this.btn_Move_4.Location = new System.Drawing.Point(474, 292);
            this.btn_Move_4.Name = "btn_Move_4";
            this.btn_Move_4.Size = new System.Drawing.Size(59, 24);
            this.btn_Move_4.TabIndex = 541;
            this.btn_Move_4.Text = "이동";
            this.btn_Move_4.UseVisualStyleBackColor = false;
            // 
            // btn_Set_4
            // 
            this.btn_Set_4.BackColor = System.Drawing.Color.Gray;
            this.btn_Set_4.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Set_4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set_4.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Set_4.ForeColor = System.Drawing.Color.White;
            this.btn_Set_4.Location = new System.Drawing.Point(412, 292);
            this.btn_Set_4.Name = "btn_Set_4";
            this.btn_Set_4.Size = new System.Drawing.Size(59, 24);
            this.btn_Set_4.TabIndex = 540;
            this.btn_Set_4.Text = "설정";
            this.btn_Set_4.UseVisualStyleBackColor = false;
            // 
            // lbl_36
            // 
            this.lbl_36.BackColor = System.Drawing.Color.Gray;
            this.lbl_36.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_36.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_36.ForeColor = System.Drawing.Color.White;
            this.lbl_36.Location = new System.Drawing.Point(275, 540);
            this.lbl_36.Name = "lbl_36";
            this.lbl_36.Size = new System.Drawing.Size(66, 20);
            this.lbl_36.TabIndex = 1739;
            this.lbl_36.Text = "속도";
            this.lbl_36.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Pos_4
            // 
            this.txt_Pos_4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Pos_4.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Pos_4.Location = new System.Drawing.Point(205, 291);
            this.txt_Pos_4.Name = "txt_Pos_4";
            this.txt_Pos_4.Size = new System.Drawing.Size(66, 25);
            this.txt_Pos_4.TabIndex = 537;
            this.txt_Pos_4.Text = "0";
            this.txt_Pos_4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Vel_8
            // 
            this.txt_Vel_8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Vel_8.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Vel_8.Location = new System.Drawing.Point(274, 348);
            this.txt_Vel_8.Name = "txt_Vel_8";
            this.txt_Vel_8.Size = new System.Drawing.Size(66, 25);
            this.txt_Vel_8.TabIndex = 465;
            this.txt_Vel_8.Text = "0";
            this.txt_Vel_8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Vel_4
            // 
            this.txt_Vel_4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Vel_4.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Vel_4.Location = new System.Drawing.Point(274, 291);
            this.txt_Vel_4.Name = "txt_Vel_4";
            this.txt_Vel_4.Size = new System.Drawing.Size(66, 25);
            this.txt_Vel_4.TabIndex = 538;
            this.txt_Vel_4.Text = "0";
            this.txt_Vel_4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_32
            // 
            this.lbl_32.BackColor = System.Drawing.Color.Gray;
            this.lbl_32.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_32.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_32.ForeColor = System.Drawing.Color.White;
            this.lbl_32.Location = new System.Drawing.Point(206, 540);
            this.lbl_32.Name = "lbl_32";
            this.lbl_32.Size = new System.Drawing.Size(66, 20);
            this.lbl_32.TabIndex = 1738;
            this.lbl_32.Text = "위치";
            this.lbl_32.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Acl_4
            // 
            this.txt_Acl_4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Acl_4.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Acl_4.Location = new System.Drawing.Point(343, 291);
            this.txt_Acl_4.Name = "txt_Acl_4";
            this.txt_Acl_4.Size = new System.Drawing.Size(66, 25);
            this.txt_Acl_4.TabIndex = 539;
            this.txt_Acl_4.Text = "0";
            this.txt_Acl_4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Acl_8
            // 
            this.txt_Acl_8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Acl_8.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Acl_8.Location = new System.Drawing.Point(343, 348);
            this.txt_Acl_8.Name = "txt_Acl_8";
            this.txt_Acl_8.Size = new System.Drawing.Size(66, 25);
            this.txt_Acl_8.TabIndex = 466;
            this.txt_Acl_8.Text = "0";
            this.txt_Acl_8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_28
            // 
            this.lbl_28.BackColor = System.Drawing.Color.Gray;
            this.lbl_28.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_28.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_28.ForeColor = System.Drawing.Color.White;
            this.lbl_28.Location = new System.Drawing.Point(11, 540);
            this.lbl_28.Name = "lbl_28";
            this.lbl_28.Size = new System.Drawing.Size(192, 20);
            this.lbl_28.TabIndex = 1737;
            this.lbl_28.Text = "위치명";
            this.lbl_28.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_Set_8
            // 
            this.btn_Set_8.BackColor = System.Drawing.Color.Gray;
            this.btn_Set_8.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Set_8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set_8.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Set_8.ForeColor = System.Drawing.Color.White;
            this.btn_Set_8.Location = new System.Drawing.Point(412, 349);
            this.btn_Set_8.Name = "btn_Set_8";
            this.btn_Set_8.Size = new System.Drawing.Size(59, 24);
            this.btn_Set_8.TabIndex = 467;
            this.btn_Set_8.Text = "설정";
            this.btn_Set_8.UseVisualStyleBackColor = false;
            // 
            // lbl_24
            // 
            this.lbl_24.BackColor = System.Drawing.Color.Gray;
            this.lbl_24.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_24.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_24.ForeColor = System.Drawing.Color.White;
            this.lbl_24.Location = new System.Drawing.Point(11, 512);
            this.lbl_24.Name = "lbl_24";
            this.lbl_24.Size = new System.Drawing.Size(523, 26);
            this.lbl_24.TabIndex = 1736;
            this.lbl_24.Text = "상부 카메라 Y 축";
            this.lbl_24.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_24.Paint += new System.Windows.Forms.PaintEventHandler(this.Label_Paint);
            // 
            // btn_Move_8
            // 
            this.btn_Move_8.BackColor = System.Drawing.Color.Gray;
            this.btn_Move_8.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Move_8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move_8.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Move_8.ForeColor = System.Drawing.Color.White;
            this.btn_Move_8.Location = new System.Drawing.Point(474, 349);
            this.btn_Move_8.Name = "btn_Move_8";
            this.btn_Move_8.Size = new System.Drawing.Size(59, 24);
            this.btn_Move_8.TabIndex = 468;
            this.btn_Move_8.Text = "이동";
            this.btn_Move_8.UseVisualStyleBackColor = false;
            // 
            // lbl_63
            // 
            this.lbl_63.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_63.ForeColor = System.Drawing.Color.White;
            this.lbl_63.Location = new System.Drawing.Point(15, 349);
            this.lbl_63.Name = "lbl_63";
            this.lbl_63.Size = new System.Drawing.Size(188, 20);
            this.lbl_63.TabIndex = 1735;
            this.lbl_63.Text = "언로더 트레이";
            this.lbl_63.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_62
            // 
            this.lbl_62.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_62.ForeColor = System.Drawing.Color.White;
            this.lbl_62.Location = new System.Drawing.Point(15, 320);
            this.lbl_62.Name = "lbl_62";
            this.lbl_62.Size = new System.Drawing.Size(188, 20);
            this.lbl_62.TabIndex = 1734;
            this.lbl_62.Text = "1번 모듈 마킹";
            this.lbl_62.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_Pos_10
            // 
            this.txt_Pos_10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Pos_10.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Pos_10.Location = new System.Drawing.Point(205, 564);
            this.txt_Pos_10.Name = "txt_Pos_10";
            this.txt_Pos_10.Size = new System.Drawing.Size(66, 25);
            this.txt_Pos_10.TabIndex = 344;
            this.txt_Pos_10.Text = "0";
            this.txt_Pos_10.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_Set_12
            // 
            this.btn_Set_12.BackColor = System.Drawing.Color.Gray;
            this.btn_Set_12.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Set_12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set_12.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Set_12.ForeColor = System.Drawing.Color.Transparent;
            this.btn_Set_12.Location = new System.Drawing.Point(411, 470);
            this.btn_Set_12.Name = "btn_Set_12";
            this.btn_Set_12.Size = new System.Drawing.Size(59, 24);
            this.btn_Set_12.TabIndex = 1199;
            this.btn_Set_12.Text = "설정";
            this.btn_Set_12.UseVisualStyleBackColor = false;
            // 
            // lbl_60
            // 
            this.lbl_60.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_60.ForeColor = System.Drawing.Color.White;
            this.lbl_60.Location = new System.Drawing.Point(15, 264);
            this.lbl_60.Name = "lbl_60";
            this.lbl_60.Size = new System.Drawing.Size(188, 20);
            this.lbl_60.TabIndex = 1732;
            this.lbl_60.Text = "트레이 바코드 리딩";
            this.lbl_60.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btn_Move_12
            // 
            this.btn_Move_12.BackColor = System.Drawing.Color.Gray;
            this.btn_Move_12.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Move_12.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move_12.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Move_12.ForeColor = System.Drawing.Color.Transparent;
            this.btn_Move_12.Location = new System.Drawing.Point(473, 470);
            this.btn_Move_12.Name = "btn_Move_12";
            this.btn_Move_12.Size = new System.Drawing.Size(59, 24);
            this.btn_Move_12.TabIndex = 1200;
            this.btn_Move_12.Text = "이동";
            this.btn_Move_12.UseVisualStyleBackColor = false;
            // 
            // txt_Acl_12
            // 
            this.txt_Acl_12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Acl_12.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Acl_12.Location = new System.Drawing.Point(342, 469);
            this.txt_Acl_12.Name = "txt_Acl_12";
            this.txt_Acl_12.Size = new System.Drawing.Size(66, 25);
            this.txt_Acl_12.TabIndex = 1198;
            this.txt_Acl_12.Text = "0";
            this.txt_Acl_12.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Vel_10
            // 
            this.txt_Vel_10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Vel_10.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Vel_10.Location = new System.Drawing.Point(274, 564);
            this.txt_Vel_10.Name = "txt_Vel_10";
            this.txt_Vel_10.Size = new System.Drawing.Size(66, 25);
            this.txt_Vel_10.TabIndex = 345;
            this.txt_Vel_10.Text = "0";
            this.txt_Vel_10.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Vel_12
            // 
            this.txt_Vel_12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Vel_12.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Vel_12.Location = new System.Drawing.Point(273, 469);
            this.txt_Vel_12.Name = "txt_Vel_12";
            this.txt_Vel_12.Size = new System.Drawing.Size(66, 25);
            this.txt_Vel_12.TabIndex = 1197;
            this.txt_Vel_12.Text = "0";
            this.txt_Vel_12.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_46
            // 
            this.lbl_46.BackColor = System.Drawing.Color.Gray;
            this.lbl_46.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_46.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_46.ForeColor = System.Drawing.Color.White;
            this.lbl_46.Location = new System.Drawing.Point(474, 211);
            this.lbl_46.Name = "lbl_46";
            this.lbl_46.Size = new System.Drawing.Size(59, 20);
            this.lbl_46.TabIndex = 1731;
            this.lbl_46.Text = "이동";
            this.lbl_46.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_42
            // 
            this.lbl_42.BackColor = System.Drawing.Color.Gray;
            this.lbl_42.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_42.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_42.ForeColor = System.Drawing.Color.White;
            this.lbl_42.Location = new System.Drawing.Point(413, 211);
            this.lbl_42.Name = "lbl_42";
            this.lbl_42.Size = new System.Drawing.Size(59, 20);
            this.lbl_42.TabIndex = 1730;
            this.lbl_42.Text = "설정";
            this.lbl_42.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Pos_12
            // 
            this.txt_Pos_12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Pos_12.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Pos_12.Location = new System.Drawing.Point(204, 469);
            this.txt_Pos_12.Name = "txt_Pos_12";
            this.txt_Pos_12.Size = new System.Drawing.Size(66, 25);
            this.txt_Pos_12.TabIndex = 1196;
            this.txt_Pos_12.Text = "0";
            this.txt_Pos_12.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Acl_10
            // 
            this.txt_Acl_10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Acl_10.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Acl_10.Location = new System.Drawing.Point(343, 564);
            this.txt_Acl_10.Name = "txt_Acl_10";
            this.txt_Acl_10.Size = new System.Drawing.Size(66, 25);
            this.txt_Acl_10.TabIndex = 346;
            this.txt_Acl_10.Text = "0";
            this.txt_Acl_10.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_Move_13
            // 
            this.btn_Move_13.BackColor = System.Drawing.Color.Gray;
            this.btn_Move_13.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Move_13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move_13.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Move_13.ForeColor = System.Drawing.Color.Transparent;
            this.btn_Move_13.Location = new System.Drawing.Point(473, 442);
            this.btn_Move_13.Name = "btn_Move_13";
            this.btn_Move_13.Size = new System.Drawing.Size(59, 24);
            this.btn_Move_13.TabIndex = 1300;
            this.btn_Move_13.Text = "이동";
            this.btn_Move_13.UseVisualStyleBackColor = false;
            // 
            // lbl_38
            // 
            this.lbl_38.BackColor = System.Drawing.Color.Gray;
            this.lbl_38.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_38.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_38.ForeColor = System.Drawing.Color.White;
            this.lbl_38.Location = new System.Drawing.Point(344, 211);
            this.lbl_38.Name = "lbl_38";
            this.lbl_38.Size = new System.Drawing.Size(66, 20);
            this.lbl_38.TabIndex = 1729;
            this.lbl_38.Text = "가속도";
            this.lbl_38.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_Set_13
            // 
            this.btn_Set_13.BackColor = System.Drawing.Color.Gray;
            this.btn_Set_13.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Set_13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set_13.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Set_13.ForeColor = System.Drawing.Color.Transparent;
            this.btn_Set_13.Location = new System.Drawing.Point(411, 442);
            this.btn_Set_13.Name = "btn_Set_13";
            this.btn_Set_13.Size = new System.Drawing.Size(59, 24);
            this.btn_Set_13.TabIndex = 1299;
            this.btn_Set_13.Text = "설정";
            this.btn_Set_13.UseVisualStyleBackColor = false;
            // 
            // btn_Move_10
            // 
            this.btn_Move_10.BackColor = System.Drawing.Color.Gray;
            this.btn_Move_10.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Move_10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move_10.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Move_10.ForeColor = System.Drawing.Color.Transparent;
            this.btn_Move_10.Location = new System.Drawing.Point(474, 565);
            this.btn_Move_10.Name = "btn_Move_10";
            this.btn_Move_10.Size = new System.Drawing.Size(59, 24);
            this.btn_Move_10.TabIndex = 348;
            this.btn_Move_10.Text = "이동";
            this.btn_Move_10.UseVisualStyleBackColor = false;
            // 
            // txt_Pos_13
            // 
            this.txt_Pos_13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Pos_13.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Pos_13.Location = new System.Drawing.Point(204, 441);
            this.txt_Pos_13.Name = "txt_Pos_13";
            this.txt_Pos_13.Size = new System.Drawing.Size(66, 25);
            this.txt_Pos_13.TabIndex = 1296;
            this.txt_Pos_13.Text = "0";
            this.txt_Pos_13.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_34
            // 
            this.lbl_34.BackColor = System.Drawing.Color.Gray;
            this.lbl_34.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_34.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_34.ForeColor = System.Drawing.Color.White;
            this.lbl_34.Location = new System.Drawing.Point(275, 211);
            this.lbl_34.Name = "lbl_34";
            this.lbl_34.Size = new System.Drawing.Size(66, 20);
            this.lbl_34.TabIndex = 1728;
            this.lbl_34.Text = "속도";
            this.lbl_34.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_30
            // 
            this.lbl_30.BackColor = System.Drawing.Color.Gray;
            this.lbl_30.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_30.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_30.ForeColor = System.Drawing.Color.White;
            this.lbl_30.Location = new System.Drawing.Point(206, 211);
            this.lbl_30.Name = "lbl_30";
            this.lbl_30.Size = new System.Drawing.Size(66, 20);
            this.lbl_30.TabIndex = 1727;
            this.lbl_30.Text = "위치";
            this.lbl_30.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Vel_13
            // 
            this.txt_Vel_13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Vel_13.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Vel_13.Location = new System.Drawing.Point(273, 441);
            this.txt_Vel_13.Name = "txt_Vel_13";
            this.txt_Vel_13.Size = new System.Drawing.Size(66, 25);
            this.txt_Vel_13.TabIndex = 1297;
            this.txt_Vel_13.Text = "0";
            this.txt_Vel_13.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_26
            // 
            this.lbl_26.BackColor = System.Drawing.Color.Gray;
            this.lbl_26.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_26.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_26.ForeColor = System.Drawing.Color.White;
            this.lbl_26.Location = new System.Drawing.Point(11, 211);
            this.lbl_26.Name = "lbl_26";
            this.lbl_26.Size = new System.Drawing.Size(192, 20);
            this.lbl_26.TabIndex = 1726;
            this.lbl_26.Text = "위치명";
            this.lbl_26.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Acl_13
            // 
            this.txt_Acl_13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Acl_13.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Acl_13.Location = new System.Drawing.Point(342, 441);
            this.txt_Acl_13.Name = "txt_Acl_13";
            this.txt_Acl_13.Size = new System.Drawing.Size(66, 25);
            this.txt_Acl_13.TabIndex = 1298;
            this.txt_Acl_13.Text = "0";
            this.txt_Acl_13.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_Set_10
            // 
            this.btn_Set_10.BackColor = System.Drawing.Color.Gray;
            this.btn_Set_10.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Set_10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set_10.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Set_10.ForeColor = System.Drawing.Color.Transparent;
            this.btn_Set_10.Location = new System.Drawing.Point(412, 565);
            this.btn_Set_10.Name = "btn_Set_10";
            this.btn_Set_10.Size = new System.Drawing.Size(59, 24);
            this.btn_Set_10.TabIndex = 347;
            this.btn_Set_10.Text = "설정";
            this.btn_Set_10.UseVisualStyleBackColor = false;
            // 
            // txt_Acl_5
            // 
            this.txt_Acl_5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Acl_5.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Acl_5.Location = new System.Drawing.Point(343, 235);
            this.txt_Acl_5.Name = "txt_Acl_5";
            this.txt_Acl_5.Size = new System.Drawing.Size(66, 25);
            this.txt_Acl_5.TabIndex = 544;
            this.txt_Acl_5.Text = "0";
            this.txt_Acl_5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_22
            // 
            this.lbl_22.BackColor = System.Drawing.Color.Gray;
            this.lbl_22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_22.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_22.ForeColor = System.Drawing.Color.White;
            this.lbl_22.Location = new System.Drawing.Point(11, 183);
            this.lbl_22.Name = "lbl_22";
            this.lbl_22.Size = new System.Drawing.Size(523, 26);
            this.lbl_22.TabIndex = 1725;
            this.lbl_22.Text = "셔틀 X 축";
            this.lbl_22.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_22.Paint += new System.Windows.Forms.PaintEventHandler(this.Label_Paint);
            // 
            // txt_Vel_5
            // 
            this.txt_Vel_5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Vel_5.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Vel_5.Location = new System.Drawing.Point(274, 235);
            this.txt_Vel_5.Name = "txt_Vel_5";
            this.txt_Vel_5.Size = new System.Drawing.Size(66, 25);
            this.txt_Vel_5.TabIndex = 543;
            this.txt_Vel_5.Text = "0";
            this.txt_Vel_5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_58
            // 
            this.lbl_58.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_58.ForeColor = System.Drawing.Color.White;
            this.lbl_58.Location = new System.Drawing.Point(15, 141);
            this.lbl_58.Name = "lbl_58";
            this.lbl_58.Size = new System.Drawing.Size(188, 20);
            this.lbl_58.TabIndex = 1724;
            this.lbl_58.Text = "하강";
            this.lbl_58.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_Pos_5
            // 
            this.txt_Pos_5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Pos_5.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Pos_5.Location = new System.Drawing.Point(205, 235);
            this.txt_Pos_5.Name = "txt_Pos_5";
            this.txt_Pos_5.Size = new System.Drawing.Size(66, 25);
            this.txt_Pos_5.TabIndex = 542;
            this.txt_Pos_5.Text = "0";
            this.txt_Pos_5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_57
            // 
            this.lbl_57.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_57.ForeColor = System.Drawing.Color.White;
            this.lbl_57.Location = new System.Drawing.Point(15, 113);
            this.lbl_57.Name = "lbl_57";
            this.lbl_57.Size = new System.Drawing.Size(188, 20);
            this.lbl_57.TabIndex = 1723;
            this.lbl_57.Text = "셔틀 안착 하강";
            this.lbl_57.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_56
            // 
            this.lbl_56.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_56.ForeColor = System.Drawing.Color.White;
            this.lbl_56.Location = new System.Drawing.Point(15, 85);
            this.lbl_56.Name = "lbl_56";
            this.lbl_56.Size = new System.Drawing.Size(188, 20);
            this.lbl_56.TabIndex = 1721;
            this.lbl_56.Text = "단분리";
            this.lbl_56.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_55
            // 
            this.lbl_55.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_55.ForeColor = System.Drawing.Color.White;
            this.lbl_55.Location = new System.Drawing.Point(15, 57);
            this.lbl_55.Name = "lbl_55";
            this.lbl_55.Size = new System.Drawing.Size(188, 20);
            this.lbl_55.TabIndex = 1722;
            this.lbl_55.Text = "상승";
            this.lbl_55.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_45
            // 
            this.lbl_45.BackColor = System.Drawing.Color.Gray;
            this.lbl_45.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_45.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_45.ForeColor = System.Drawing.Color.White;
            this.lbl_45.Location = new System.Drawing.Point(474, 32);
            this.lbl_45.Name = "lbl_45";
            this.lbl_45.Size = new System.Drawing.Size(59, 20);
            this.lbl_45.TabIndex = 1695;
            this.lbl_45.Text = "이동";
            this.lbl_45.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_41
            // 
            this.lbl_41.BackColor = System.Drawing.Color.Gray;
            this.lbl_41.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_41.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_41.ForeColor = System.Drawing.Color.White;
            this.lbl_41.Location = new System.Drawing.Point(413, 32);
            this.lbl_41.Name = "lbl_41";
            this.lbl_41.Size = new System.Drawing.Size(59, 20);
            this.lbl_41.TabIndex = 1694;
            this.lbl_41.Text = "설정";
            this.lbl_41.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_37
            // 
            this.lbl_37.BackColor = System.Drawing.Color.Gray;
            this.lbl_37.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_37.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_37.ForeColor = System.Drawing.Color.White;
            this.lbl_37.Location = new System.Drawing.Point(344, 32);
            this.lbl_37.Name = "lbl_37";
            this.lbl_37.Size = new System.Drawing.Size(66, 20);
            this.lbl_37.TabIndex = 1693;
            this.lbl_37.Text = "가속도";
            this.lbl_37.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Pos_0
            // 
            this.txt_Pos_0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Pos_0.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Pos_0.Location = new System.Drawing.Point(205, 56);
            this.txt_Pos_0.Name = "txt_Pos_0";
            this.txt_Pos_0.Size = new System.Drawing.Size(66, 25);
            this.txt_Pos_0.TabIndex = 522;
            this.txt_Pos_0.Text = "0";
            this.txt_Pos_0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Acl_2
            // 
            this.txt_Acl_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Acl_2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Acl_2.Location = new System.Drawing.Point(343, 112);
            this.txt_Acl_2.Name = "txt_Acl_2";
            this.txt_Acl_2.Size = new System.Drawing.Size(66, 25);
            this.txt_Acl_2.TabIndex = 549;
            this.txt_Acl_2.Text = "0";
            this.txt_Acl_2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_33
            // 
            this.lbl_33.BackColor = System.Drawing.Color.Gray;
            this.lbl_33.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_33.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_33.ForeColor = System.Drawing.Color.White;
            this.lbl_33.Location = new System.Drawing.Point(275, 32);
            this.lbl_33.Name = "lbl_33";
            this.lbl_33.Size = new System.Drawing.Size(66, 20);
            this.lbl_33.TabIndex = 1692;
            this.lbl_33.Text = "속도";
            this.lbl_33.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_29
            // 
            this.lbl_29.BackColor = System.Drawing.Color.Gray;
            this.lbl_29.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_29.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_29.ForeColor = System.Drawing.Color.White;
            this.lbl_29.Location = new System.Drawing.Point(206, 32);
            this.lbl_29.Name = "lbl_29";
            this.lbl_29.Size = new System.Drawing.Size(66, 20);
            this.lbl_29.TabIndex = 1691;
            this.lbl_29.Text = "위치";
            this.lbl_29.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Acl_6
            // 
            this.txt_Acl_6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Acl_6.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Acl_6.Location = new System.Drawing.Point(343, 263);
            this.txt_Acl_6.Name = "txt_Acl_6";
            this.txt_Acl_6.Size = new System.Drawing.Size(66, 25);
            this.txt_Acl_6.TabIndex = 429;
            this.txt_Acl_6.Text = "0";
            this.txt_Acl_6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_25
            // 
            this.lbl_25.BackColor = System.Drawing.Color.Gray;
            this.lbl_25.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_25.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_25.ForeColor = System.Drawing.Color.White;
            this.lbl_25.Location = new System.Drawing.Point(11, 32);
            this.lbl_25.Name = "lbl_25";
            this.lbl_25.Size = new System.Drawing.Size(192, 20);
            this.lbl_25.TabIndex = 1690;
            this.lbl_25.Text = "위치명";
            this.lbl_25.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Vel_6
            // 
            this.txt_Vel_6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Vel_6.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Vel_6.Location = new System.Drawing.Point(274, 263);
            this.txt_Vel_6.Name = "txt_Vel_6";
            this.txt_Vel_6.Size = new System.Drawing.Size(66, 25);
            this.txt_Vel_6.TabIndex = 428;
            this.txt_Vel_6.Text = "0";
            this.txt_Vel_6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Vel_2
            // 
            this.txt_Vel_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Vel_2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Vel_2.Location = new System.Drawing.Point(274, 112);
            this.txt_Vel_2.Name = "txt_Vel_2";
            this.txt_Vel_2.Size = new System.Drawing.Size(66, 25);
            this.txt_Vel_2.TabIndex = 548;
            this.txt_Vel_2.Text = "0";
            this.txt_Vel_2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Pos_6
            // 
            this.txt_Pos_6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Pos_6.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Pos_6.Location = new System.Drawing.Point(205, 263);
            this.txt_Pos_6.Name = "txt_Pos_6";
            this.txt_Pos_6.Size = new System.Drawing.Size(66, 25);
            this.txt_Pos_6.TabIndex = 427;
            this.txt_Pos_6.Text = "0";
            this.txt_Pos_6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_21
            // 
            this.lbl_21.BackColor = System.Drawing.Color.Gray;
            this.lbl_21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_21.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_21.ForeColor = System.Drawing.Color.White;
            this.lbl_21.Location = new System.Drawing.Point(11, 4);
            this.lbl_21.Name = "lbl_21";
            this.lbl_21.Size = new System.Drawing.Size(523, 26);
            this.lbl_21.TabIndex = 1689;
            this.lbl_21.Text = "로더 트레이 Z 축";
            this.lbl_21.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_21.Paint += new System.Windows.Forms.PaintEventHandler(this.Label_Paint);
            // 
            // txt_Pos_7
            // 
            this.txt_Pos_7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Pos_7.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Pos_7.Location = new System.Drawing.Point(205, 319);
            this.txt_Pos_7.Name = "txt_Pos_7";
            this.txt_Pos_7.Size = new System.Drawing.Size(66, 25);
            this.txt_Pos_7.TabIndex = 432;
            this.txt_Pos_7.Text = "0";
            this.txt_Pos_7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_Set_0
            // 
            this.btn_Set_0.BackColor = System.Drawing.Color.Gray;
            this.btn_Set_0.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Set_0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set_0.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Set_0.ForeColor = System.Drawing.Color.White;
            this.btn_Set_0.Location = new System.Drawing.Point(412, 57);
            this.btn_Set_0.Name = "btn_Set_0";
            this.btn_Set_0.Size = new System.Drawing.Size(59, 24);
            this.btn_Set_0.TabIndex = 525;
            this.btn_Set_0.Text = "설정";
            this.btn_Set_0.UseVisualStyleBackColor = false;
            // 
            // txt_Vel_7
            // 
            this.txt_Vel_7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Vel_7.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Vel_7.Location = new System.Drawing.Point(274, 319);
            this.txt_Vel_7.Name = "txt_Vel_7";
            this.txt_Vel_7.Size = new System.Drawing.Size(66, 25);
            this.txt_Vel_7.TabIndex = 433;
            this.txt_Vel_7.Text = "0";
            this.txt_Vel_7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tab_Jog
            // 
            this.tab_Jog.Controls.Add(this.tabPage3);
            this.tab_Jog.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.tab_Jog.ItemSize = new System.Drawing.Size(230, 22);
            this.tab_Jog.Location = new System.Drawing.Point(547, 3);
            this.tab_Jog.Margin = new System.Windows.Forms.Padding(1);
            this.tab_Jog.Name = "tab_Jog";
            this.tab_Jog.SelectedIndex = 0;
            this.tab_Jog.Size = new System.Drawing.Size(711, 429);
            this.tab_Jog.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tab_Jog.TabIndex = 1688;
            this.tab_Jog.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.TabControl_DrawItem);
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.tabPage3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage3.Controls.Add(this.btn_Home_3);
            this.tabPage3.Controls.Add(this.lbl_53);
            this.tabPage3.Controls.Add(this.btn_Home_2);
            this.tabPage3.Controls.Add(this.btn_Home_1);
            this.tabPage3.Controls.Add(this.btn_Home_0);
            this.tabPage3.Controls.Add(this.lbl_APos_1);
            this.tabPage3.Controls.Add(this.lbl_52);
            this.tabPage3.Controls.Add(this.btn_LASER_Y_Jog_0);
            this.tabPage3.Controls.Add(this.btn_LASER_Y_Jog_1);
            this.tabPage3.Controls.Add(this.lbl_APos_2);
            this.tabPage3.Controls.Add(this.lbl_51);
            this.tabPage3.Controls.Add(this.btn_CAM_Y_Jog_1);
            this.tabPage3.Controls.Add(this.btn_CAM_Y_Jog_0);
            this.tabPage3.Controls.Add(this.btn_SHUTTLE_X_Jog_0);
            this.tabPage3.Controls.Add(this.btn_SHUTTLE_X_Jog_1);
            this.tabPage3.Controls.Add(this.lbl_APos_3);
            this.tabPage3.Controls.Add(this.lbl_APos_0);
            this.tabPage3.Controls.Add(this.btn_LD_TRAY_Z_Jog_0);
            this.tabPage3.Controls.Add(this.btn_LD_TRAY_Z_Jog_1);
            this.tabPage3.Controls.Add(this.lbl_50);
            this.tabPage3.Controls.Add(this.lbl_54);
            this.tabPage3.Controls.Add(this.rdo_Jog_5);
            this.tabPage3.Controls.Add(this.txt_JogVel);
            this.tabPage3.Controls.Add(this.txt_JogDistance);
            this.tabPage3.Controls.Add(this.rdo_Jog_4);
            this.tabPage3.Controls.Add(this.rdo_Jog_3);
            this.tabPage3.Controls.Add(this.rdo_Jog_2);
            this.tabPage3.Controls.Add(this.rdo_Jog_1);
            this.tabPage3.Controls.Add(this.rdo_Jog_0);
            this.tabPage3.Controls.Add(this.lbl_49);
            this.tabPage3.ForeColor = System.Drawing.Color.Black;
            this.tabPage3.Location = new System.Drawing.Point(4, 26);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(703, 399);
            this.tabPage3.TabIndex = 4;
            this.tabPage3.Text = "축 조그 이동";
            // 
            // btn_Home_3
            // 
            this.btn_Home_3.BackColor = System.Drawing.Color.White;
            this.btn_Home_3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Home_3.Image = ((System.Drawing.Image)(resources.GetObject("btn_Home_3.Image")));
            this.btn_Home_3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Home_3.Location = new System.Drawing.Point(564, 181);
            this.btn_Home_3.Name = "btn_Home_3";
            this.btn_Home_3.Size = new System.Drawing.Size(83, 59);
            this.btn_Home_3.TabIndex = 1695;
            this.btn_Home_3.Text = "원점";
            this.btn_Home_3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_Home_3.UseVisualStyleBackColor = false;
            this.btn_Home_3.Click += new System.EventHandler(this.btn_Home_Click);
            // 
            // lbl_53
            // 
            this.lbl_53.AutoSize = true;
            this.lbl_53.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_53.ForeColor = System.Drawing.Color.White;
            this.lbl_53.Location = new System.Drawing.Point(582, 157);
            this.lbl_53.Name = "lbl_53";
            this.lbl_53.Size = new System.Drawing.Size(47, 17);
            this.lbl_53.TabIndex = 1694;
            this.lbl_53.Text = "언로더";
            this.lbl_53.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_Home_2
            // 
            this.btn_Home_2.BackColor = System.Drawing.Color.White;
            this.btn_Home_2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Home_2.Image = ((System.Drawing.Image)(resources.GetObject("btn_Home_2.Image")));
            this.btn_Home_2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Home_2.Location = new System.Drawing.Point(445, 315);
            this.btn_Home_2.Name = "btn_Home_2";
            this.btn_Home_2.Size = new System.Drawing.Size(83, 59);
            this.btn_Home_2.TabIndex = 1693;
            this.btn_Home_2.Text = "원점";
            this.btn_Home_2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_Home_2.UseVisualStyleBackColor = false;
            this.btn_Home_2.Click += new System.EventHandler(this.btn_Home_Click);
            // 
            // btn_Home_1
            // 
            this.btn_Home_1.BackColor = System.Drawing.Color.White;
            this.btn_Home_1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Home_1.Image = ((System.Drawing.Image)(resources.GetObject("btn_Home_1.Image")));
            this.btn_Home_1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Home_1.Location = new System.Drawing.Point(407, 120);
            this.btn_Home_1.Name = "btn_Home_1";
            this.btn_Home_1.Size = new System.Drawing.Size(83, 59);
            this.btn_Home_1.TabIndex = 1692;
            this.btn_Home_1.Text = "원점";
            this.btn_Home_1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_Home_1.UseVisualStyleBackColor = false;
            this.btn_Home_1.Click += new System.EventHandler(this.btn_Home_Click);
            // 
            // btn_Home_0
            // 
            this.btn_Home_0.BackColor = System.Drawing.Color.White;
            this.btn_Home_0.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Home_0.Image = ((System.Drawing.Image)(resources.GetObject("btn_Home_0.Image")));
            this.btn_Home_0.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_Home_0.Location = new System.Drawing.Point(39, 275);
            this.btn_Home_0.Name = "btn_Home_0";
            this.btn_Home_0.Size = new System.Drawing.Size(83, 59);
            this.btn_Home_0.TabIndex = 1691;
            this.btn_Home_0.Text = "원점";
            this.btn_Home_0.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_Home_0.UseVisualStyleBackColor = false;
            this.btn_Home_0.Click += new System.EventHandler(this.btn_Home_Click);
            // 
            // lbl_APos_1
            // 
            this.lbl_APos_1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_APos_1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lbl_APos_1.Location = new System.Drawing.Point(378, 346);
            this.lbl_APos_1.Name = "lbl_APos_1";
            this.lbl_APos_1.Size = new System.Drawing.Size(61, 19);
            this.lbl_APos_1.TabIndex = 1690;
            this.lbl_APos_1.Text = "0000.00";
            this.lbl_APos_1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_52
            // 
            this.lbl_52.AutoSize = true;
            this.lbl_52.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_52.ForeColor = System.Drawing.Color.White;
            this.lbl_52.Location = new System.Drawing.Point(376, 328);
            this.lbl_52.Name = "lbl_52";
            this.lbl_52.Size = new System.Drawing.Size(58, 17);
            this.lbl_52.TabIndex = 1689;
            this.lbl_52.Text = "레이저 Y";
            this.lbl_52.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_LASER_Y_Jog_0
            // 
            this.btn_LASER_Y_Jog_0.BackColor = System.Drawing.Color.White;
            this.btn_LASER_Y_Jog_0.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.btn_LASER_Y_Jog_0.ForeColor = System.Drawing.Color.Black;
            this.btn_LASER_Y_Jog_0.Image = ((System.Drawing.Image)(resources.GetObject("btn_LASER_Y_Jog_0.Image")));
            this.btn_LASER_Y_Jog_0.Location = new System.Drawing.Point(289, 318);
            this.btn_LASER_Y_Jog_0.Name = "btn_LASER_Y_Jog_0";
            this.btn_LASER_Y_Jog_0.Size = new System.Drawing.Size(63, 59);
            this.btn_LASER_Y_Jog_0.TabIndex = 1687;
            this.btn_LASER_Y_Jog_0.Text = "Y-";
            this.btn_LASER_Y_Jog_0.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btn_LASER_Y_Jog_0.UseVisualStyleBackColor = false;
            this.btn_LASER_Y_Jog_0.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_LASER_Y_Jog_MouseDown);
            this.btn_LASER_Y_Jog_0.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_LASER_Y_Jog_MouseUp);
            // 
            // btn_LASER_Y_Jog_1
            // 
            this.btn_LASER_Y_Jog_1.BackColor = System.Drawing.Color.White;
            this.btn_LASER_Y_Jog_1.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.btn_LASER_Y_Jog_1.ForeColor = System.Drawing.Color.Black;
            this.btn_LASER_Y_Jog_1.Image = ((System.Drawing.Image)(resources.GetObject("btn_LASER_Y_Jog_1.Image")));
            this.btn_LASER_Y_Jog_1.Location = new System.Drawing.Point(289, 256);
            this.btn_LASER_Y_Jog_1.Name = "btn_LASER_Y_Jog_1";
            this.btn_LASER_Y_Jog_1.Size = new System.Drawing.Size(63, 59);
            this.btn_LASER_Y_Jog_1.TabIndex = 1688;
            this.btn_LASER_Y_Jog_1.Text = "Y+";
            this.btn_LASER_Y_Jog_1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.btn_LASER_Y_Jog_1.UseVisualStyleBackColor = false;
            this.btn_LASER_Y_Jog_1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_LASER_Y_Jog_MouseDown);
            this.btn_LASER_Y_Jog_1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_LASER_Y_Jog_MouseUp);
            // 
            // lbl_APos_2
            // 
            this.lbl_APos_2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_APos_2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lbl_APos_2.Location = new System.Drawing.Point(378, 82);
            this.lbl_APos_2.Name = "lbl_APos_2";
            this.lbl_APos_2.Size = new System.Drawing.Size(61, 19);
            this.lbl_APos_2.TabIndex = 1686;
            this.lbl_APos_2.Text = "0000.00";
            this.lbl_APos_2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_51
            // 
            this.lbl_51.AutoSize = true;
            this.lbl_51.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_51.ForeColor = System.Drawing.Color.White;
            this.lbl_51.Location = new System.Drawing.Point(54, 69);
            this.lbl_51.Name = "lbl_51";
            this.lbl_51.Size = new System.Drawing.Size(45, 17);
            this.lbl_51.TabIndex = 1685;
            this.lbl_51.Text = "로더 Z";
            this.lbl_51.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_CAM_Y_Jog_1
            // 
            this.btn_CAM_Y_Jog_1.BackColor = System.Drawing.Color.White;
            this.btn_CAM_Y_Jog_1.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.btn_CAM_Y_Jog_1.ForeColor = System.Drawing.Color.Black;
            this.btn_CAM_Y_Jog_1.Image = ((System.Drawing.Image)(resources.GetObject("btn_CAM_Y_Jog_1.Image")));
            this.btn_CAM_Y_Jog_1.Location = new System.Drawing.Point(289, 118);
            this.btn_CAM_Y_Jog_1.Name = "btn_CAM_Y_Jog_1";
            this.btn_CAM_Y_Jog_1.Size = new System.Drawing.Size(63, 59);
            this.btn_CAM_Y_Jog_1.TabIndex = 1683;
            this.btn_CAM_Y_Jog_1.Text = "Y+";
            this.btn_CAM_Y_Jog_1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btn_CAM_Y_Jog_1.UseVisualStyleBackColor = false;
            this.btn_CAM_Y_Jog_1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_CAM_Y_Jog_MouseDown);
            this.btn_CAM_Y_Jog_1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_CAM_Y_Jog_MouseUp);
            // 
            // btn_CAM_Y_Jog_0
            // 
            this.btn_CAM_Y_Jog_0.BackColor = System.Drawing.Color.White;
            this.btn_CAM_Y_Jog_0.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.btn_CAM_Y_Jog_0.ForeColor = System.Drawing.Color.Black;
            this.btn_CAM_Y_Jog_0.Image = ((System.Drawing.Image)(resources.GetObject("btn_CAM_Y_Jog_0.Image")));
            this.btn_CAM_Y_Jog_0.Location = new System.Drawing.Point(289, 56);
            this.btn_CAM_Y_Jog_0.Name = "btn_CAM_Y_Jog_0";
            this.btn_CAM_Y_Jog_0.Size = new System.Drawing.Size(63, 59);
            this.btn_CAM_Y_Jog_0.TabIndex = 1684;
            this.btn_CAM_Y_Jog_0.Text = "Y-";
            this.btn_CAM_Y_Jog_0.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.btn_CAM_Y_Jog_0.UseVisualStyleBackColor = false;
            this.btn_CAM_Y_Jog_0.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_CAM_Y_Jog_MouseDown);
            this.btn_CAM_Y_Jog_0.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_CAM_Y_Jog_MouseUp);
            // 
            // btn_SHUTTLE_X_Jog_0
            // 
            this.btn_SHUTTLE_X_Jog_0.BackColor = System.Drawing.Color.White;
            this.btn_SHUTTLE_X_Jog_0.Font = new System.Drawing.Font("맑은 고딕", 7F, System.Drawing.FontStyle.Bold);
            this.btn_SHUTTLE_X_Jog_0.Image = ((System.Drawing.Image)(resources.GetObject("btn_SHUTTLE_X_Jog_0.Image")));
            this.btn_SHUTTLE_X_Jog_0.Location = new System.Drawing.Point(254, 186);
            this.btn_SHUTTLE_X_Jog_0.Name = "btn_SHUTTLE_X_Jog_0";
            this.btn_SHUTTLE_X_Jog_0.Size = new System.Drawing.Size(63, 59);
            this.btn_SHUTTLE_X_Jog_0.TabIndex = 1681;
            this.btn_SHUTTLE_X_Jog_0.Text = "X-";
            this.btn_SHUTTLE_X_Jog_0.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_SHUTTLE_X_Jog_0.UseVisualStyleBackColor = false;
            this.btn_SHUTTLE_X_Jog_0.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_SHUTTLE_X_Jog_MouseDown);
            this.btn_SHUTTLE_X_Jog_0.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_SHUTTLE_X_Jog_MouseUp);
            // 
            // btn_SHUTTLE_X_Jog_1
            // 
            this.btn_SHUTTLE_X_Jog_1.BackColor = System.Drawing.Color.White;
            this.btn_SHUTTLE_X_Jog_1.Font = new System.Drawing.Font("맑은 고딕", 7F, System.Drawing.FontStyle.Bold);
            this.btn_SHUTTLE_X_Jog_1.Image = ((System.Drawing.Image)(resources.GetObject("btn_SHUTTLE_X_Jog_1.Image")));
            this.btn_SHUTTLE_X_Jog_1.Location = new System.Drawing.Point(322, 186);
            this.btn_SHUTTLE_X_Jog_1.Name = "btn_SHUTTLE_X_Jog_1";
            this.btn_SHUTTLE_X_Jog_1.Size = new System.Drawing.Size(63, 59);
            this.btn_SHUTTLE_X_Jog_1.TabIndex = 1682;
            this.btn_SHUTTLE_X_Jog_1.Text = "X+";
            this.btn_SHUTTLE_X_Jog_1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_SHUTTLE_X_Jog_1.UseVisualStyleBackColor = false;
            this.btn_SHUTTLE_X_Jog_1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_SHUTTLE_X_Jog_MouseDown);
            this.btn_SHUTTLE_X_Jog_1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_SHUTTLE_X_Jog_MouseUp);
            // 
            // lbl_APos_3
            // 
            this.lbl_APos_3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_APos_3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lbl_APos_3.Location = new System.Drawing.Point(53, 86);
            this.lbl_APos_3.Name = "lbl_APos_3";
            this.lbl_APos_3.Size = new System.Drawing.Size(61, 19);
            this.lbl_APos_3.TabIndex = 1679;
            this.lbl_APos_3.Text = "0000.00";
            this.lbl_APos_3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_APos_0
            // 
            this.lbl_APos_0.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_APos_0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lbl_APos_0.Location = new System.Drawing.Point(407, 215);
            this.lbl_APos_0.Name = "lbl_APos_0";
            this.lbl_APos_0.Size = new System.Drawing.Size(61, 19);
            this.lbl_APos_0.TabIndex = 1680;
            this.lbl_APos_0.Text = "0000.00";
            this.lbl_APos_0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_LD_TRAY_Z_Jog_0
            // 
            this.btn_LD_TRAY_Z_Jog_0.BackColor = System.Drawing.Color.White;
            this.btn_LD_TRAY_Z_Jog_0.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.btn_LD_TRAY_Z_Jog_0.Image = ((System.Drawing.Image)(resources.GetObject("btn_LD_TRAY_Z_Jog_0.Image")));
            this.btn_LD_TRAY_Z_Jog_0.Location = new System.Drawing.Point(51, 189);
            this.btn_LD_TRAY_Z_Jog_0.Name = "btn_LD_TRAY_Z_Jog_0";
            this.btn_LD_TRAY_Z_Jog_0.Size = new System.Drawing.Size(63, 59);
            this.btn_LD_TRAY_Z_Jog_0.TabIndex = 1677;
            this.btn_LD_TRAY_Z_Jog_0.Text = "Z-";
            this.btn_LD_TRAY_Z_Jog_0.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btn_LD_TRAY_Z_Jog_0.UseVisualStyleBackColor = false;
            this.btn_LD_TRAY_Z_Jog_0.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_LD_TRAY_Z_Jog_MouseDown);
            this.btn_LD_TRAY_Z_Jog_0.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_LD_TRAY_Z_Jog_MouseUp);
            // 
            // btn_LD_TRAY_Z_Jog_1
            // 
            this.btn_LD_TRAY_Z_Jog_1.BackColor = System.Drawing.Color.White;
            this.btn_LD_TRAY_Z_Jog_1.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.btn_LD_TRAY_Z_Jog_1.Image = ((System.Drawing.Image)(resources.GetObject("btn_LD_TRAY_Z_Jog_1.Image")));
            this.btn_LD_TRAY_Z_Jog_1.Location = new System.Drawing.Point(51, 127);
            this.btn_LD_TRAY_Z_Jog_1.Name = "btn_LD_TRAY_Z_Jog_1";
            this.btn_LD_TRAY_Z_Jog_1.Size = new System.Drawing.Size(63, 59);
            this.btn_LD_TRAY_Z_Jog_1.TabIndex = 1678;
            this.btn_LD_TRAY_Z_Jog_1.Text = "Z+";
            this.btn_LD_TRAY_Z_Jog_1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.btn_LD_TRAY_Z_Jog_1.UseVisualStyleBackColor = false;
            this.btn_LD_TRAY_Z_Jog_1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_LD_TRAY_Z_Jog_MouseDown);
            this.btn_LD_TRAY_Z_Jog_1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_LD_TRAY_Z_Jog_MouseUp);
            // 
            // lbl_50
            // 
            this.lbl_50.AutoSize = true;
            this.lbl_50.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_50.ForeColor = System.Drawing.Color.White;
            this.lbl_50.Location = new System.Drawing.Point(365, 65);
            this.lbl_50.Name = "lbl_50";
            this.lbl_50.Size = new System.Drawing.Size(88, 17);
            this.lbl_50.TabIndex = 1676;
            this.lbl_50.Text = "상부 카메라 Y";
            this.lbl_50.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_54
            // 
            this.lbl_54.AutoSize = true;
            this.lbl_54.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_54.ForeColor = System.Drawing.Color.White;
            this.lbl_54.Location = new System.Drawing.Point(407, 196);
            this.lbl_54.Name = "lbl_54";
            this.lbl_54.Size = new System.Drawing.Size(46, 17);
            this.lbl_54.TabIndex = 1675;
            this.lbl_54.Text = "셔틀 X";
            this.lbl_54.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rdo_Jog_5
            // 
            this.rdo_Jog_5.AutoSize = true;
            this.rdo_Jog_5.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rdo_Jog_5.ForeColor = System.Drawing.Color.White;
            this.rdo_Jog_5.Location = new System.Drawing.Point(316, 7);
            this.rdo_Jog_5.Name = "rdo_Jog_5";
            this.rdo_Jog_5.Size = new System.Drawing.Size(57, 24);
            this.rdo_Jog_5.TabIndex = 1211;
            this.rdo_Jog_5.Text = "피치";
            this.rdo_Jog_5.UseVisualStyleBackColor = true;
            // 
            // txt_JogVel
            // 
            this.txt_JogVel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_JogVel.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txt_JogVel.Location = new System.Drawing.Point(588, 6);
            this.txt_JogVel.Name = "txt_JogVel";
            this.txt_JogVel.Size = new System.Drawing.Size(66, 27);
            this.txt_JogVel.TabIndex = 1191;
            this.txt_JogVel.Text = "10";
            this.txt_JogVel.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_JogDistance
            // 
            this.txt_JogDistance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_JogDistance.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txt_JogDistance.Location = new System.Drawing.Point(468, 6);
            this.txt_JogDistance.Name = "txt_JogDistance";
            this.txt_JogDistance.Size = new System.Drawing.Size(66, 27);
            this.txt_JogDistance.TabIndex = 683;
            this.txt_JogDistance.Text = "0.02";
            this.txt_JogDistance.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // rdo_Jog_4
            // 
            this.rdo_Jog_4.AutoSize = true;
            this.rdo_Jog_4.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rdo_Jog_4.ForeColor = System.Drawing.Color.White;
            this.rdo_Jog_4.Location = new System.Drawing.Point(381, 7);
            this.rdo_Jog_4.Name = "rdo_Jog_4";
            this.rdo_Jog_4.Size = new System.Drawing.Size(87, 24);
            this.rdo_Jog_4.TabIndex = 682;
            this.rdo_Jog_4.Text = "거리이동";
            this.rdo_Jog_4.UseVisualStyleBackColor = true;
            // 
            // rdo_Jog_3
            // 
            this.rdo_Jog_3.AutoSize = true;
            this.rdo_Jog_3.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rdo_Jog_3.ForeColor = System.Drawing.Color.White;
            this.rdo_Jog_3.Location = new System.Drawing.Point(249, 7);
            this.rdo_Jog_3.Name = "rdo_Jog_3";
            this.rdo_Jog_3.Size = new System.Drawing.Size(61, 24);
            this.rdo_Jog_3.TabIndex = 680;
            this.rdo_Jog_3.Text = "1mm";
            this.rdo_Jog_3.UseVisualStyleBackColor = true;
            // 
            // rdo_Jog_2
            // 
            this.rdo_Jog_2.AutoSize = true;
            this.rdo_Jog_2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rdo_Jog_2.ForeColor = System.Drawing.Color.White;
            this.rdo_Jog_2.Location = new System.Drawing.Point(175, 7);
            this.rdo_Jog_2.Name = "rdo_Jog_2";
            this.rdo_Jog_2.Size = new System.Drawing.Size(72, 24);
            this.rdo_Jog_2.TabIndex = 679;
            this.rdo_Jog_2.Text = "0.5mm";
            this.rdo_Jog_2.UseVisualStyleBackColor = true;
            // 
            // rdo_Jog_1
            // 
            this.rdo_Jog_1.AutoSize = true;
            this.rdo_Jog_1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rdo_Jog_1.ForeColor = System.Drawing.Color.White;
            this.rdo_Jog_1.Location = new System.Drawing.Point(102, 7);
            this.rdo_Jog_1.Name = "rdo_Jog_1";
            this.rdo_Jog_1.Size = new System.Drawing.Size(72, 24);
            this.rdo_Jog_1.TabIndex = 15;
            this.rdo_Jog_1.Text = "0.1mm";
            this.rdo_Jog_1.UseVisualStyleBackColor = true;
            // 
            // rdo_Jog_0
            // 
            this.rdo_Jog_0.AutoSize = true;
            this.rdo_Jog_0.Checked = true;
            this.rdo_Jog_0.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rdo_Jog_0.ForeColor = System.Drawing.Color.White;
            this.rdo_Jog_0.Location = new System.Drawing.Point(9, 7);
            this.rdo_Jog_0.Name = "rdo_Jog_0";
            this.rdo_Jog_0.Size = new System.Drawing.Size(87, 24);
            this.rdo_Jog_0.TabIndex = 16;
            this.rdo_Jog_0.TabStop = true;
            this.rdo_Jog_0.Text = "JOG 이동";
            this.rdo_Jog_0.UseVisualStyleBackColor = true;
            // 
            // lbl_49
            // 
            this.lbl_49.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lbl_49.ForeColor = System.Drawing.Color.White;
            this.lbl_49.Location = new System.Drawing.Point(513, 9);
            this.lbl_49.Name = "lbl_49";
            this.lbl_49.Size = new System.Drawing.Size(69, 20);
            this.lbl_49.TabIndex = 1192;
            this.lbl_49.Text = "속도";
            this.lbl_49.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_Acl_7
            // 
            this.txt_Acl_7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Acl_7.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Acl_7.Location = new System.Drawing.Point(343, 319);
            this.txt_Acl_7.Name = "txt_Acl_7";
            this.txt_Acl_7.Size = new System.Drawing.Size(66, 25);
            this.txt_Acl_7.TabIndex = 434;
            this.txt_Acl_7.Text = "0";
            this.txt_Acl_7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Pos_2
            // 
            this.txt_Pos_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Pos_2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Pos_2.Location = new System.Drawing.Point(205, 112);
            this.txt_Pos_2.Name = "txt_Pos_2";
            this.txt_Pos_2.Size = new System.Drawing.Size(66, 25);
            this.txt_Pos_2.TabIndex = 547;
            this.txt_Pos_2.Text = "0";
            this.txt_Pos_2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_Set_7
            // 
            this.btn_Set_7.BackColor = System.Drawing.Color.Gray;
            this.btn_Set_7.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Set_7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set_7.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Set_7.ForeColor = System.Drawing.Color.White;
            this.btn_Set_7.Location = new System.Drawing.Point(412, 320);
            this.btn_Set_7.Name = "btn_Set_7";
            this.btn_Set_7.Size = new System.Drawing.Size(59, 24);
            this.btn_Set_7.TabIndex = 435;
            this.btn_Set_7.Text = "설정";
            this.btn_Set_7.UseVisualStyleBackColor = false;
            // 
            // tab_IO
            // 
            this.tab_IO.Controls.Add(this.tabPage46);
            this.tab_IO.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tab_IO.ItemSize = new System.Drawing.Size(230, 22);
            this.tab_IO.Location = new System.Drawing.Point(547, 436);
            this.tab_IO.Margin = new System.Windows.Forms.Padding(1);
            this.tab_IO.Name = "tab_IO";
            this.tab_IO.SelectedIndex = 0;
            this.tab_IO.Size = new System.Drawing.Size(711, 318);
            this.tab_IO.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tab_IO.TabIndex = 1179;
            this.tab_IO.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.TabControl_DrawItem);
            // 
            // tabPage46
            // 
            this.tabPage46.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.tabPage46.Controls.Add(this.lbl_Input_5);
            this.tabPage46.Controls.Add(this.lbl_Input_15);
            this.tabPage46.Controls.Add(this.lbl_Output_12);
            this.tabPage46.Controls.Add(this.lbl_Output_8);
            this.tabPage46.Controls.Add(this.lbl_Input_14);
            this.tabPage46.Controls.Add(this.lbl_Input_2);
            this.tabPage46.Controls.Add(this.lbl_Input_13);
            this.tabPage46.Controls.Add(this.lbl_Input_25);
            this.tabPage46.Controls.Add(this.lbl_Input_12);
            this.tabPage46.Controls.Add(this.lbl_Input_16);
            this.tabPage46.Controls.Add(this.lbl_Input_11);
            this.tabPage46.Controls.Add(this.lbl_Input_24);
            this.tabPage46.Controls.Add(this.lbl_Input_10);
            this.tabPage46.Controls.Add(this.lbl_Input_17);
            this.tabPage46.Controls.Add(this.lbl_Input_9);
            this.tabPage46.Controls.Add(this.lbl_Input_23);
            this.tabPage46.Controls.Add(this.lbl_Input_8);
            this.tabPage46.Controls.Add(this.lbl_Input_18);
            this.tabPage46.Controls.Add(this.lbl_Input_22);
            this.tabPage46.Controls.Add(this.lbl_Input_6);
            this.tabPage46.Controls.Add(this.lbl_Input_19);
            this.tabPage46.Controls.Add(this.lbl_Input_21);
            this.tabPage46.Controls.Add(this.lbl_Input_20);
            this.tabPage46.Controls.Add(this.lbl_Output_13);
            this.tabPage46.Controls.Add(this.lbl_Output_11);
            this.tabPage46.Location = new System.Drawing.Point(4, 26);
            this.tabPage46.Name = "tabPage46";
            this.tabPage46.Size = new System.Drawing.Size(703, 288);
            this.tabPage46.TabIndex = 11;
            this.tabPage46.Text = "I/O";
            // 
            // lbl_Input_5
            // 
            this.lbl_Input_5.AutoSize = true;
            this.lbl_Input_5.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_5.Location = new System.Drawing.Point(246, 227);
            this.lbl_Input_5.Name = "lbl_Input_5";
            this.lbl_Input_5.Size = new System.Drawing.Size(35, 17);
            this.lbl_Input_5.TabIndex = 266;
            this.lbl_Input_5.Text = "I_0_5";
            this.lbl_Input_5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_15
            // 
            this.lbl_Input_15.AutoSize = true;
            this.lbl_Input_15.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_15.Location = new System.Drawing.Point(246, 89);
            this.lbl_Input_15.Name = "lbl_Input_15";
            this.lbl_Input_15.Size = new System.Drawing.Size(42, 17);
            this.lbl_Input_15.TabIndex = 276;
            this.lbl_Input_15.Text = "I_0_15";
            this.lbl_Input_15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Output_12
            // 
            this.lbl_Output_12.AutoSize = true;
            this.lbl_Output_12.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lbl_Output_12.ForeColor = System.Drawing.Color.White;
            this.lbl_Output_12.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Output_12.Location = new System.Drawing.Point(246, 11);
            this.lbl_Output_12.Name = "lbl_Output_12";
            this.lbl_Output_12.Size = new System.Drawing.Size(56, 19);
            this.lbl_Output_12.TabIndex = 16;
            this.lbl_Output_12.Text = "O_0_12";
            this.lbl_Output_12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Output_8
            // 
            this.lbl_Output_8.AutoSize = true;
            this.lbl_Output_8.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lbl_Output_8.ForeColor = System.Drawing.Color.White;
            this.lbl_Output_8.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Output_8.Location = new System.Drawing.Point(11, 173);
            this.lbl_Output_8.Name = "lbl_Output_8";
            this.lbl_Output_8.Size = new System.Drawing.Size(48, 19);
            this.lbl_Output_8.TabIndex = 12;
            this.lbl_Output_8.Text = "O_0_8";
            this.lbl_Output_8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_14
            // 
            this.lbl_Input_14.AutoSize = true;
            this.lbl_Input_14.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_14.Location = new System.Drawing.Point(246, 65);
            this.lbl_Input_14.Name = "lbl_Input_14";
            this.lbl_Input_14.Size = new System.Drawing.Size(42, 17);
            this.lbl_Input_14.TabIndex = 275;
            this.lbl_Input_14.Text = "I_0_14";
            this.lbl_Input_14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_2
            // 
            this.lbl_Input_2.AutoSize = true;
            this.lbl_Input_2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_2.Location = new System.Drawing.Point(246, 203);
            this.lbl_Input_2.Name = "lbl_Input_2";
            this.lbl_Input_2.Size = new System.Drawing.Size(35, 17);
            this.lbl_Input_2.TabIndex = 263;
            this.lbl_Input_2.Text = "I_0_2";
            this.lbl_Input_2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_13
            // 
            this.lbl_Input_13.AutoSize = true;
            this.lbl_Input_13.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_13.Location = new System.Drawing.Point(246, 41);
            this.lbl_Input_13.Name = "lbl_Input_13";
            this.lbl_Input_13.Size = new System.Drawing.Size(42, 17);
            this.lbl_Input_13.TabIndex = 274;
            this.lbl_Input_13.Text = "I_0_13";
            this.lbl_Input_13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_25
            // 
            this.lbl_Input_25.AutoSize = true;
            this.lbl_Input_25.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_25.Location = new System.Drawing.Point(472, 228);
            this.lbl_Input_25.Name = "lbl_Input_25";
            this.lbl_Input_25.Size = new System.Drawing.Size(35, 17);
            this.lbl_Input_25.TabIndex = 286;
            this.lbl_Input_25.Text = "I_1_9";
            this.lbl_Input_25.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_12
            // 
            this.lbl_Input_12.AutoSize = true;
            this.lbl_Input_12.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_12.Location = new System.Drawing.Point(11, 113);
            this.lbl_Input_12.Name = "lbl_Input_12";
            this.lbl_Input_12.Size = new System.Drawing.Size(42, 17);
            this.lbl_Input_12.TabIndex = 273;
            this.lbl_Input_12.Text = "I_0_12";
            this.lbl_Input_12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_16
            // 
            this.lbl_Input_16.AutoSize = true;
            this.lbl_Input_16.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_16.Location = new System.Drawing.Point(472, 12);
            this.lbl_Input_16.Name = "lbl_Input_16";
            this.lbl_Input_16.Size = new System.Drawing.Size(35, 17);
            this.lbl_Input_16.TabIndex = 277;
            this.lbl_Input_16.Text = "I_1_0";
            this.lbl_Input_16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_11
            // 
            this.lbl_Input_11.AutoSize = true;
            this.lbl_Input_11.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_11.Location = new System.Drawing.Point(11, 89);
            this.lbl_Input_11.Name = "lbl_Input_11";
            this.lbl_Input_11.Size = new System.Drawing.Size(42, 17);
            this.lbl_Input_11.TabIndex = 272;
            this.lbl_Input_11.Text = "I_0_11";
            this.lbl_Input_11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_24
            // 
            this.lbl_Input_24.AutoSize = true;
            this.lbl_Input_24.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_24.Location = new System.Drawing.Point(472, 204);
            this.lbl_Input_24.Name = "lbl_Input_24";
            this.lbl_Input_24.Size = new System.Drawing.Size(35, 17);
            this.lbl_Input_24.TabIndex = 285;
            this.lbl_Input_24.Text = "I_1_8";
            this.lbl_Input_24.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_10
            // 
            this.lbl_Input_10.AutoSize = true;
            this.lbl_Input_10.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_10.Location = new System.Drawing.Point(11, 65);
            this.lbl_Input_10.Name = "lbl_Input_10";
            this.lbl_Input_10.Size = new System.Drawing.Size(42, 17);
            this.lbl_Input_10.TabIndex = 271;
            this.lbl_Input_10.Text = "I_0_10";
            this.lbl_Input_10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_17
            // 
            this.lbl_Input_17.AutoSize = true;
            this.lbl_Input_17.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_17.Location = new System.Drawing.Point(472, 36);
            this.lbl_Input_17.Name = "lbl_Input_17";
            this.lbl_Input_17.Size = new System.Drawing.Size(35, 17);
            this.lbl_Input_17.TabIndex = 278;
            this.lbl_Input_17.Text = "I_1_1";
            this.lbl_Input_17.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_9
            // 
            this.lbl_Input_9.AutoSize = true;
            this.lbl_Input_9.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_9.Location = new System.Drawing.Point(11, 41);
            this.lbl_Input_9.Name = "lbl_Input_9";
            this.lbl_Input_9.Size = new System.Drawing.Size(35, 17);
            this.lbl_Input_9.TabIndex = 270;
            this.lbl_Input_9.Text = "I_0_9";
            this.lbl_Input_9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_23
            // 
            this.lbl_Input_23.AutoSize = true;
            this.lbl_Input_23.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_23.Location = new System.Drawing.Point(472, 180);
            this.lbl_Input_23.Name = "lbl_Input_23";
            this.lbl_Input_23.Size = new System.Drawing.Size(35, 17);
            this.lbl_Input_23.TabIndex = 284;
            this.lbl_Input_23.Text = "I_1_7";
            this.lbl_Input_23.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_8
            // 
            this.lbl_Input_8.AutoSize = true;
            this.lbl_Input_8.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_8.Location = new System.Drawing.Point(11, 137);
            this.lbl_Input_8.Name = "lbl_Input_8";
            this.lbl_Input_8.Size = new System.Drawing.Size(35, 17);
            this.lbl_Input_8.TabIndex = 269;
            this.lbl_Input_8.Text = "I_0_8";
            this.lbl_Input_8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_18
            // 
            this.lbl_Input_18.AutoSize = true;
            this.lbl_Input_18.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_18.Location = new System.Drawing.Point(472, 60);
            this.lbl_Input_18.Name = "lbl_Input_18";
            this.lbl_Input_18.Size = new System.Drawing.Size(35, 17);
            this.lbl_Input_18.TabIndex = 279;
            this.lbl_Input_18.Text = "I_1_2";
            this.lbl_Input_18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_22
            // 
            this.lbl_Input_22.AutoSize = true;
            this.lbl_Input_22.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_22.Location = new System.Drawing.Point(472, 156);
            this.lbl_Input_22.Name = "lbl_Input_22";
            this.lbl_Input_22.Size = new System.Drawing.Size(35, 17);
            this.lbl_Input_22.TabIndex = 283;
            this.lbl_Input_22.Text = "I_1_6";
            this.lbl_Input_22.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_6
            // 
            this.lbl_Input_6.AutoSize = true;
            this.lbl_Input_6.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_6.Location = new System.Drawing.Point(11, 203);
            this.lbl_Input_6.Name = "lbl_Input_6";
            this.lbl_Input_6.Size = new System.Drawing.Size(35, 17);
            this.lbl_Input_6.TabIndex = 267;
            this.lbl_Input_6.Text = "I_0_6";
            this.lbl_Input_6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_19
            // 
            this.lbl_Input_19.AutoSize = true;
            this.lbl_Input_19.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_19.Location = new System.Drawing.Point(472, 84);
            this.lbl_Input_19.Name = "lbl_Input_19";
            this.lbl_Input_19.Size = new System.Drawing.Size(35, 17);
            this.lbl_Input_19.TabIndex = 280;
            this.lbl_Input_19.Text = "I_1_3";
            this.lbl_Input_19.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_21
            // 
            this.lbl_Input_21.AutoSize = true;
            this.lbl_Input_21.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_21.Location = new System.Drawing.Point(472, 132);
            this.lbl_Input_21.Name = "lbl_Input_21";
            this.lbl_Input_21.Size = new System.Drawing.Size(35, 17);
            this.lbl_Input_21.TabIndex = 282;
            this.lbl_Input_21.Text = "I_1_5";
            this.lbl_Input_21.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_20
            // 
            this.lbl_Input_20.AutoSize = true;
            this.lbl_Input_20.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_20.Location = new System.Drawing.Point(472, 108);
            this.lbl_Input_20.Name = "lbl_Input_20";
            this.lbl_Input_20.Size = new System.Drawing.Size(35, 17);
            this.lbl_Input_20.TabIndex = 281;
            this.lbl_Input_20.Text = "I_1_4";
            this.lbl_Input_20.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Output_13
            // 
            this.lbl_Output_13.AutoSize = true;
            this.lbl_Output_13.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lbl_Output_13.ForeColor = System.Drawing.Color.White;
            this.lbl_Output_13.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Output_13.Location = new System.Drawing.Point(246, 173);
            this.lbl_Output_13.Name = "lbl_Output_13";
            this.lbl_Output_13.Size = new System.Drawing.Size(56, 19);
            this.lbl_Output_13.TabIndex = 17;
            this.lbl_Output_13.Text = "O_0_13";
            this.lbl_Output_13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Output_11
            // 
            this.lbl_Output_11.AutoSize = true;
            this.lbl_Output_11.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lbl_Output_11.ForeColor = System.Drawing.Color.White;
            this.lbl_Output_11.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Output_11.Location = new System.Drawing.Point(11, 11);
            this.lbl_Output_11.Name = "lbl_Output_11";
            this.lbl_Output_11.Size = new System.Drawing.Size(56, 19);
            this.lbl_Output_11.TabIndex = 15;
            this.lbl_Output_11.Text = "O_0_11";
            this.lbl_Output_11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_Move_6
            // 
            this.btn_Move_6.BackColor = System.Drawing.Color.Gray;
            this.btn_Move_6.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Move_6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move_6.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Move_6.ForeColor = System.Drawing.Color.White;
            this.btn_Move_6.Location = new System.Drawing.Point(474, 264);
            this.btn_Move_6.Name = "btn_Move_6";
            this.btn_Move_6.Size = new System.Drawing.Size(59, 24);
            this.btn_Move_6.TabIndex = 431;
            this.btn_Move_6.Text = "이동";
            this.btn_Move_6.UseVisualStyleBackColor = false;
            // 
            // btn_Move_0
            // 
            this.btn_Move_0.BackColor = System.Drawing.Color.Gray;
            this.btn_Move_0.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Move_0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move_0.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Move_0.ForeColor = System.Drawing.Color.White;
            this.btn_Move_0.Location = new System.Drawing.Point(474, 57);
            this.btn_Move_0.Name = "btn_Move_0";
            this.btn_Move_0.Size = new System.Drawing.Size(59, 24);
            this.btn_Move_0.TabIndex = 526;
            this.btn_Move_0.Text = "이동";
            this.btn_Move_0.UseVisualStyleBackColor = false;
            // 
            // btn_Move_7
            // 
            this.btn_Move_7.BackColor = System.Drawing.Color.Gray;
            this.btn_Move_7.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Move_7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move_7.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Move_7.ForeColor = System.Drawing.Color.White;
            this.btn_Move_7.Location = new System.Drawing.Point(474, 320);
            this.btn_Move_7.Name = "btn_Move_7";
            this.btn_Move_7.Size = new System.Drawing.Size(59, 24);
            this.btn_Move_7.TabIndex = 436;
            this.btn_Move_7.Text = "이동";
            this.btn_Move_7.UseVisualStyleBackColor = false;
            // 
            // txt_Acl_1
            // 
            this.txt_Acl_1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Acl_1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Acl_1.Location = new System.Drawing.Point(343, 84);
            this.txt_Acl_1.Name = "txt_Acl_1";
            this.txt_Acl_1.Size = new System.Drawing.Size(66, 25);
            this.txt_Acl_1.TabIndex = 529;
            this.txt_Acl_1.Text = "0";
            this.txt_Acl_1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_Set_6
            // 
            this.btn_Set_6.BackColor = System.Drawing.Color.Gray;
            this.btn_Set_6.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Set_6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set_6.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Set_6.ForeColor = System.Drawing.Color.White;
            this.btn_Set_6.Location = new System.Drawing.Point(412, 264);
            this.btn_Set_6.Name = "btn_Set_6";
            this.btn_Set_6.Size = new System.Drawing.Size(59, 24);
            this.btn_Set_6.TabIndex = 430;
            this.btn_Set_6.Text = "설정";
            this.btn_Set_6.UseVisualStyleBackColor = false;
            // 
            // txt_Acl_0
            // 
            this.txt_Acl_0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Acl_0.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Acl_0.Location = new System.Drawing.Point(343, 56);
            this.txt_Acl_0.Name = "txt_Acl_0";
            this.txt_Acl_0.Size = new System.Drawing.Size(66, 25);
            this.txt_Acl_0.TabIndex = 524;
            this.txt_Acl_0.Text = "0";
            this.txt_Acl_0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Vel_0
            // 
            this.txt_Vel_0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Vel_0.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Vel_0.Location = new System.Drawing.Point(274, 56);
            this.txt_Vel_0.Name = "txt_Vel_0";
            this.txt_Vel_0.Size = new System.Drawing.Size(66, 25);
            this.txt_Vel_0.TabIndex = 523;
            this.txt_Vel_0.Text = "0";
            this.txt_Vel_0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Vel_1
            // 
            this.txt_Vel_1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Vel_1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Vel_1.Location = new System.Drawing.Point(274, 84);
            this.txt_Vel_1.Name = "txt_Vel_1";
            this.txt_Vel_1.Size = new System.Drawing.Size(66, 25);
            this.txt_Vel_1.TabIndex = 528;
            this.txt_Vel_1.Text = "0";
            this.txt_Vel_1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_Set_3
            // 
            this.btn_Set_3.BackColor = System.Drawing.Color.Gray;
            this.btn_Set_3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Set_3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set_3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Set_3.ForeColor = System.Drawing.Color.White;
            this.btn_Set_3.Location = new System.Drawing.Point(412, 141);
            this.btn_Set_3.Name = "btn_Set_3";
            this.btn_Set_3.Size = new System.Drawing.Size(59, 24);
            this.btn_Set_3.TabIndex = 535;
            this.btn_Set_3.Text = "설정";
            this.btn_Set_3.UseVisualStyleBackColor = false;
            // 
            // btn_Move_1
            // 
            this.btn_Move_1.BackColor = System.Drawing.Color.Gray;
            this.btn_Move_1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Move_1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move_1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Move_1.ForeColor = System.Drawing.Color.White;
            this.btn_Move_1.Location = new System.Drawing.Point(474, 85);
            this.btn_Move_1.Name = "btn_Move_1";
            this.btn_Move_1.Size = new System.Drawing.Size(59, 24);
            this.btn_Move_1.TabIndex = 531;
            this.btn_Move_1.Text = "이동";
            this.btn_Move_1.UseVisualStyleBackColor = false;
            // 
            // btn_Move_2
            // 
            this.btn_Move_2.BackColor = System.Drawing.Color.Gray;
            this.btn_Move_2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Move_2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move_2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Move_2.ForeColor = System.Drawing.Color.White;
            this.btn_Move_2.Location = new System.Drawing.Point(474, 113);
            this.btn_Move_2.Name = "btn_Move_2";
            this.btn_Move_2.Size = new System.Drawing.Size(59, 24);
            this.btn_Move_2.TabIndex = 551;
            this.btn_Move_2.Text = "이동";
            this.btn_Move_2.UseVisualStyleBackColor = false;
            // 
            // btn_Move_5
            // 
            this.btn_Move_5.BackColor = System.Drawing.Color.Gray;
            this.btn_Move_5.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Move_5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move_5.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Move_5.ForeColor = System.Drawing.Color.White;
            this.btn_Move_5.Location = new System.Drawing.Point(474, 236);
            this.btn_Move_5.Name = "btn_Move_5";
            this.btn_Move_5.Size = new System.Drawing.Size(59, 24);
            this.btn_Move_5.TabIndex = 546;
            this.btn_Move_5.Text = "이동";
            this.btn_Move_5.UseVisualStyleBackColor = false;
            // 
            // btn_Move_3
            // 
            this.btn_Move_3.BackColor = System.Drawing.Color.Gray;
            this.btn_Move_3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Move_3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move_3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Move_3.ForeColor = System.Drawing.Color.White;
            this.btn_Move_3.Location = new System.Drawing.Point(474, 141);
            this.btn_Move_3.Name = "btn_Move_3";
            this.btn_Move_3.Size = new System.Drawing.Size(59, 24);
            this.btn_Move_3.TabIndex = 536;
            this.btn_Move_3.Text = "이동";
            this.btn_Move_3.UseVisualStyleBackColor = false;
            // 
            // btn_Set_5
            // 
            this.btn_Set_5.BackColor = System.Drawing.Color.Gray;
            this.btn_Set_5.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Set_5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set_5.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Set_5.ForeColor = System.Drawing.Color.White;
            this.btn_Set_5.Location = new System.Drawing.Point(412, 236);
            this.btn_Set_5.Name = "btn_Set_5";
            this.btn_Set_5.Size = new System.Drawing.Size(59, 24);
            this.btn_Set_5.TabIndex = 545;
            this.btn_Set_5.Text = "설정";
            this.btn_Set_5.UseVisualStyleBackColor = false;
            // 
            // txt_Pos_1
            // 
            this.txt_Pos_1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Pos_1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Pos_1.Location = new System.Drawing.Point(205, 84);
            this.txt_Pos_1.Name = "txt_Pos_1";
            this.txt_Pos_1.Size = new System.Drawing.Size(66, 25);
            this.txt_Pos_1.TabIndex = 527;
            this.txt_Pos_1.Text = "0";
            this.txt_Pos_1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_Set_2
            // 
            this.btn_Set_2.BackColor = System.Drawing.Color.Gray;
            this.btn_Set_2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Set_2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set_2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Set_2.ForeColor = System.Drawing.Color.White;
            this.btn_Set_2.Location = new System.Drawing.Point(412, 113);
            this.btn_Set_2.Name = "btn_Set_2";
            this.btn_Set_2.Size = new System.Drawing.Size(59, 24);
            this.btn_Set_2.TabIndex = 550;
            this.btn_Set_2.Text = "설정";
            this.btn_Set_2.UseVisualStyleBackColor = false;
            // 
            // btn_Set_1
            // 
            this.btn_Set_1.BackColor = System.Drawing.Color.Gray;
            this.btn_Set_1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Set_1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set_1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btn_Set_1.ForeColor = System.Drawing.Color.White;
            this.btn_Set_1.Location = new System.Drawing.Point(412, 85);
            this.btn_Set_1.Name = "btn_Set_1";
            this.btn_Set_1.Size = new System.Drawing.Size(59, 24);
            this.btn_Set_1.TabIndex = 530;
            this.btn_Set_1.Text = "설정";
            this.btn_Set_1.UseVisualStyleBackColor = false;
            // 
            // txt_Pos_3
            // 
            this.txt_Pos_3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Pos_3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Pos_3.Location = new System.Drawing.Point(205, 140);
            this.txt_Pos_3.Name = "txt_Pos_3";
            this.txt_Pos_3.Size = new System.Drawing.Size(66, 25);
            this.txt_Pos_3.TabIndex = 532;
            this.txt_Pos_3.Text = "0";
            this.txt_Pos_3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Acl_3
            // 
            this.txt_Acl_3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Acl_3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Acl_3.Location = new System.Drawing.Point(343, 140);
            this.txt_Acl_3.Name = "txt_Acl_3";
            this.txt_Acl_3.Size = new System.Drawing.Size(66, 25);
            this.txt_Acl_3.TabIndex = 534;
            this.txt_Acl_3.Text = "0";
            this.txt_Acl_3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Vel_3
            // 
            this.txt_Vel_3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Vel_3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_Vel_3.Location = new System.Drawing.Point(274, 140);
            this.txt_Vel_3.Name = "txt_Vel_3";
            this.txt_Vel_3.Size = new System.Drawing.Size(66, 25);
            this.txt_Vel_3.TabIndex = 533;
            this.txt_Vel_3.Text = "0";
            this.txt_Vel_3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Output_10
            // 
            this.lbl_Output_10.AutoSize = true;
            this.lbl_Output_10.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lbl_Output_10.ForeColor = System.Drawing.Color.White;
            this.lbl_Output_10.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Output_10.Location = new System.Drawing.Point(84, 60);
            this.lbl_Output_10.Name = "lbl_Output_10";
            this.lbl_Output_10.Size = new System.Drawing.Size(56, 19);
            this.lbl_Output_10.TabIndex = 14;
            this.lbl_Output_10.Text = "O_0_10";
            this.lbl_Output_10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Output_6
            // 
            this.lbl_Output_6.AutoSize = true;
            this.lbl_Output_6.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lbl_Output_6.ForeColor = System.Drawing.Color.White;
            this.lbl_Output_6.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Output_6.Location = new System.Drawing.Point(342, 26);
            this.lbl_Output_6.Name = "lbl_Output_6";
            this.lbl_Output_6.Size = new System.Drawing.Size(48, 19);
            this.lbl_Output_6.TabIndex = 10;
            this.lbl_Output_6.Text = "O_0_6";
            this.lbl_Output_6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Output_14
            // 
            this.lbl_Output_14.AutoSize = true;
            this.lbl_Output_14.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lbl_Output_14.ForeColor = System.Drawing.Color.White;
            this.lbl_Output_14.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Output_14.Location = new System.Drawing.Point(680, 28);
            this.lbl_Output_14.Name = "lbl_Output_14";
            this.lbl_Output_14.Size = new System.Drawing.Size(56, 19);
            this.lbl_Output_14.TabIndex = 18;
            this.lbl_Output_14.Text = "O_0_14";
            this.lbl_Output_14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_26
            // 
            this.lbl_Input_26.AutoSize = true;
            this.lbl_Input_26.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_26.Location = new System.Drawing.Point(11, 51);
            this.lbl_Input_26.Name = "lbl_Input_26";
            this.lbl_Input_26.Size = new System.Drawing.Size(42, 17);
            this.lbl_Input_26.TabIndex = 287;
            this.lbl_Input_26.Text = "I_1_10";
            this.lbl_Input_26.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label23
            // 
            this.label23.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label23.ForeColor = System.Drawing.Color.White;
            this.label23.Location = new System.Drawing.Point(-44, 10);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(188, 20);
            this.label23.TabIndex = 1733;
            this.label23.Text = "대기";
            this.label23.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Output_7
            // 
            this.lbl_Output_7.AutoSize = true;
            this.lbl_Output_7.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lbl_Output_7.ForeColor = System.Drawing.Color.White;
            this.lbl_Output_7.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Output_7.Location = new System.Drawing.Point(398, 26);
            this.lbl_Output_7.Name = "lbl_Output_7";
            this.lbl_Output_7.Size = new System.Drawing.Size(48, 19);
            this.lbl_Output_7.TabIndex = 11;
            this.lbl_Output_7.Text = "O_0_7";
            this.lbl_Output_7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Output_15
            // 
            this.lbl_Output_15.AutoSize = true;
            this.lbl_Output_15.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lbl_Output_15.ForeColor = System.Drawing.Color.White;
            this.lbl_Output_15.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Output_15.Location = new System.Drawing.Point(875, 26);
            this.lbl_Output_15.Name = "lbl_Output_15";
            this.lbl_Output_15.Size = new System.Drawing.Size(56, 19);
            this.lbl_Output_15.TabIndex = 19;
            this.lbl_Output_15.Text = "O_0_15";
            this.lbl_Output_15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Timer_Scan
            // 
            this.Timer_Scan.Interval = 50;
            this.Timer_Scan.Tick += new System.EventHandler(this.Timer_Scan_Tick);
            // 
            // Pan_Bottom
            // 
            this.Pan_Bottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.Pan_Bottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Pan_Bottom.Controls.Add(this.btn_AllStop);
            this.Pan_Bottom.Controls.Add(this.btn_CamView);
            this.Pan_Bottom.Controls.Add(this.btn_OPStop);
            this.Pan_Bottom.Controls.Add(this.btn_Motion);
            this.Pan_Bottom.Controls.Add(this.btn_Return);
            this.Pan_Bottom.Controls.Add(this.GroupBox3);
            this.Pan_Bottom.Controls.Add(this.btn_Save);
            this.Pan_Bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.Pan_Bottom.Location = new System.Drawing.Point(0, 804);
            this.Pan_Bottom.Name = "Pan_Bottom";
            this.Pan_Bottom.Size = new System.Drawing.Size(1434, 72);
            this.Pan_Bottom.TabIndex = 47;
            this.Pan_Bottom.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel_Paint);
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
            this.btn_AllStop.Location = new System.Drawing.Point(143, 5);
            this.btn_AllStop.Name = "btn_AllStop";
            this.btn_AllStop.Size = new System.Drawing.Size(127, 60);
            this.btn_AllStop.TabIndex = 28;
            this.btn_AllStop.TabStop = false;
            this.btn_AllStop.Text = "전체 축 정지";
            this.btn_AllStop.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_AllStop.UseVisualStyleBackColor = false;
            this.btn_AllStop.Click += new System.EventHandler(this.btn_AllStop_Click);
            // 
            // btn_CamView
            // 
            this.btn_CamView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_CamView.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btn_CamView.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_CamView.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_CamView.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btn_CamView.ForeColor = System.Drawing.Color.White;
            this.btn_CamView.Image = ((System.Drawing.Image)(resources.GetObject("btn_CamView.Image")));
            this.btn_CamView.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_CamView.Location = new System.Drawing.Point(710, 5);
            this.btn_CamView.Name = "btn_CamView";
            this.btn_CamView.Size = new System.Drawing.Size(127, 60);
            this.btn_CamView.TabIndex = 27;
            this.btn_CamView.TabStop = false;
            this.btn_CamView.Text = "카메라";
            this.btn_CamView.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_CamView.UseVisualStyleBackColor = false;
            this.btn_CamView.Click += new System.EventHandler(this.btn_CamView_Click);
            // 
            // btn_OPStop
            // 
            this.btn_OPStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_OPStop.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btn_OPStop.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_OPStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_OPStop.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btn_OPStop.ForeColor = System.Drawing.Color.White;
            this.btn_OPStop.Image = ((System.Drawing.Image)(resources.GetObject("btn_OPStop.Image")));
            this.btn_OPStop.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_OPStop.Location = new System.Drawing.Point(848, 5);
            this.btn_OPStop.Name = "btn_OPStop";
            this.btn_OPStop.Size = new System.Drawing.Size(127, 60);
            this.btn_OPStop.TabIndex = 25;
            this.btn_OPStop.TabStop = false;
            this.btn_OPStop.Text = "정지";
            this.btn_OPStop.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_OPStop.UseVisualStyleBackColor = false;
            this.btn_OPStop.Click += new System.EventHandler(this.btn_OPStop_Click);
            // 
            // btn_Motion
            // 
            this.btn_Motion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btn_Motion.FlatAppearance.BorderColor = System.Drawing.Color.DodgerBlue;
            this.btn_Motion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Motion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Motion.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btn_Motion.ForeColor = System.Drawing.Color.White;
            this.btn_Motion.Image = ((System.Drawing.Image)(resources.GetObject("btn_Motion.Image")));
            this.btn_Motion.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Motion.Location = new System.Drawing.Point(5, 5);
            this.btn_Motion.Name = "btn_Motion";
            this.btn_Motion.Size = new System.Drawing.Size(127, 60);
            this.btn_Motion.TabIndex = 22;
            this.btn_Motion.TabStop = false;
            this.btn_Motion.Tag = "2";
            this.btn_Motion.Text = "AXIS TEST";
            this.btn_Motion.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Motion.UseVisualStyleBackColor = false;
            this.btn_Motion.Click += new System.EventHandler(this.btn_Motion_Click);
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
            this.btn_Return.Location = new System.Drawing.Point(1122, 5);
            this.btn_Return.Name = "btn_Return";
            this.btn_Return.Size = new System.Drawing.Size(127, 60);
            this.btn_Return.TabIndex = 21;
            this.btn_Return.TabStop = false;
            this.btn_Return.Tag = "1";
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
            this.btn_Save.Location = new System.Drawing.Point(986, 5);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(127, 60);
            this.btn_Save.TabIndex = 20;
            this.btn_Save.TabStop = false;
            this.btn_Save.Tag = "0";
            this.btn_Save.Text = "저장";
            this.btn_Save.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // ContextMenuUnit
            // 
            this.ContextMenuUnit.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Menu_SelectAll,
            this.ToolStripSeparator1,
            this.Menu_SelectRow,
            this.Menu_SelectColumn,
            this.toolStripSeparator2});
            this.ContextMenuUnit.Name = "ContextMenuUnit";
            this.ContextMenuUnit.Size = new System.Drawing.Size(165, 136);
            // 
            // Menu_SelectAll
            // 
            this.Menu_SelectAll.AutoSize = false;
            this.Menu_SelectAll.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.Menu_SelectAll.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.Menu_SelectAll.Name = "Menu_SelectAll";
            this.Menu_SelectAll.Size = new System.Drawing.Size(178, 40);
            this.Menu_SelectAll.Text = "전체 선택/해제";
            this.Menu_SelectAll.Click += new System.EventHandler(this.Menu_SelectAll_Click);
            // 
            // ToolStripSeparator1
            // 
            this.ToolStripSeparator1.Name = "ToolStripSeparator1";
            this.ToolStripSeparator1.Size = new System.Drawing.Size(161, 6);
            // 
            // Menu_SelectRow
            // 
            this.Menu_SelectRow.AutoSize = false;
            this.Menu_SelectRow.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.Menu_SelectRow.Image = ((System.Drawing.Image)(resources.GetObject("Menu_SelectRow.Image")));
            this.Menu_SelectRow.Name = "Menu_SelectRow";
            this.Menu_SelectRow.Size = new System.Drawing.Size(178, 40);
            this.Menu_SelectRow.Text = "행 선택/해제";
            this.Menu_SelectRow.Click += new System.EventHandler(this.Menu_SelectRow_Click);
            // 
            // Menu_SelectColumn
            // 
            this.Menu_SelectColumn.AutoSize = false;
            this.Menu_SelectColumn.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold);
            this.Menu_SelectColumn.Image = ((System.Drawing.Image)(resources.GetObject("Menu_SelectColumn.Image")));
            this.Menu_SelectColumn.Name = "Menu_SelectColumn";
            this.Menu_SelectColumn.Size = new System.Drawing.Size(182, 40);
            this.Menu_SelectColumn.Text = "열 선택/해제";
            this.Menu_SelectColumn.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            this.Menu_SelectColumn.Click += new System.EventHandler(this.Menu_SelectColumn_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(161, 6);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lbl_Output_6);
            this.panel2.Controls.Add(this.lbl_Output_14);
            this.panel2.Controls.Add(this.lbl_Output_7);
            this.panel2.Controls.Add(this.lbl_Output_15);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.lbl_Output_9);
            this.panel2.Controls.Add(this.lbl_Output_5);
            this.panel2.Controls.Add(this.lbl_Output_4);
            this.panel2.Controls.Add(this.lbl_Output_3);
            this.panel2.Controls.Add(this.lbl_Output_2);
            this.panel2.Controls.Add(this.lbl_Output_1);
            this.panel2.Controls.Add(this.lbl_Output_0);
            this.panel2.Controls.Add(this.lbl_Output_10);
            this.panel2.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.panel2.ForeColor = System.Drawing.Color.Black;
            this.panel2.Location = new System.Drawing.Point(1275, 295);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(186, 92);
            this.panel2.TabIndex = 1187;
            this.panel2.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(10, 7);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(54, 19);
            this.label8.TabIndex = 260;
            this.label8.Text = "Output";
            // 
            // lbl_Output_9
            // 
            this.lbl_Output_9.AutoSize = true;
            this.lbl_Output_9.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lbl_Output_9.ForeColor = System.Drawing.Color.White;
            this.lbl_Output_9.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Output_9.Location = new System.Drawing.Point(507, 27);
            this.lbl_Output_9.Name = "lbl_Output_9";
            this.lbl_Output_9.Size = new System.Drawing.Size(48, 19);
            this.lbl_Output_9.TabIndex = 13;
            this.lbl_Output_9.Text = "O_0_9";
            this.lbl_Output_9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Output_5
            // 
            this.lbl_Output_5.AutoSize = true;
            this.lbl_Output_5.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lbl_Output_5.ForeColor = System.Drawing.Color.White;
            this.lbl_Output_5.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Output_5.Location = new System.Drawing.Point(285, 27);
            this.lbl_Output_5.Name = "lbl_Output_5";
            this.lbl_Output_5.Size = new System.Drawing.Size(48, 19);
            this.lbl_Output_5.TabIndex = 9;
            this.lbl_Output_5.Text = "O_0_5";
            this.lbl_Output_5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Output_4
            // 
            this.lbl_Output_4.AutoSize = true;
            this.lbl_Output_4.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lbl_Output_4.ForeColor = System.Drawing.Color.White;
            this.lbl_Output_4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Output_4.Location = new System.Drawing.Point(230, 27);
            this.lbl_Output_4.Name = "lbl_Output_4";
            this.lbl_Output_4.Size = new System.Drawing.Size(48, 19);
            this.lbl_Output_4.TabIndex = 8;
            this.lbl_Output_4.Text = "O_0_4";
            this.lbl_Output_4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Output_3
            // 
            this.lbl_Output_3.AutoSize = true;
            this.lbl_Output_3.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lbl_Output_3.ForeColor = System.Drawing.Color.White;
            this.lbl_Output_3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Output_3.Location = new System.Drawing.Point(175, 27);
            this.lbl_Output_3.Name = "lbl_Output_3";
            this.lbl_Output_3.Size = new System.Drawing.Size(48, 19);
            this.lbl_Output_3.TabIndex = 7;
            this.lbl_Output_3.Text = "O_0_3";
            this.lbl_Output_3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Output_2
            // 
            this.lbl_Output_2.AutoSize = true;
            this.lbl_Output_2.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lbl_Output_2.ForeColor = System.Drawing.Color.White;
            this.lbl_Output_2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Output_2.Location = new System.Drawing.Point(120, 27);
            this.lbl_Output_2.Name = "lbl_Output_2";
            this.lbl_Output_2.Size = new System.Drawing.Size(48, 19);
            this.lbl_Output_2.TabIndex = 6;
            this.lbl_Output_2.Text = "O_0_2";
            this.lbl_Output_2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Output_1
            // 
            this.lbl_Output_1.AutoSize = true;
            this.lbl_Output_1.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lbl_Output_1.ForeColor = System.Drawing.Color.White;
            this.lbl_Output_1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Output_1.Location = new System.Drawing.Point(65, 27);
            this.lbl_Output_1.Name = "lbl_Output_1";
            this.lbl_Output_1.Size = new System.Drawing.Size(48, 19);
            this.lbl_Output_1.TabIndex = 5;
            this.lbl_Output_1.Text = "O_0_1";
            this.lbl_Output_1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Output_0
            // 
            this.lbl_Output_0.AutoSize = true;
            this.lbl_Output_0.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.lbl_Output_0.ForeColor = System.Drawing.Color.White;
            this.lbl_Output_0.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_Output_0.Location = new System.Drawing.Point(10, 27);
            this.lbl_Output_0.Name = "lbl_Output_0";
            this.lbl_Output_0.Size = new System.Drawing.Size(48, 19);
            this.lbl_Output_0.TabIndex = 4;
            this.lbl_Output_0.Text = "O_0_0";
            this.lbl_Output_0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pan_Input
            // 
            this.pan_Input.Controls.Add(this.lbl_Input_31);
            this.pan_Input.Controls.Add(this.lbl_Input_30);
            this.pan_Input.Controls.Add(this.lbl_Input_29);
            this.pan_Input.Controls.Add(this.lbl_Input_28);
            this.pan_Input.Controls.Add(this.lbl_Input_27);
            this.pan_Input.Controls.Add(this.lbl_Input_7);
            this.pan_Input.Controls.Add(this.lbl_Input_26);
            this.pan_Input.Controls.Add(this.lbl_Input_4);
            this.pan_Input.Controls.Add(this.lbl_Input_3);
            this.pan_Input.Controls.Add(this.lbl_Input_1);
            this.pan_Input.Controls.Add(this.lbl_Input_0);
            this.pan_Input.Controls.Add(this.label427);
            this.pan_Input.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.pan_Input.ForeColor = System.Drawing.Color.White;
            this.pan_Input.Location = new System.Drawing.Point(1297, 185);
            this.pan_Input.Name = "pan_Input";
            this.pan_Input.Size = new System.Drawing.Size(118, 93);
            this.pan_Input.TabIndex = 1185;
            this.pan_Input.Visible = false;
            // 
            // lbl_Input_31
            // 
            this.lbl_Input_31.AutoSize = true;
            this.lbl_Input_31.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_31.Location = new System.Drawing.Point(651, 46);
            this.lbl_Input_31.Name = "lbl_Input_31";
            this.lbl_Input_31.Size = new System.Drawing.Size(42, 17);
            this.lbl_Input_31.TabIndex = 292;
            this.lbl_Input_31.Text = "I_1_15";
            this.lbl_Input_31.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_30
            // 
            this.lbl_Input_30.AutoSize = true;
            this.lbl_Input_30.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_30.Location = new System.Drawing.Point(604, 46);
            this.lbl_Input_30.Name = "lbl_Input_30";
            this.lbl_Input_30.Size = new System.Drawing.Size(42, 17);
            this.lbl_Input_30.TabIndex = 291;
            this.lbl_Input_30.Text = "I_1_14";
            this.lbl_Input_30.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_29
            // 
            this.lbl_Input_29.AutoSize = true;
            this.lbl_Input_29.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_29.Location = new System.Drawing.Point(557, 46);
            this.lbl_Input_29.Name = "lbl_Input_29";
            this.lbl_Input_29.Size = new System.Drawing.Size(42, 17);
            this.lbl_Input_29.TabIndex = 290;
            this.lbl_Input_29.Text = "I_1_13";
            this.lbl_Input_29.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_28
            // 
            this.lbl_Input_28.AutoSize = true;
            this.lbl_Input_28.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_28.Location = new System.Drawing.Point(510, 46);
            this.lbl_Input_28.Name = "lbl_Input_28";
            this.lbl_Input_28.Size = new System.Drawing.Size(42, 17);
            this.lbl_Input_28.TabIndex = 289;
            this.lbl_Input_28.Text = "I_1_12";
            this.lbl_Input_28.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_27
            // 
            this.lbl_Input_27.AutoSize = true;
            this.lbl_Input_27.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_27.Location = new System.Drawing.Point(463, 46);
            this.lbl_Input_27.Name = "lbl_Input_27";
            this.lbl_Input_27.Size = new System.Drawing.Size(42, 17);
            this.lbl_Input_27.TabIndex = 288;
            this.lbl_Input_27.Text = "I_1_11";
            this.lbl_Input_27.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_7
            // 
            this.lbl_Input_7.AutoSize = true;
            this.lbl_Input_7.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_7.Location = new System.Drawing.Point(297, 28);
            this.lbl_Input_7.Name = "lbl_Input_7";
            this.lbl_Input_7.Size = new System.Drawing.Size(35, 17);
            this.lbl_Input_7.TabIndex = 268;
            this.lbl_Input_7.Text = "I_0_7";
            this.lbl_Input_7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_4
            // 
            this.lbl_Input_4.AutoSize = true;
            this.lbl_Input_4.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_4.Location = new System.Drawing.Point(177, 28);
            this.lbl_Input_4.Name = "lbl_Input_4";
            this.lbl_Input_4.Size = new System.Drawing.Size(35, 17);
            this.lbl_Input_4.TabIndex = 265;
            this.lbl_Input_4.Text = "I_0_4";
            this.lbl_Input_4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_3
            // 
            this.lbl_Input_3.AutoSize = true;
            this.lbl_Input_3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_3.Location = new System.Drawing.Point(137, 28);
            this.lbl_Input_3.Name = "lbl_Input_3";
            this.lbl_Input_3.Size = new System.Drawing.Size(35, 17);
            this.lbl_Input_3.TabIndex = 264;
            this.lbl_Input_3.Text = "I_0_3";
            this.lbl_Input_3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_1
            // 
            this.lbl_Input_1.AutoSize = true;
            this.lbl_Input_1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_1.Location = new System.Drawing.Point(54, 28);
            this.lbl_Input_1.Name = "lbl_Input_1";
            this.lbl_Input_1.Size = new System.Drawing.Size(35, 17);
            this.lbl_Input_1.TabIndex = 262;
            this.lbl_Input_1.Text = "I_0_1";
            this.lbl_Input_1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Input_0
            // 
            this.lbl_Input_0.AutoSize = true;
            this.lbl_Input_0.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lbl_Input_0.Location = new System.Drawing.Point(10, 28);
            this.lbl_Input_0.Name = "lbl_Input_0";
            this.lbl_Input_0.Size = new System.Drawing.Size(35, 17);
            this.lbl_Input_0.TabIndex = 261;
            this.lbl_Input_0.Text = "I_0_0";
            this.lbl_Input_0.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label427
            // 
            this.label427.AutoSize = true;
            this.label427.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label427.ForeColor = System.Drawing.Color.White;
            this.label427.Location = new System.Drawing.Point(10, 7);
            this.label427.Name = "label427";
            this.label427.Size = new System.Drawing.Size(37, 17);
            this.label427.TabIndex = 260;
            this.label427.Text = "Input";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tabControl2);
            this.panel1.Location = new System.Drawing.Point(1286, 413);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(516, 364);
            this.panel1.TabIndex = 1186;
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tabPage31);
            this.tabControl2.Controls.Add(this.tabPage32);
            this.tabControl2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tabControl2.ItemSize = new System.Drawing.Size(80, 20);
            this.tabControl2.Location = new System.Drawing.Point(11, 4);
            this.tabControl2.Margin = new System.Windows.Forms.Padding(1);
            this.tabControl2.Multiline = true;
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(490, 351);
            this.tabControl2.TabIndex = 1175;
            // 
            // tabPage31
            // 
            this.tabPage31.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage31.Controls.Add(this.lbl_Pos_9);
            this.tabPage31.Controls.Add(this.lbl_Pos_8);
            this.tabPage31.Controls.Add(this.lbl_Pos_3);
            this.tabPage31.Controls.Add(this.lbl_Pos_7);
            this.tabPage31.Controls.Add(this.lbl_Pos_2);
            this.tabPage31.Controls.Add(this.lbl_Pos_6);
            this.tabPage31.Controls.Add(this.lbl_Pos_1);
            this.tabPage31.Controls.Add(this.lbl_Pos_0);
            this.tabPage31.Controls.Add(this.lbl_Pos_4);
            this.tabPage31.Controls.Add(this.lbl_Pos_5);
            this.tabPage31.Controls.Add(this.txt_Pos_9);
            this.tabPage31.Controls.Add(this.txt_Vel_9);
            this.tabPage31.Controls.Add(this.txt_Acl_9);
            this.tabPage31.Controls.Add(this.btn_Set_9);
            this.tabPage31.Controls.Add(this.btn_Move_9);
            this.tabPage31.Controls.Add(this.label23);
            this.tabPage31.ForeColor = System.Drawing.Color.Black;
            this.tabPage31.Location = new System.Drawing.Point(4, 24);
            this.tabPage31.Name = "tabPage31";
            this.tabPage31.Size = new System.Drawing.Size(482, 323);
            this.tabPage31.TabIndex = 5;
            this.tabPage31.Text = "0";
            // 
            // lbl_Pos_9
            // 
            this.lbl_Pos_9.AutoSize = true;
            this.lbl_Pos_9.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Pos_9.Location = new System.Drawing.Point(6, 247);
            this.lbl_Pos_9.Name = "lbl_Pos_9";
            this.lbl_Pos_9.Size = new System.Drawing.Size(31, 15);
            this.lbl_Pos_9.TabIndex = 1186;
            this.lbl_Pos_9.Text = "위치";
            this.lbl_Pos_9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Pos_8
            // 
            this.lbl_Pos_8.AutoSize = true;
            this.lbl_Pos_8.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Pos_8.Location = new System.Drawing.Point(6, 220);
            this.lbl_Pos_8.Name = "lbl_Pos_8";
            this.lbl_Pos_8.Size = new System.Drawing.Size(31, 15);
            this.lbl_Pos_8.TabIndex = 1185;
            this.lbl_Pos_8.Text = "위치";
            this.lbl_Pos_8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Pos_3
            // 
            this.lbl_Pos_3.AutoSize = true;
            this.lbl_Pos_3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Pos_3.Location = new System.Drawing.Point(6, 85);
            this.lbl_Pos_3.Name = "lbl_Pos_3";
            this.lbl_Pos_3.Size = new System.Drawing.Size(31, 15);
            this.lbl_Pos_3.TabIndex = 1184;
            this.lbl_Pos_3.Text = "위치";
            this.lbl_Pos_3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Pos_7
            // 
            this.lbl_Pos_7.AutoSize = true;
            this.lbl_Pos_7.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Pos_7.Location = new System.Drawing.Point(6, 193);
            this.lbl_Pos_7.Name = "lbl_Pos_7";
            this.lbl_Pos_7.Size = new System.Drawing.Size(31, 15);
            this.lbl_Pos_7.TabIndex = 1183;
            this.lbl_Pos_7.Text = "위치";
            this.lbl_Pos_7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Pos_2
            // 
            this.lbl_Pos_2.AutoSize = true;
            this.lbl_Pos_2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Pos_2.Location = new System.Drawing.Point(6, 58);
            this.lbl_Pos_2.Name = "lbl_Pos_2";
            this.lbl_Pos_2.Size = new System.Drawing.Size(31, 15);
            this.lbl_Pos_2.TabIndex = 1178;
            this.lbl_Pos_2.Text = "위치";
            this.lbl_Pos_2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Pos_6
            // 
            this.lbl_Pos_6.AutoSize = true;
            this.lbl_Pos_6.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Pos_6.Location = new System.Drawing.Point(6, 166);
            this.lbl_Pos_6.Name = "lbl_Pos_6";
            this.lbl_Pos_6.Size = new System.Drawing.Size(31, 15);
            this.lbl_Pos_6.TabIndex = 1182;
            this.lbl_Pos_6.Text = "위치";
            this.lbl_Pos_6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Pos_1
            // 
            this.lbl_Pos_1.AutoSize = true;
            this.lbl_Pos_1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Pos_1.ForeColor = System.Drawing.Color.Black;
            this.lbl_Pos_1.Location = new System.Drawing.Point(6, 31);
            this.lbl_Pos_1.Name = "lbl_Pos_1";
            this.lbl_Pos_1.Size = new System.Drawing.Size(31, 15);
            this.lbl_Pos_1.TabIndex = 1177;
            this.lbl_Pos_1.Text = "위치";
            this.lbl_Pos_1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Pos_0
            // 
            this.lbl_Pos_0.AutoSize = true;
            this.lbl_Pos_0.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Pos_0.ForeColor = System.Drawing.Color.Black;
            this.lbl_Pos_0.Location = new System.Drawing.Point(6, 4);
            this.lbl_Pos_0.Name = "lbl_Pos_0";
            this.lbl_Pos_0.Size = new System.Drawing.Size(31, 15);
            this.lbl_Pos_0.TabIndex = 1179;
            this.lbl_Pos_0.Text = "위치";
            this.lbl_Pos_0.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Pos_4
            // 
            this.lbl_Pos_4.AutoSize = true;
            this.lbl_Pos_4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Pos_4.ForeColor = System.Drawing.Color.Black;
            this.lbl_Pos_4.Location = new System.Drawing.Point(6, 112);
            this.lbl_Pos_4.Name = "lbl_Pos_4";
            this.lbl_Pos_4.Size = new System.Drawing.Size(31, 15);
            this.lbl_Pos_4.TabIndex = 1181;
            this.lbl_Pos_4.Text = "위치";
            this.lbl_Pos_4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Pos_5
            // 
            this.lbl_Pos_5.AutoSize = true;
            this.lbl_Pos_5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Pos_5.Location = new System.Drawing.Point(6, 139);
            this.lbl_Pos_5.Name = "lbl_Pos_5";
            this.lbl_Pos_5.Size = new System.Drawing.Size(31, 15);
            this.lbl_Pos_5.TabIndex = 1180;
            this.lbl_Pos_5.Text = "위치";
            this.lbl_Pos_5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_Pos_9
            // 
            this.txt_Pos_9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Pos_9.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Pos_9.Location = new System.Drawing.Point(43, 242);
            this.txt_Pos_9.Name = "txt_Pos_9";
            this.txt_Pos_9.Size = new System.Drawing.Size(66, 23);
            this.txt_Pos_9.TabIndex = 469;
            this.txt_Pos_9.Text = "0";
            this.txt_Pos_9.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Vel_9
            // 
            this.txt_Vel_9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Vel_9.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Vel_9.Location = new System.Drawing.Point(112, 242);
            this.txt_Vel_9.Name = "txt_Vel_9";
            this.txt_Vel_9.Size = new System.Drawing.Size(66, 23);
            this.txt_Vel_9.TabIndex = 470;
            this.txt_Vel_9.Text = "0";
            this.txt_Vel_9.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Acl_9
            // 
            this.txt_Acl_9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Acl_9.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Acl_9.Location = new System.Drawing.Point(181, 242);
            this.txt_Acl_9.Name = "txt_Acl_9";
            this.txt_Acl_9.Size = new System.Drawing.Size(66, 23);
            this.txt_Acl_9.TabIndex = 471;
            this.txt_Acl_9.Text = "0";
            this.txt_Acl_9.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_Set_9
            // 
            this.btn_Set_9.BackColor = System.Drawing.Color.Gray;
            this.btn_Set_9.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Set_9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set_9.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Set_9.ForeColor = System.Drawing.Color.White;
            this.btn_Set_9.Location = new System.Drawing.Point(250, 242);
            this.btn_Set_9.Name = "btn_Set_9";
            this.btn_Set_9.Size = new System.Drawing.Size(59, 24);
            this.btn_Set_9.TabIndex = 472;
            this.btn_Set_9.Text = "설정";
            this.btn_Set_9.UseVisualStyleBackColor = false;
            // 
            // btn_Move_9
            // 
            this.btn_Move_9.BackColor = System.Drawing.Color.Gray;
            this.btn_Move_9.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Move_9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move_9.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Move_9.ForeColor = System.Drawing.Color.White;
            this.btn_Move_9.Location = new System.Drawing.Point(312, 242);
            this.btn_Move_9.Name = "btn_Move_9";
            this.btn_Move_9.Size = new System.Drawing.Size(59, 24);
            this.btn_Move_9.TabIndex = 473;
            this.btn_Move_9.Text = "이동";
            this.btn_Move_9.UseVisualStyleBackColor = false;
            // 
            // tabPage32
            // 
            this.tabPage32.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.tabPage32.Controls.Add(this.lbl_Pos_19);
            this.tabPage32.Controls.Add(this.lbl_Pos_18);
            this.tabPage32.Controls.Add(this.lbl_Pos_13);
            this.tabPage32.Controls.Add(this.lbl_Pos_17);
            this.tabPage32.Controls.Add(this.lbl_Pos_12);
            this.tabPage32.Controls.Add(this.lbl_Pos_16);
            this.tabPage32.Controls.Add(this.lbl_Pos_11);
            this.tabPage32.Controls.Add(this.lbl_Pos_10);
            this.tabPage32.Controls.Add(this.lbl_Pos_14);
            this.tabPage32.Controls.Add(this.lbl_Pos_15);
            this.tabPage32.Controls.Add(this.txt_Acl_11);
            this.tabPage32.Controls.Add(this.btn_Move_14);
            this.tabPage32.Controls.Add(this.btn_Set_14);
            this.tabPage32.Controls.Add(this.txt_Pos_11);
            this.tabPage32.Controls.Add(this.txt_Pos_14);
            this.tabPage32.Controls.Add(this.txt_Vel_14);
            this.tabPage32.Controls.Add(this.txt_Vel_11);
            this.tabPage32.Controls.Add(this.txt_Acl_14);
            this.tabPage32.Controls.Add(this.btn_Set_18);
            this.tabPage32.Controls.Add(this.btn_Set_11);
            this.tabPage32.Controls.Add(this.btn_Move_18);
            this.tabPage32.Controls.Add(this.btn_Move_11);
            this.tabPage32.Controls.Add(this.txt_Acl_18);
            this.tabPage32.Controls.Add(this.btn_Move_15);
            this.tabPage32.Controls.Add(this.btn_Set_15);
            this.tabPage32.Controls.Add(this.txt_Vel_18);
            this.tabPage32.Controls.Add(this.txt_Acl_15);
            this.tabPage32.Controls.Add(this.txt_Vel_15);
            this.tabPage32.Controls.Add(this.txt_Pos_15);
            this.tabPage32.Controls.Add(this.btn_Set_19);
            this.tabPage32.Controls.Add(this.txt_Pos_18);
            this.tabPage32.Controls.Add(this.btn_Move_19);
            this.tabPage32.Controls.Add(this.btn_Set_17);
            this.tabPage32.Controls.Add(this.btn_Move_17);
            this.tabPage32.Controls.Add(this.txt_Pos_17);
            this.tabPage32.Controls.Add(this.txt_Vel_17);
            this.tabPage32.Controls.Add(this.txt_Acl_19);
            this.tabPage32.Controls.Add(this.txt_Acl_17);
            this.tabPage32.Controls.Add(this.txt_Pos_19);
            this.tabPage32.Controls.Add(this.txt_Vel_19);
            this.tabPage32.Controls.Add(this.btn_Move_16);
            this.tabPage32.Controls.Add(this.btn_Set_16);
            this.tabPage32.Controls.Add(this.txt_Pos_16);
            this.tabPage32.Controls.Add(this.txt_Acl_16);
            this.tabPage32.Controls.Add(this.txt_Vel_16);
            this.tabPage32.ForeColor = System.Drawing.Color.Black;
            this.tabPage32.Location = new System.Drawing.Point(4, 24);
            this.tabPage32.Name = "tabPage32";
            this.tabPage32.Size = new System.Drawing.Size(482, 323);
            this.tabPage32.TabIndex = 6;
            this.tabPage32.Text = "1";
            // 
            // lbl_Pos_19
            // 
            this.lbl_Pos_19.AutoSize = true;
            this.lbl_Pos_19.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Pos_19.Location = new System.Drawing.Point(7, 248);
            this.lbl_Pos_19.Name = "lbl_Pos_19";
            this.lbl_Pos_19.Size = new System.Drawing.Size(31, 15);
            this.lbl_Pos_19.TabIndex = 1310;
            this.lbl_Pos_19.Text = "위치";
            this.lbl_Pos_19.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Pos_18
            // 
            this.lbl_Pos_18.AutoSize = true;
            this.lbl_Pos_18.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Pos_18.Location = new System.Drawing.Point(7, 221);
            this.lbl_Pos_18.Name = "lbl_Pos_18";
            this.lbl_Pos_18.Size = new System.Drawing.Size(31, 15);
            this.lbl_Pos_18.TabIndex = 1309;
            this.lbl_Pos_18.Text = "위치";
            this.lbl_Pos_18.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Pos_13
            // 
            this.lbl_Pos_13.AutoSize = true;
            this.lbl_Pos_13.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Pos_13.Location = new System.Drawing.Point(7, 86);
            this.lbl_Pos_13.Name = "lbl_Pos_13";
            this.lbl_Pos_13.Size = new System.Drawing.Size(31, 15);
            this.lbl_Pos_13.TabIndex = 1308;
            this.lbl_Pos_13.Text = "위치";
            this.lbl_Pos_13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Pos_17
            // 
            this.lbl_Pos_17.AutoSize = true;
            this.lbl_Pos_17.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Pos_17.Location = new System.Drawing.Point(7, 194);
            this.lbl_Pos_17.Name = "lbl_Pos_17";
            this.lbl_Pos_17.Size = new System.Drawing.Size(31, 15);
            this.lbl_Pos_17.TabIndex = 1307;
            this.lbl_Pos_17.Text = "위치";
            this.lbl_Pos_17.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Pos_12
            // 
            this.lbl_Pos_12.AutoSize = true;
            this.lbl_Pos_12.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Pos_12.Location = new System.Drawing.Point(7, 59);
            this.lbl_Pos_12.Name = "lbl_Pos_12";
            this.lbl_Pos_12.Size = new System.Drawing.Size(31, 15);
            this.lbl_Pos_12.TabIndex = 1302;
            this.lbl_Pos_12.Text = "위치";
            this.lbl_Pos_12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Pos_16
            // 
            this.lbl_Pos_16.AutoSize = true;
            this.lbl_Pos_16.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Pos_16.Location = new System.Drawing.Point(7, 167);
            this.lbl_Pos_16.Name = "lbl_Pos_16";
            this.lbl_Pos_16.Size = new System.Drawing.Size(31, 15);
            this.lbl_Pos_16.TabIndex = 1306;
            this.lbl_Pos_16.Text = "위치";
            this.lbl_Pos_16.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Pos_11
            // 
            this.lbl_Pos_11.AutoSize = true;
            this.lbl_Pos_11.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Pos_11.ForeColor = System.Drawing.Color.Black;
            this.lbl_Pos_11.Location = new System.Drawing.Point(7, 32);
            this.lbl_Pos_11.Name = "lbl_Pos_11";
            this.lbl_Pos_11.Size = new System.Drawing.Size(31, 15);
            this.lbl_Pos_11.TabIndex = 1301;
            this.lbl_Pos_11.Text = "위치";
            this.lbl_Pos_11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Pos_10
            // 
            this.lbl_Pos_10.AutoSize = true;
            this.lbl_Pos_10.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Pos_10.ForeColor = System.Drawing.Color.Black;
            this.lbl_Pos_10.Location = new System.Drawing.Point(7, 5);
            this.lbl_Pos_10.Name = "lbl_Pos_10";
            this.lbl_Pos_10.Size = new System.Drawing.Size(31, 15);
            this.lbl_Pos_10.TabIndex = 1303;
            this.lbl_Pos_10.Text = "위치";
            this.lbl_Pos_10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Pos_14
            // 
            this.lbl_Pos_14.AutoSize = true;
            this.lbl_Pos_14.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Pos_14.ForeColor = System.Drawing.Color.Black;
            this.lbl_Pos_14.Location = new System.Drawing.Point(7, 113);
            this.lbl_Pos_14.Name = "lbl_Pos_14";
            this.lbl_Pos_14.Size = new System.Drawing.Size(31, 15);
            this.lbl_Pos_14.TabIndex = 1305;
            this.lbl_Pos_14.Text = "위치";
            this.lbl_Pos_14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Pos_15
            // 
            this.lbl_Pos_15.AutoSize = true;
            this.lbl_Pos_15.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lbl_Pos_15.Location = new System.Drawing.Point(7, 140);
            this.lbl_Pos_15.Name = "lbl_Pos_15";
            this.lbl_Pos_15.Size = new System.Drawing.Size(31, 15);
            this.lbl_Pos_15.TabIndex = 1304;
            this.lbl_Pos_15.Text = "위치";
            this.lbl_Pos_15.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_Acl_11
            // 
            this.txt_Acl_11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Acl_11.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Acl_11.Location = new System.Drawing.Point(182, 80);
            this.txt_Acl_11.Name = "txt_Acl_11";
            this.txt_Acl_11.Size = new System.Drawing.Size(66, 23);
            this.txt_Acl_11.TabIndex = 351;
            this.txt_Acl_11.Text = "0";
            this.txt_Acl_11.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_Move_14
            // 
            this.btn_Move_14.BackColor = System.Drawing.Color.Gray;
            this.btn_Move_14.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Move_14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move_14.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Move_14.ForeColor = System.Drawing.Color.Transparent;
            this.btn_Move_14.Location = new System.Drawing.Point(313, 108);
            this.btn_Move_14.Name = "btn_Move_14";
            this.btn_Move_14.Size = new System.Drawing.Size(59, 24);
            this.btn_Move_14.TabIndex = 1205;
            this.btn_Move_14.Text = "이동";
            this.btn_Move_14.UseVisualStyleBackColor = false;
            // 
            // btn_Set_14
            // 
            this.btn_Set_14.BackColor = System.Drawing.Color.Gray;
            this.btn_Set_14.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Set_14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set_14.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Set_14.ForeColor = System.Drawing.Color.Transparent;
            this.btn_Set_14.Location = new System.Drawing.Point(251, 108);
            this.btn_Set_14.Name = "btn_Set_14";
            this.btn_Set_14.Size = new System.Drawing.Size(59, 24);
            this.btn_Set_14.TabIndex = 1204;
            this.btn_Set_14.Text = "설정";
            this.btn_Set_14.UseVisualStyleBackColor = false;
            // 
            // txt_Pos_11
            // 
            this.txt_Pos_11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Pos_11.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Pos_11.Location = new System.Drawing.Point(44, 80);
            this.txt_Pos_11.Name = "txt_Pos_11";
            this.txt_Pos_11.Size = new System.Drawing.Size(66, 23);
            this.txt_Pos_11.TabIndex = 349;
            this.txt_Pos_11.Text = "0";
            this.txt_Pos_11.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Pos_14
            // 
            this.txt_Pos_14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Pos_14.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Pos_14.Location = new System.Drawing.Point(44, 108);
            this.txt_Pos_14.Name = "txt_Pos_14";
            this.txt_Pos_14.Size = new System.Drawing.Size(66, 23);
            this.txt_Pos_14.TabIndex = 1201;
            this.txt_Pos_14.Text = "0";
            this.txt_Pos_14.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Vel_14
            // 
            this.txt_Vel_14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Vel_14.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Vel_14.Location = new System.Drawing.Point(113, 108);
            this.txt_Vel_14.Name = "txt_Vel_14";
            this.txt_Vel_14.Size = new System.Drawing.Size(66, 23);
            this.txt_Vel_14.TabIndex = 1202;
            this.txt_Vel_14.Text = "0";
            this.txt_Vel_14.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Vel_11
            // 
            this.txt_Vel_11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Vel_11.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Vel_11.Location = new System.Drawing.Point(113, 80);
            this.txt_Vel_11.Name = "txt_Vel_11";
            this.txt_Vel_11.Size = new System.Drawing.Size(66, 23);
            this.txt_Vel_11.TabIndex = 350;
            this.txt_Vel_11.Text = "0";
            this.txt_Vel_11.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Acl_14
            // 
            this.txt_Acl_14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Acl_14.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Acl_14.Location = new System.Drawing.Point(182, 108);
            this.txt_Acl_14.Name = "txt_Acl_14";
            this.txt_Acl_14.Size = new System.Drawing.Size(66, 23);
            this.txt_Acl_14.TabIndex = 1203;
            this.txt_Acl_14.Text = "0";
            this.txt_Acl_14.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_Set_18
            // 
            this.btn_Set_18.BackColor = System.Drawing.Color.Gray;
            this.btn_Set_18.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Set_18.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set_18.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Set_18.ForeColor = System.Drawing.Color.Transparent;
            this.btn_Set_18.Location = new System.Drawing.Point(251, 216);
            this.btn_Set_18.Name = "btn_Set_18";
            this.btn_Set_18.Size = new System.Drawing.Size(59, 24);
            this.btn_Set_18.TabIndex = 1234;
            this.btn_Set_18.Text = "설정";
            this.btn_Set_18.UseVisualStyleBackColor = false;
            // 
            // btn_Set_11
            // 
            this.btn_Set_11.BackColor = System.Drawing.Color.Gray;
            this.btn_Set_11.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Set_11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set_11.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Set_11.ForeColor = System.Drawing.Color.Transparent;
            this.btn_Set_11.Location = new System.Drawing.Point(251, 80);
            this.btn_Set_11.Name = "btn_Set_11";
            this.btn_Set_11.Size = new System.Drawing.Size(59, 24);
            this.btn_Set_11.TabIndex = 352;
            this.btn_Set_11.Text = "설정";
            this.btn_Set_11.UseVisualStyleBackColor = false;
            // 
            // btn_Move_18
            // 
            this.btn_Move_18.BackColor = System.Drawing.Color.Gray;
            this.btn_Move_18.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Move_18.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move_18.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Move_18.ForeColor = System.Drawing.Color.Transparent;
            this.btn_Move_18.Location = new System.Drawing.Point(313, 216);
            this.btn_Move_18.Name = "btn_Move_18";
            this.btn_Move_18.Size = new System.Drawing.Size(59, 24);
            this.btn_Move_18.TabIndex = 1235;
            this.btn_Move_18.Text = "이동";
            this.btn_Move_18.UseVisualStyleBackColor = false;
            // 
            // btn_Move_11
            // 
            this.btn_Move_11.BackColor = System.Drawing.Color.Gray;
            this.btn_Move_11.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Move_11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move_11.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Move_11.ForeColor = System.Drawing.Color.Transparent;
            this.btn_Move_11.Location = new System.Drawing.Point(313, 80);
            this.btn_Move_11.Name = "btn_Move_11";
            this.btn_Move_11.Size = new System.Drawing.Size(59, 24);
            this.btn_Move_11.TabIndex = 353;
            this.btn_Move_11.Text = "이동";
            this.btn_Move_11.UseVisualStyleBackColor = false;
            // 
            // txt_Acl_18
            // 
            this.txt_Acl_18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Acl_18.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Acl_18.Location = new System.Drawing.Point(182, 216);
            this.txt_Acl_18.Name = "txt_Acl_18";
            this.txt_Acl_18.Size = new System.Drawing.Size(66, 23);
            this.txt_Acl_18.TabIndex = 1233;
            this.txt_Acl_18.Text = "0";
            this.txt_Acl_18.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_Move_15
            // 
            this.btn_Move_15.BackColor = System.Drawing.Color.Gray;
            this.btn_Move_15.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Move_15.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move_15.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Move_15.ForeColor = System.Drawing.Color.Transparent;
            this.btn_Move_15.Location = new System.Drawing.Point(313, 135);
            this.btn_Move_15.Name = "btn_Move_15";
            this.btn_Move_15.Size = new System.Drawing.Size(59, 24);
            this.btn_Move_15.TabIndex = 1215;
            this.btn_Move_15.Text = "이동";
            this.btn_Move_15.UseVisualStyleBackColor = false;
            // 
            // btn_Set_15
            // 
            this.btn_Set_15.BackColor = System.Drawing.Color.Gray;
            this.btn_Set_15.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Set_15.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set_15.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Set_15.ForeColor = System.Drawing.Color.Transparent;
            this.btn_Set_15.Location = new System.Drawing.Point(251, 135);
            this.btn_Set_15.Name = "btn_Set_15";
            this.btn_Set_15.Size = new System.Drawing.Size(59, 24);
            this.btn_Set_15.TabIndex = 1214;
            this.btn_Set_15.Text = "설정";
            this.btn_Set_15.UseVisualStyleBackColor = false;
            // 
            // txt_Vel_18
            // 
            this.txt_Vel_18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Vel_18.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Vel_18.Location = new System.Drawing.Point(113, 216);
            this.txt_Vel_18.Name = "txt_Vel_18";
            this.txt_Vel_18.Size = new System.Drawing.Size(66, 23);
            this.txt_Vel_18.TabIndex = 1232;
            this.txt_Vel_18.Text = "0";
            this.txt_Vel_18.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Acl_15
            // 
            this.txt_Acl_15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Acl_15.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Acl_15.Location = new System.Drawing.Point(182, 135);
            this.txt_Acl_15.Name = "txt_Acl_15";
            this.txt_Acl_15.Size = new System.Drawing.Size(66, 23);
            this.txt_Acl_15.TabIndex = 1213;
            this.txt_Acl_15.Text = "0";
            this.txt_Acl_15.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Vel_15
            // 
            this.txt_Vel_15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Vel_15.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Vel_15.Location = new System.Drawing.Point(113, 135);
            this.txt_Vel_15.Name = "txt_Vel_15";
            this.txt_Vel_15.Size = new System.Drawing.Size(66, 23);
            this.txt_Vel_15.TabIndex = 1212;
            this.txt_Vel_15.Text = "0";
            this.txt_Vel_15.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Pos_15
            // 
            this.txt_Pos_15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Pos_15.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Pos_15.Location = new System.Drawing.Point(44, 135);
            this.txt_Pos_15.Name = "txt_Pos_15";
            this.txt_Pos_15.Size = new System.Drawing.Size(66, 23);
            this.txt_Pos_15.TabIndex = 1211;
            this.txt_Pos_15.Text = "0";
            this.txt_Pos_15.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_Set_19
            // 
            this.btn_Set_19.BackColor = System.Drawing.Color.Gray;
            this.btn_Set_19.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Set_19.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set_19.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Set_19.ForeColor = System.Drawing.Color.Transparent;
            this.btn_Set_19.Location = new System.Drawing.Point(251, 243);
            this.btn_Set_19.Name = "btn_Set_19";
            this.btn_Set_19.Size = new System.Drawing.Size(59, 24);
            this.btn_Set_19.TabIndex = 1224;
            this.btn_Set_19.Text = "설정";
            this.btn_Set_19.UseVisualStyleBackColor = false;
            // 
            // txt_Pos_18
            // 
            this.txt_Pos_18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Pos_18.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Pos_18.Location = new System.Drawing.Point(44, 216);
            this.txt_Pos_18.Name = "txt_Pos_18";
            this.txt_Pos_18.Size = new System.Drawing.Size(66, 23);
            this.txt_Pos_18.TabIndex = 1231;
            this.txt_Pos_18.Text = "0";
            this.txt_Pos_18.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_Move_19
            // 
            this.btn_Move_19.BackColor = System.Drawing.Color.Gray;
            this.btn_Move_19.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Move_19.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move_19.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Move_19.ForeColor = System.Drawing.Color.Transparent;
            this.btn_Move_19.Location = new System.Drawing.Point(313, 243);
            this.btn_Move_19.Name = "btn_Move_19";
            this.btn_Move_19.Size = new System.Drawing.Size(59, 24);
            this.btn_Move_19.TabIndex = 1225;
            this.btn_Move_19.Text = "이동";
            this.btn_Move_19.UseVisualStyleBackColor = false;
            // 
            // btn_Set_17
            // 
            this.btn_Set_17.BackColor = System.Drawing.Color.Gray;
            this.btn_Set_17.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Set_17.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set_17.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Set_17.ForeColor = System.Drawing.Color.Transparent;
            this.btn_Set_17.Location = new System.Drawing.Point(251, 189);
            this.btn_Set_17.Name = "btn_Set_17";
            this.btn_Set_17.Size = new System.Drawing.Size(59, 24);
            this.btn_Set_17.TabIndex = 1209;
            this.btn_Set_17.Text = "설정";
            this.btn_Set_17.UseVisualStyleBackColor = false;
            // 
            // btn_Move_17
            // 
            this.btn_Move_17.BackColor = System.Drawing.Color.Gray;
            this.btn_Move_17.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Move_17.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move_17.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Move_17.ForeColor = System.Drawing.Color.Transparent;
            this.btn_Move_17.Location = new System.Drawing.Point(313, 189);
            this.btn_Move_17.Name = "btn_Move_17";
            this.btn_Move_17.Size = new System.Drawing.Size(59, 24);
            this.btn_Move_17.TabIndex = 1210;
            this.btn_Move_17.Text = "이동";
            this.btn_Move_17.UseVisualStyleBackColor = false;
            // 
            // txt_Pos_17
            // 
            this.txt_Pos_17.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Pos_17.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Pos_17.Location = new System.Drawing.Point(44, 189);
            this.txt_Pos_17.Name = "txt_Pos_17";
            this.txt_Pos_17.Size = new System.Drawing.Size(66, 23);
            this.txt_Pos_17.TabIndex = 1206;
            this.txt_Pos_17.Text = "0";
            this.txt_Pos_17.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Vel_17
            // 
            this.txt_Vel_17.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Vel_17.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Vel_17.Location = new System.Drawing.Point(113, 189);
            this.txt_Vel_17.Name = "txt_Vel_17";
            this.txt_Vel_17.Size = new System.Drawing.Size(66, 23);
            this.txt_Vel_17.TabIndex = 1207;
            this.txt_Vel_17.Text = "0";
            this.txt_Vel_17.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Acl_19
            // 
            this.txt_Acl_19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Acl_19.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Acl_19.Location = new System.Drawing.Point(182, 243);
            this.txt_Acl_19.Name = "txt_Acl_19";
            this.txt_Acl_19.Size = new System.Drawing.Size(66, 23);
            this.txt_Acl_19.TabIndex = 1223;
            this.txt_Acl_19.Text = "0";
            this.txt_Acl_19.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Acl_17
            // 
            this.txt_Acl_17.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Acl_17.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Acl_17.Location = new System.Drawing.Point(182, 189);
            this.txt_Acl_17.Name = "txt_Acl_17";
            this.txt_Acl_17.Size = new System.Drawing.Size(66, 23);
            this.txt_Acl_17.TabIndex = 1208;
            this.txt_Acl_17.Text = "0";
            this.txt_Acl_17.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Pos_19
            // 
            this.txt_Pos_19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Pos_19.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Pos_19.Location = new System.Drawing.Point(44, 243);
            this.txt_Pos_19.Name = "txt_Pos_19";
            this.txt_Pos_19.Size = new System.Drawing.Size(66, 23);
            this.txt_Pos_19.TabIndex = 1221;
            this.txt_Pos_19.Text = "0";
            this.txt_Pos_19.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Vel_19
            // 
            this.txt_Vel_19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Vel_19.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Vel_19.Location = new System.Drawing.Point(113, 243);
            this.txt_Vel_19.Name = "txt_Vel_19";
            this.txt_Vel_19.Size = new System.Drawing.Size(66, 23);
            this.txt_Vel_19.TabIndex = 1222;
            this.txt_Vel_19.Text = "0";
            this.txt_Vel_19.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_Move_16
            // 
            this.btn_Move_16.BackColor = System.Drawing.Color.Gray;
            this.btn_Move_16.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Move_16.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Move_16.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Move_16.ForeColor = System.Drawing.Color.Transparent;
            this.btn_Move_16.Location = new System.Drawing.Point(313, 162);
            this.btn_Move_16.Name = "btn_Move_16";
            this.btn_Move_16.Size = new System.Drawing.Size(59, 24);
            this.btn_Move_16.TabIndex = 1220;
            this.btn_Move_16.Text = "이동";
            this.btn_Move_16.UseVisualStyleBackColor = false;
            // 
            // btn_Set_16
            // 
            this.btn_Set_16.BackColor = System.Drawing.Color.Gray;
            this.btn_Set_16.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_Set_16.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set_16.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_Set_16.ForeColor = System.Drawing.Color.Transparent;
            this.btn_Set_16.Location = new System.Drawing.Point(251, 162);
            this.btn_Set_16.Name = "btn_Set_16";
            this.btn_Set_16.Size = new System.Drawing.Size(59, 24);
            this.btn_Set_16.TabIndex = 1219;
            this.btn_Set_16.Text = "설정";
            this.btn_Set_16.UseVisualStyleBackColor = false;
            // 
            // txt_Pos_16
            // 
            this.txt_Pos_16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Pos_16.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Pos_16.Location = new System.Drawing.Point(44, 162);
            this.txt_Pos_16.Name = "txt_Pos_16";
            this.txt_Pos_16.Size = new System.Drawing.Size(66, 23);
            this.txt_Pos_16.TabIndex = 1216;
            this.txt_Pos_16.Text = "0";
            this.txt_Pos_16.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Acl_16
            // 
            this.txt_Acl_16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Acl_16.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Acl_16.Location = new System.Drawing.Point(182, 162);
            this.txt_Acl_16.Name = "txt_Acl_16";
            this.txt_Acl_16.Size = new System.Drawing.Size(66, 23);
            this.txt_Acl_16.TabIndex = 1218;
            this.txt_Acl_16.Text = "0";
            this.txt_Acl_16.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Vel_16
            // 
            this.txt_Vel_16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_Vel_16.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txt_Vel_16.Location = new System.Drawing.Point(113, 162);
            this.txt_Vel_16.Name = "txt_Vel_16";
            this.txt_Vel_16.Size = new System.Drawing.Size(66, 23);
            this.txt_Vel_16.TabIndex = 1217;
            this.txt_Vel_16.Text = "0";
            this.txt_Vel_16.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
<<<<<<< HEAD
<<<<<<< HEAD
=======
            // txt_ConfigCode
            // 
            this.txt_ConfigCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_ConfigCode.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_ConfigCode.Location = new System.Drawing.Point(324, 285);
            this.txt_ConfigCode.Name = "txt_ConfigCode";
            this.txt_ConfigCode.Size = new System.Drawing.Size(65, 25);
            this.txt_ConfigCode.TabIndex = 1872;
            this.txt_ConfigCode.Tag = "3";
            this.txt_ConfigCode.Text = "0";
            this.txt_ConfigCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(171, 287);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(150, 17);
            this.label1.TabIndex = 1873;
            this.label1.Tag = "0";
            this.label1.Text = "Config Code";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
=======
>>>>>>> origin/Edit
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.chk_MarkingTest_UseTrayBarcode);
            this.groupBox2.Controls.Add(this.chk_MarkingTest_UseVisionAlign);
            this.groupBox2.Controls.Add(this.chk_MarkingTest_UseLaser);
            this.groupBox2.Controls.Add(this.chk_MarkingTest_UseVisionDecode);
            this.groupBox2.Controls.Add(this.chk_MarkingTest_UseTopVision);
            this.groupBox2.Controls.Add(this.chk_MarkingTest_UseLotMarkingData);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.White;
            this.groupBox2.Location = new System.Drawing.Point(242, 78);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(278, 239);
            this.groupBox2.TabIndex = 1683;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "수동 마킹 테스트 시 옵션";
            // 
            // btn_MarkingTestOption
            // 
            this.btn_MarkingTestOption.BackColor = System.Drawing.Color.Gray;
            this.btn_MarkingTestOption.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DodgerBlue;
            this.btn_MarkingTestOption.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_MarkingTestOption.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btn_MarkingTestOption.ForeColor = System.Drawing.Color.White;
            this.btn_MarkingTestOption.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_MarkingTestOption.Location = new System.Drawing.Point(459, 74);
            this.btn_MarkingTestOption.Name = "btn_MarkingTestOption";
            this.btn_MarkingTestOption.Size = new System.Drawing.Size(55, 23);
            this.btn_MarkingTestOption.TabIndex = 1684;
            this.btn_MarkingTestOption.Text = "▼";
            this.btn_MarkingTestOption.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_MarkingTestOption.UseVisualStyleBackColor = false;
            this.btn_MarkingTestOption.Click += new System.EventHandler(this.btn_MarkingTestOption_Click);
<<<<<<< HEAD
=======
            // txt_ConfigCode
            // 
            this.txt_ConfigCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt_ConfigCode.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txt_ConfigCode.Location = new System.Drawing.Point(324, 285);
            this.txt_ConfigCode.Name = "txt_ConfigCode";
            this.txt_ConfigCode.Size = new System.Drawing.Size(65, 25);
            this.txt_ConfigCode.TabIndex = 1872;
            this.txt_ConfigCode.Tag = "3";
            this.txt_ConfigCode.Text = "0";
            this.txt_ConfigCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(171, 287);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(150, 17);
            this.label1.TabIndex = 1873;
            this.label1.Tag = "0";
            this.label1.Text = "Config Code";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
>>>>>>> 2d263d9901e968179343557bec1d7aef7a2a77a9
=======
>>>>>>> origin/main
>>>>>>> origin/Edit
            // 
            // frmTeach
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(1434, 876);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pan_Input);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.Pan_Bottom);
            this.Controls.Add(this.TabTeach);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmTeach";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "frmTeach";
            this.Load += new System.EventHandler(this.frmTeach_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmTeach_KeyDown);
            this.GroupBox3.ResumeLayout(false);
            this.GroupBox3.PerformLayout();
            this.TabTeach.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.tab_Camera.ResumeLayout(false);
            this.tabPage6.ResumeLayout(false);
            this.tabPage7.ResumeLayout(false);
            this.tab_Device.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.tab_Manual.ResumeLayout(false);
            this.tabPage5.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picStrip)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tab_Jog.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.tab_IO.ResumeLayout(false);
            this.tabPage46.ResumeLayout(false);
            this.tabPage46.PerformLayout();
            this.Pan_Bottom.ResumeLayout(false);
            this.ContextMenuUnit.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.pan_Input.ResumeLayout(false);
            this.pan_Input.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.tabControl2.ResumeLayout(false);
            this.tabPage31.ResumeLayout(false);
            this.tabPage31.PerformLayout();
            this.tabPage32.ResumeLayout(false);
            this.tabPage32.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        internal GroupBox GroupBox3;
        public Label lbl_Dummy;
        public TextBox txt_Dummy;
        internal CheckBox chk_Dummy;
        public TabControl TabTeach;
        public Button btn_Dummy;
        public Timer Timer_Scan;
        public Panel Pan_Bottom;
        public Button btn_OPStop;
        public Button btn_Motion;
        public Button btn_Return;
        public Button btn_Save;
        public Button btn_CamView;
        public TabControl tab_Manual;
        public TabPage tabPage5;
        internal PictureBox picStrip;
        internal ContextMenuStrip ContextMenuUnit;
        internal ToolStripMenuItem Menu_SelectAll;
        internal ToolStripSeparator ToolStripSeparator1;
        internal ToolStripMenuItem Menu_SelectRow;
        internal ToolStripMenuItem Menu_SelectColumn;
        private ToolStripSeparator toolStripSeparator2;
        private TabPage tabPage2;
        public TabControl tab_IO;
        public TabControl tab_Jog;
        public TabPage tabPage3;
        public TextBox txt_JogVel;
        public TextBox txt_JogDistance;
        internal RadioButton rdo_Jog_4;
        internal RadioButton rdo_Jog_3;
        internal RadioButton rdo_Jog_2;
        internal RadioButton rdo_Jog_1;
        internal RadioButton rdo_Jog_0;
        public Label lbl_49;
        private TabPage tabPage4;
        public Label lbl_45;
        public Label lbl_41;
        public Label lbl_37;
        public Label lbl_33;
        public Label lbl_29;
        public Label lbl_25;
        public Label lbl_21;
        private TabPage tabPage46;
        public Button btn_AllStop;
        public Button btn_Manu_0;
        public Button btn_Manu_1;
        internal RadioButton rdo_Jog_5;
        internal Panel panel2;
        internal Label label8;
        public Label lbl_Output_15;
        public Label lbl_Output_14;
        public Label lbl_Output_13;
        public Label lbl_Output_12;
        public Label lbl_Output_11;
        public Label lbl_Output_10;
        public Label lbl_Output_9;
        public Label lbl_Output_8;
        public Label lbl_Output_7;
        public Label lbl_Output_6;
        public Label lbl_Output_5;
        public Label lbl_Output_4;
        public Label lbl_Output_3;
        public Label lbl_Output_2;
        public Label lbl_Output_1;
        public Label lbl_Output_0;
        internal Panel pan_Input;
        internal Label label427;
        private Panel panel1;
        public TabControl tabControl2;
        internal Label lbl_APos_2;
        public Label lbl_51;
        internal Button btn_CAM_Y_Jog_1;
        internal Button btn_CAM_Y_Jog_0;
        internal Button btn_SHUTTLE_X_Jog_0;
        internal Button btn_SHUTTLE_X_Jog_1;
        internal Label lbl_APos_3;
        internal Label lbl_APos_0;
        internal Button btn_LD_TRAY_Z_Jog_0;
        internal Button btn_LD_TRAY_Z_Jog_1;
        public Label lbl_50;
        public Label lbl_54;
        public TabPage tabPage31;
        public Label lbl_Pos_9;
        public Label lbl_Pos_8;
        public Label lbl_Pos_3;
        public Label lbl_Pos_7;
        public Label lbl_Pos_2;
        public Label lbl_Pos_6;
        public Label lbl_Pos_1;
        public Label lbl_Pos_0;
        public Label lbl_Pos_4;
        public Label lbl_Pos_5;
        public TextBox txt_Pos_0;
        public TextBox txt_Acl_5;
        public TextBox txt_Acl_2;
        public TextBox txt_Vel_5;
        public Button btn_Set_0;
        public TextBox txt_Pos_5;
        public TextBox txt_Vel_2;
        public TextBox txt_Acl_4;
        public Button btn_Move_0;
        public TextBox txt_Vel_4;
        public TextBox txt_Pos_2;
        public TextBox txt_Pos_4;
        public TextBox txt_Pos_9;
        public Button btn_Set_1;
        public TextBox txt_Vel_9;
        public Button btn_Move_1;
        public TextBox txt_Acl_9;
        public Button btn_Set_3;
        public TextBox txt_Pos_8;
        public Button btn_Move_3;
        public TextBox txt_Vel_8;
        public Button btn_Set_2;
        public TextBox txt_Acl_8;
        public Button btn_Move_2;
        public TextBox txt_Acl_6;
        public TextBox txt_Vel_0;
        public TextBox txt_Vel_6;
        public TextBox txt_Acl_3;
        public TextBox txt_Pos_6;
        public TextBox txt_Acl_0;
        public TextBox txt_Pos_7;
        public TextBox txt_Vel_3;
        public TextBox txt_Vel_7;
        public TextBox txt_Pos_1;
        public TextBox txt_Acl_7;
        public TextBox txt_Pos_3;
        public TextBox txt_Vel_1;
        public TextBox txt_Acl_1;
        public Button btn_Set_7;
        public Button btn_Move_6;
        public Button btn_Move_7;
        public Button btn_Set_6;
        public Button btn_Set_8;
        public Button btn_Move_8;
        public Button btn_Set_9;
        public Button btn_Move_9;
        public Button btn_Set_4;
        public Button btn_Move_4;
        public Button btn_Move_5;
        public Button btn_Set_5;
        private TabPage tabPage32;
        public Label lbl_Pos_19;
        public Label lbl_Pos_18;
        public Label lbl_Pos_13;
        public Label lbl_Pos_17;
        public Label lbl_Pos_12;
        public Label lbl_Pos_16;
        public Label lbl_Pos_11;
        public Label lbl_Pos_10;
        public Label lbl_Pos_14;
        public Label lbl_Pos_15;
        public TextBox txt_Pos_10;
        public TextBox txt_Acl_11;
        public TextBox txt_Vel_10;
        public TextBox txt_Pos_11;
        public TextBox txt_Acl_10;
        public Button btn_Move_10;
        public TextBox txt_Vel_11;
        public Button btn_Set_11;
        public Button btn_Move_11;
        public Button btn_Set_10;
        public Button btn_Move_14;
        public Button btn_Set_14;
        public TextBox txt_Pos_14;
        public TextBox txt_Vel_14;
        public TextBox txt_Acl_14;
        public Button btn_Set_12;
        public Button btn_Move_12;
        public Button btn_Set_18;
        public TextBox txt_Acl_12;
        public TextBox txt_Vel_12;
        public Button btn_Move_18;
        public TextBox txt_Pos_12;
        public Button btn_Move_13;
        public Button btn_Set_13;
        public TextBox txt_Pos_13;
        public TextBox txt_Acl_18;
        public TextBox txt_Vel_13;
        public TextBox txt_Acl_13;
        public Button btn_Move_15;
        public Button btn_Set_15;
        public TextBox txt_Vel_18;
        public TextBox txt_Acl_15;
        public TextBox txt_Vel_15;
        public TextBox txt_Pos_15;
        public Button btn_Set_19;
        public TextBox txt_Pos_18;
        public Button btn_Move_19;
        public Button btn_Set_17;
        public Button btn_Move_17;
        public TextBox txt_Pos_17;
        public TextBox txt_Vel_17;
        public TextBox txt_Acl_19;
        public TextBox txt_Acl_17;
        public TextBox txt_Pos_19;
        public TextBox txt_Vel_19;
        public Button btn_Move_16;
        public Button btn_Set_16;
        public TextBox txt_Pos_16;
        public TextBox txt_Acl_16;
        public TextBox txt_Vel_16;
        internal Label lbl_APos_1;
        public Label lbl_52;
        internal Button btn_LASER_Y_Jog_0;
        internal Button btn_LASER_Y_Jog_1;
        public Label lbl_53;
        internal Button btn_Home_2;
        internal Button btn_Home_1;
        internal Button btn_Home_0;
        public Label lbl_65;
        public Label lbl_64;
        public Label lbl_47;
        public Label lbl_43;
        public Label lbl_39;
        public Label lbl_35;
        public Label lbl_31;
        public Label lbl_27;
        public Label lbl_23;
        public Label lbl_66;
        public Label lbl_48;
        public Label lbl_44;
        public Label lbl_40;
        public Label lbl_36;
        public Label lbl_32;
        public Label lbl_28;
        public Label lbl_24;
        public Label lbl_63;
        public Label lbl_62;
        public Label lbl_60;
        public Label label23;
        public Label lbl_46;
        public Label lbl_42;
        public Label lbl_38;
        public Label lbl_34;
        public Label lbl_30;
        public Label lbl_26;
        public Label lbl_22;
        public Label lbl_58;
        public Label lbl_57;
        public Label lbl_56;
        public Label lbl_55;
        public TextBox txt_PitchMoveXVel;
        public Label lbl_4;
        public TextBox txt_XTray;
        public TextBox txt_YTray;
        public TextBox txt_XTrayPitch;
        public TextBox txt_YTrayPitch;
        public Label lbl_1;
        public Label lbl_0;
        public Label label123;
        public Label label127;
        public Button btn_Manu_3;
        public Button btn_Manu_2;
        public Label lbl_59;
        public TabControl tab_Device;
        public TabPage tabPage1;
        public Label lbl_Input_31;
        public Label lbl_Input_30;
        public Label lbl_Input_29;
        public Label lbl_Input_28;
        public Label lbl_Input_27;
        public Label lbl_Input_26;
        public Label lbl_Input_25;
        public Label lbl_Input_24;
        public Label lbl_Input_23;
        public Label lbl_Input_22;
        public Label lbl_Input_21;
        public Label lbl_Input_20;
        public Label lbl_Input_19;
        public Label lbl_Input_18;
        public Label lbl_Input_17;
        public Label lbl_Input_16;
        public Label lbl_Input_15;
        public Label lbl_Input_14;
        public Label lbl_Input_13;
        public Label lbl_Input_12;
        public Label lbl_Input_11;
        public Label lbl_Input_10;
        public Label lbl_Input_9;
        public Label lbl_Input_8;
        public Label lbl_Input_7;
        public Label lbl_Input_6;
        public Label lbl_Input_5;
        public Label lbl_Input_4;
        public Label lbl_Input_3;
        public Label lbl_Input_2;
        public Label lbl_Input_1;
        public Label lbl_Input_0;
        public TabControl tab_Camera;
        public TabPage tabPage6;
        private Panel pan_Cam_0;
        private TabPage tabPage7;
        private Panel pan_Cam_1;
        public TextBox txt_ModelCodeStartPos;
        public TextBox txt_ConfigCodeLength;
        public Label label45;
        public TextBox txt_ConfigCodeStartPos;
        public Label lbl_RecipeColor;
        public Label lbl_11;
        public Label lbl_7;
        public TextBox txt_ModelCodeLength;
        public Label lbl_12;
        public Label lbl_8;
        public TextBox txt_CompanyCodeLength;
        public TextBox txt_CompanyCodeStartPos;
        public Label lbl_10;
        public Label lbl_6;
        public TextBox txt_EEEERCodeLength;
        public TextBox txt_EEEERCodeStartPos;
        public Label lbl_9;
        public Label lbl_5;
        public Label lbl_67;
        public TextBox txt_LaserOffset_Y;
        public TextBox txt_LaserOffset_T;
        public TextBox txt_LaserOffset_X;
        public Label label51;
        public Label label50;
        private Panel panel4;
        public Label label108;
        public Label label113;
        public Label label124;
        public Label label129;
        public Label lbl_14;
        public Label lbl_2;
        public Label lbl_18;
        public TextBox txt_Laser_Recipe;
        public Label lbl_17;
        public Label lbl_15;
        public TextBox txt_LaserTextLength_0;
        public Label lbl_16;
        public Label lbl_19;
        public TextBox txt_LaserTextSelect;
        private ComboBox cob_LaserTextCnt;
        public Label lbl_20;
        public TextBox txt_LaserBarcodeSelect;
        public Label lbl_13;
        public TextBox txt_ModelCode;
        public TextBox txt_LaserTextLength_2;
        public TextBox txt_LaserTextLength_1;
        public TextBox txt_LaserTextLength;
        public TextBox txt_PitchMoveYVel;
        public Label label42;
        public GroupBox groupBox1;
        public Label label46;
        public Label lbl_MarkResult_T;
        public Label lbl_MarkResult_Y;
        public Button btn_Manu_10;
        public Label label529;
        public Label label530;
        public Label lbl_MarkResult_X;
        private CheckBox chk_MarkingTest_UseLotMarkingData;
        private CheckBox chk_MarkingTest_UseVisionDecode;
        private CheckBox chk_MarkingTest_UseLaser;
        private CheckBox chk_MarkingTest_UseVisionAlign;
        public TextBox txt_YSize;
        public Label label47;
        public Label lbl_3;
        public TextBox txt_XSize;
        public Label lbl_61;
        private CheckBox chk_MarkingTest_UseTopVision;
        private CheckBox chk_MarkingTest_UseTrayBarcode;
        internal Button btn_Home_3;
        public TextBox txt_EEEERCode;
        public Label lbl_68;
<<<<<<< HEAD
<<<<<<< HEAD
        public GroupBox groupBox2;
        public Button btn_MarkingTestOption;
=======
        public TextBox txt_ConfigCode;
        public Label label1;
>>>>>>> 2d263d9901e968179343557bec1d7aef7a2a77a9
=======
        public TextBox txt_ConfigCode;
        public Label label1;
=======
        public GroupBox groupBox2;
        public Button btn_MarkingTestOption;
>>>>>>> origin/main
>>>>>>> origin/Edit
    }
}