using System;
using System.Drawing;
using System.Windows.Forms;


namespace Macro
{
    public partial class frmMsg : Form
    {
        public frmMsg()
        {
            InitializeComponent();
        }

        private void frmMsg_Load(object sender, EventArgs e)
        {
            if (gMC.FormLeft)
            {
                this.StartPosition = FormStartPosition.Manual;

                this.Left = 0 + gMC.AppWidth / 2 - (this.Width / 2);
                this.Top = gMC.AppHeight / 2 - (this.Height / 2);
            }
            else
            {
                this.Left = gMC.AppWidth + gMC.AppWidth / 2 - (this.Width / 2);
                this.Top = gMC.AppHeight / 2 - (this.Height / 2);
            }

            lbl_Title.Text = gMsg.Title;
            lbl_Msg.Text = gMsg.Msg;
            btn_OK.Text = gMsg.Btn_Name1;
            btn_Cancle.Text = gMsg.Btn_Name2;
            btn_Option.Text = gMsg.Btn_Name3;
            //Me.KeyPreview = True

            if (gMsg.MsgRedColor)
            {
                lbl_Title.ForeColor = Color.Red;
                lbl_Msg.ForeColor = Color.Red;
            }
            else
            {
                lbl_Title.ForeColor = Color.Black;
                lbl_Msg.ForeColor = Color.Black;
            }

            btn_OK.Visible = false;
            btn_Cancle.Visible = false;
            btn_Option.Visible = false;

            switch (gMsg.BtnMode)
            {
                case 0:  //ok 버튼만 있을 경우
                    btn_OK.Visible = true;
                    btn_OK.Location = new Point(198, 116);
                    break;

                case 1:
                    btn_OK.Visible = true;
                    btn_OK.Location = new Point(124, 116);

                    btn_Cancle.Visible = true;
                    btn_Cancle.Location = new Point(265, 116);
                    break;

                case 2:
                    btn_OK.Visible = true;
                    btn_OK.Location = new Point(57, 116);

                    btn_Cancle.Visible = true;
                    btn_Cancle.Location = new Point(198, 116);

                    btn_Option.Visible = true;
                    btn_Option.Location = new Point(339, 116);
                    break;
            }
            if (gFrm.Error != null)
            {
                this.Top = gFrm.Error.Top - this.Height - 5;
            }
        }
        public void btn_OK_Click(object sender, EventArgs e)
        {
            SelectOK(btn_OK.Text);

            this.Close();
            gFrm.Msg = null;
        }
        private void btn_Cancle_Click(object sender, EventArgs e)
        {
            SelectCancel(btn_Cancle.Text);

            this.Close();
            gFrm.Msg = null;
        }
        private void btn_Option_Click(object sender, EventArgs e)
        {
            SelectOption(btn_Option.Text);

            this.Close();
            gFrm.Msg = null;
        }

