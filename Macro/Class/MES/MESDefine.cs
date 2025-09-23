namespace Macro
{
    public enum eSF
    {
        HEARTBIT,
        /// <summary>Abort Transaction                                     H ↔ E		√               </summary>
        S1F0,
        /// <summary>Are You There Request                                 H ↔ E		√               </summary>
        S1F1,
        /// <summary>Are You There Data                                    H ↔ E		√	             </summary>
        S1F2,
        /// <summary>Selected Equipment Status Request                     H → E		√	             </summary>
        S1F3,
        /// <summary>Selected Equipment Status Data                        H ← E		√	             </summary>
        S1F4,
        /// <summary>Abort Transaction                                     H ↔ E		√               </summary>
        S2F0,
        /// <summary>Link Test Request                                     H → E		√	             </summary>
        S2F3,
        /// <summary>Link Test Response                                    H ← E		√	             </summary>
        S2F4,
        /// <summary>Date Time Request                                    H ← E Optional(설비별)   √	 </summary>
        S2F17,
        /// <summary>Date Time Data                                       H → E Optional(설비별)   √	 </summary>
        S2F18,
        /// <summary>Trace Initialize Send                                H → E			             </summary>
        S2F23,
        /// <summary>Trace Initialize Acknowledge                         H ← E			             </summary>
        S2F24,
        /// <summary>Date and Time Set Request                            H → E		√	             </summary>
        S2F31,
        /// <summary>Date and Time Set Acknowledge                        H ← E		√	             </summary>
        S2F32,
        /// <summary>Enhanced Remote Command                              H → E			             </summary>
        S2F49,
        /// <summary>Enhanced Remote Command Acknowledge                  H ← E			             </summary>
        S2F50,
        /// <summary>Idle Reason Code Request                             H ← E Optional(설비별)   √	 </summary>
        S2F61,
        /// <summary>Idle Reason Code Data                                H → E Optional(설비별)   √	 </summary>
        S2F62,
        /// <summary>Abort Transaction                                     H ↔ E		√               </summary>
        S5F0,
        /// <summary>Alarm Report Send                                     H ← E		√	             </summary>
        S5F1,
        /// <summary>Alarm Report Acknowledge                              H → E		√	             </summary>
        S5F2,
        /// <summary>List Alarms Request                                   H → E Optional(설비별)       </summary>
        S5F5,
        /// <summary>List Alarm Data                                       H ← E Optional(설비별)       </summary>
        S5F6,
        /// <summary>Abort Transaction                                     H ↔ E		√               </summary>
        S6F0,
        /// <summary>Trace Data Send                                       H ← E			             </summary>
        S6F1,
        /// <summary>Trace Data Acknowledge                                H → E			             </summary>
        S6F2,
        /// <summary>Event Report Send                                    H ← E			             </summary>
        S6F11,
        /// <summary>Event Report Acknowledge                             H → E			             </summary>
        S6F12,
        /// <summary>Abort Transaction                                     H ↔ E		√               </summary>
        S7F0,
        /// <summary>Current EPPD Request                                 H → E			             </summary>
        S7F19,
        /// <summary>Current EPPD Data                                    H ← E			             </summary>
        S7F20,
        /// <summary>Formatted Process Program Send                       H ↔ E		√	             </summary>
        S7F23,
        /// <summary>Formatted Process Program Acknowledge                H ↔ E		√	             </summary>
        S7F24,
        /// <summary>Formatted Process Program Request                    H ↔ E			             </summary>
        S7F25,
        /// <summary>Formatted Process program Data                       H ↔ E			             </summary>
        S7F26,
        /// <summary>Process Program Verification Send                    H ← E		√	             </summary>
        S7F27,
        /// <summary>Process Program Verification Acknowledge             H → E		√	             </summary>
        S7F28,
        /// <summary>Abort Transaction                                     H ↔ E		√               </summary>
        S9F0,
        /// <summary>Unrecognized Stream Type                              H ← E			             </summary>
        S9F3,
        /// <summary>Unrecognized Function Type                            H ← E			             </summary>
        S9F5,
        /// <summary>Transaction Timer Timeout                             H ← E			             </summary>
        S9F9,
        /// <summary>Conversation Timeout                                 H ← E			             </summary>
        S9F13,
        /// <summary>Abort Transaction                                     H ↔ E		√               </summary>
        S10F0,
        /// <summary>Terminal Request                                     H ← E		√	             </summary>
        S10F1,
        /// <summary>Terminal Request Acknowledge                         H → E		√	             </summary>
        S10F2,
        /// <summary>Terminal Display, Single                             H → E		√	             </summary>
        S10F3,
        /// <summary>Terminal Display, Single Acknowledge                 H ← E		√	             </summary>
        S10F4,
    }
    public enum eCEID
    {
        ControlStateChange = 10101,       //  Control State Change Report         Control State 변경되면 보고
        EquipmentStateChange = 10102,     //	Equipment State Change Report       Equipment State 변경되면 보고
        NewEquipmentStateChange = 10108,  //	New Equipment State Change Report   New Equipment State 변경되면 보고 (추가됨)

        ProcessProgramChanged = 40101,    //	Process Program Changed Report      Recipe 신규등록 / 삭제 / 변경 시 보고
        PPSelected = 40102,               //	PP-Selected Report	                PP_SELECT 명령 수신 후 설비에서 수행 완료되면 보고
        PPUploadCompleted = 40103,        //	PP Upload Completed Report          PP_UPLOAD_CONFIRM 명령의 단순 응답

        LotProcessingStarted = 20101,     //	Lot Processing Started Report	    Lot Start 이벤트 보고 (MGZ 장착설비)
        LotProcessingCompleted = 20102,   //	Lot Processing Completed Report	    Lot Completed 이벤트 보고 (MGZ 장착설비)
        Canceled = 20103,                 //	Canceled Report                     작업 취소 시 보고
        Aborted = 20104,                  //	Aborted Report                      Tray Processing 이후 작업 취소(Abort) 시 보고
        TraceData = 20105,                //	Trace Data Report                   (주기적 수집 항목 있는 경우 사용)	실시간 설비 Processing Data 보고 시 사용
        LotID = 20106,                    //	Lot ID Report                       Magazine Barcode를 Scan하면 보고
        TrayID = 20301,                   //	Tray ID Report                      Tray ID를 Reading 시 보고
        TrayProcessingStarted = 20302,    //	Tray Processing Started Report      Tray 작업 시작 시 보고
        TrayProcessingCompleted = 20303,  //	Tray Processing Completed Report    Tray 작업 완료 시 보고

        IdleReason = 50101,               //	Idle Reason Report	                비가동 사유 보고
        IdleReasonSet = 50102,            //	Idle Reason Set Report	            설비에 설정된 시간을 초과하는 경우 보고 (설비 비가동 시작시간 / 종료시간 / 사유)
        IdleReasonReset = 50103,          //	Idle Reason Reset Report	        설비에 설정된 시간을 초과하는 경우 보고 (설비 비가동 시작시간 / 종료시간 / 사유)
        Count
    }
    public enum eControlState
    {
        NONE = 0,
        Online = 1,
        Offline = 2
    }

    public enum eEQPState
    {
        NONE = 0,
        Init = 1,
        Idle = 2,
        Setup = 3,
        Ready = 4,
        Executing = 5,      //(=Run)
        Pause = 6           //(=Down)
    }
    public enum eEQPStateNew
    {
        NONE = 0,
        Run,
        IdleStarved,
        IdleBlocked,
        Idle,
        Down
    }
    public enum eAlarmState
    {
        SET = 160,
        RESET = 32,
    }
    public struct RCMD_PP_SELECT
    {
        public int Res;
        public string EQPID;
        public string TIME;
        public string LOTID;
        public string RECIPEID;
        public string CODE;
        public string TEXT;
    }
    public struct RCMD_PP_UPLOAD_CONFIRM
    {
        public int Res;
        public string EQPID;
        public string TIME;
        public string LOTID;
        public string RECIPEID;
        public string CODE;
        public string TEXT;
    }

    public struct RCMD_LOT_START
    {
        public int Res;
        public string EQPID;
        public string TIME;
        public string LOTID;
        public string RECIPEID;
        public string EEEERCODE;
        public string COMPANYCODE;
        public string OPERATORID;
        public string LENSID;
        public string VCMID;
        public string FILTERID;
        public string FLEXID;
        public string STIFFENERID;

        /// <summary>
        /// 전체 Product ID (모듈ID별 ':'로 구분)
        /// </summary>
        public string PRODUCTID;
        public string CODE;
        public string TEXT;
    }

    public struct RCMD_ABORT
    {
        public int Res;
        public string EQPID;
        public string TIME;
        public string LOTID;
        public string CODE;
        public string TEXT;
    }
    public struct RCMD_STOP
    {
        public int Res;
        public string EQPID;
        public string TIME;
        public string CODE;
        public string TEXT;
    }
    public struct RCMD_TRAY_ID_CONFIRM
    {
        public int Res;
        public string EQPID;
        public string TIME;
        public string LOTID;
        public string RECIPEID;
        public string OPERATORID;
        public string CODE;
        public string TEXT;
    }
    public struct S7F25_FormattedProcessProgram
    {
        public int Res;
        public string EQPID;
        public string TIME;
        public string LOTID;
        public string RECIPEID;
    }
    public struct Acknowledge
    {
        public int SystemByte;
        public int CEID;
        public int Ack;
    }
    public struct stSendData
    {
        public eSF SF;
        public string SystemByte;
        public string Data;
    }
}