        public static void SelectOK(string btnName)
        {
            switch (gMsg.MsgMode)
            {
                case 0: ///Nomal Msg
                    break;

                case 1: ///Program EXIT
                    gData.SaveConfigData();
                    gAxis.AllStop();
                    gMC.Exit = true;
                    break;

                case 2:  //작업 완료
                    gOP.SetStop();
                    break;

                case 9:  //넥 인라인 로더 트레이 감지 실패 - LOT 완료
                    gMC.Lot.InlineComplete = true;
                    gData.SaveLotInfo();
                    break;

                case 12:  //얼라인 검사 실패 - 재시도 및 시작
                    gOP.SetReset();
                    gOP.SetStart();
                    break;
            }
            gData.SaveLog(string.Format("[Msg Box] Mode - {0}  {1} Click", gMsg.MsgMode, btnName));

            gMsg.MsgMode = 0;
            gMsg.MsgOk = true;
        }
        public static void SelectCancel(string btnName)
        {
            switch (gMsg.MsgMode)
            {
                case 0: ///Nomal Msg
                    break;

                case 1: ///Program EXIT
                    break;


                case 9:  //넥 인라인 로더 트레이 감지 실패 - 재투입 대기
                    gMC.Lot.InlineBundleStatus = BundleStatus.Continue;
                    gData.SaveLotInfo();
                    break;

                case 10: //셔틀 트레이 감지 실패 - 트레이 없음
                    gSt.Shuttle = new TrayInfo();
                    gSeq.Shuttle.SequenceReset();

                    gData.SaveDeviceInfo();
                    break;

                case 11: //셔틀 트레이 ID 검사 실패 - 트레이 배출
                    gSt.Shuttle.On = 3;
                    gData.SaveDeviceInfo();
                    break;

<<<<<<< HEAD
<<<<<<< HEAD
                case 12: //얼라인 검사 실패 - 정지
=======
                case 12: //얼라인 검사 실패 - NG 처리
>>>>>>> 2d263d9901e968179343557bec1d7aef7a2a77a9
=======
                case 12: //얼라인 검사 실패 - NG 처리
=======
                case 12: //얼라인 검사 실패 - 정지
>>>>>>> origin/main
>>>>>>> origin/Edit
                    //gSt.Shuttle.Unit[gSeq.Laser.m_nDeviceNo].On = 3;
                    //gSt.Shuttle.Map = gData.UpdateMapData(gSt.Shuttle.Map, gSt.Shuttle.Unit[gSeq.Laser.m_nDeviceNo].DeviceNo, gSt.Shuttle.Unit[gSeq.Laser.m_nDeviceNo].On.ToString());

                    //if (gManu.MarkingTest)
                    //    gFrm.Teach.m_sTrayMap = gData.UpdateMapData(gFrm.Teach.m_sTrayMap, gSt.Shuttle.Unit[gSeq.Laser.m_nDeviceNo].DeviceNo, gSt.Shuttle.Unit[gSeq.Laser.m_nDeviceNo].On.ToString());
                    //else
                    //{
                    //    gMC.Lot.QtyAlignNG++;
                    //}
                    //gData.SaveLotInfo();
                    //gData.SaveThreadDeviceInfo();
                    //gFrm.Main.UpdateViewStrip();
                    break;

                case 13: //레이저 마킹 실패 - NG 처리
                    gSt.Shuttle.Unit[gSeq.Laser.m_nDeviceNo].On = 5;
                    gSt.Shuttle.Map = gData.UpdateMapData(gSt.Shuttle.Map, gSt.Shuttle.Unit[gSeq.Laser.m_nDeviceNo].DeviceNo, gSt.Shuttle.Unit[gSeq.Laser.m_nDeviceNo].On.ToString());

                    if (gManu.MarkingTest)
                        gFrm.Teach.m_sTrayMap = gData.UpdateMapData(gFrm.Teach.m_sTrayMap, gSt.Shuttle.Unit[gSeq.Laser.m_nDeviceNo].DeviceNo, gSt.Shuttle.Unit[gSeq.Laser.m_nDeviceNo].On.ToString());
                    else
                    {
                        gMC.QtyNG++;
                        gMC.Lot.QtyNG++;
                    }
                    gData.SaveLotInfo();
                    gData.SaveThreadDeviceInfo();
                    gFrm.Main.UpdateViewStrip();
                    break;

                case 14: //바코드 검사 실패 - 트레이 배출
                    gManu.TrayOut = true;
                    gSt.Shuttle.On = 3;
                    gData.SaveDeviceInfo();
<<<<<<< HEAD
<<<<<<< HEAD
=======
                    gOP.SetStart();

=======
>>>>>>> origin/Edit

                    //gSt.Shuttle.Unit[gSeq.Laser.m_nDeviceNo].On = 4;
                    //gSt.Shuttle.Map = gData.UpdateMapData(gSt.Shuttle.Map, gSt.Shuttle.Unit[gSeq.Laser.m_nDeviceNo].DeviceNo, gSt.Shuttle.Unit[gSeq.Laser.m_nDeviceNo].On.ToString());

<<<<<<< HEAD
=======
                    gOP.SetStart();

>>>>>>> 2d263d9901e968179343557bec1d7aef7a2a77a9
=======
>>>>>>> origin/main
>>>>>>> origin/Edit
                    //if (gManu.MarkingTest)
                    //    gFrm.Teach.m_sTrayMap = gData.UpdateMapData(gFrm.Teach.m_sTrayMap, gSt.Shuttle.Unit[gSeq.Laser.m_nDeviceNo].DeviceNo, gSt.Shuttle.Unit[gSeq.Laser.m_nDeviceNo].On.ToString());
                    //else
                    //{
                    //    gMC.QtyNG++;
                    //    gMC.Lot.QtyNG++;
                    //}
                    //gData.SaveLotInfo();
                    //gData.SaveThreadDeviceInfo();
                    //gFrm.Main.UpdateViewStrip();
                    break;

                case 15: //중복 마킹 검사 실패 - NG 처리
                    gSt.Shuttle.Unit[gSeq.Laser.m_nDeviceNo].On = 6;
                    gSt.Shuttle.Map = gData.UpdateMapData(gSt.Shuttle.Map, gSt.Shuttle.Unit[gSeq.Laser.m_nDeviceNo].DeviceNo, gSt.Shuttle.Unit[gSeq.Laser.m_nDeviceNo].On.ToString());

                    if (gManu.MarkingTest)
                        gFrm.Teach.m_sTrayMap = gData.UpdateMapData(gFrm.Teach.m_sTrayMap, gSt.Shuttle.Unit[gSeq.Laser.m_nDeviceNo].DeviceNo, gSt.Shuttle.Unit[gSeq.Laser.m_nDeviceNo].On.ToString());
                    else
                    {
                        gMC.Lot.QtyAlignNG++;
                    }
                    gData.SaveLotInfo();
                    gData.SaveThreadDeviceInfo();
                    gFrm.Main.UpdateViewStrip();
                    break;
            }


            gData.SaveLog(string.Format("[Msg Box] Mode - {0}  {1} Click", gMsg.MsgMode, btnName));

            gMsg.MsgMode = 0;
            gMsg.MsgCancle = true;
        }

        public static void SelectOption(string btnName)
        {
            switch (gMsg.MsgMode)
            {
                case 12: //얼라인 검사 실패 - 트레이 배출
                case 13: //레이저 마킹 실패 - 트레이 배출
                case 15: //중복 마킹 검사 실패 - 트레이 배출
                    gManu.TrayOut = true;
                    gSt.Shuttle.On = 3;
                    gData.SaveDeviceInfo();
                    gOP.SetStart();
                    break;
            }

            gData.SaveLog(string.Format("[Msg Box] Mode - {0}  {1} Click", gMsg.MsgMode, btnName));

            gMsg.MsgMode = 0;
            gMsg.MsgOption = true;
        }

        private void frmMsg_FormClosed(object sender, FormClosedEventArgs e)
        {
            gMsg.FormLoad = false;
            gFrm.Msg = null;
        }
    }
}
