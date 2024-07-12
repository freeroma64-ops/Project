using System.Runtime.InteropServices;

public class AlphaMotion_MotionNet
{
    //====================== System Management Function ====================================================//
    //bManual = 0, Auto , nCon number is set automatically
    //bManual = 1, Manual, nCon Number is set to dip switch
    //npNumCons, Number of boards attached to the computer
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiSysLoad(int bManual, ref int npNumCons);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiSysUnload();

    //====================== Commuction Management Function ====================================================//
    // 통신 초기화 함수
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiSysComm(int nCon);

    // 통신 리셋 함수
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiReset(int nCon);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiConInit(int nCon);

    //사이클릭 통신
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCyclicBegin(int nCon);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCyclicEnd(int nCon);

    //통신 속도
    //0 : 2.5 Mbps, 1 : 5 Mbps, 2 : 10 Mbps, 3 : 20 Mbps
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiSetCommSpeed(int nCon, int nCommSpeed);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGetCommSpeed(int nCon, ref int npCommSpeed);

    //====================== Motion Parameter Management Function ============================================
    //파라미터 파일 읽어오기(.PRM)
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiConParamLoad();

    //파라미터 파일 저장하기(.PRM)
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiConParamSave();

    //======================  Motion interface I/O Configure and Control Function ============================
    //nState=0, emSERVO_OFF.
    //nState=1, emSERVO_ON.
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetServoOn(int nCon, int nAxis, int nState);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetServoOn(int nCon, int nAxis, ref int npState);

    //nState=0, reset.
    //nState=1, set.
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetServoReset(int nCon, int nAxis, int nState);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetServoReset(int nCon, int nAxis, ref int npState);

    //inp_logic=0, active LOW.(Default)
    //inp_logic=1, active HIGH.
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetServoInpLevel(int nCon, int nAxis, int nLevel);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetServoInpLevel(int nCon, int nAxis, ref int npLevel);

    //inp_enable=0, Disabled (Default)
    //inp_enable=1, Enabled
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetServoInpEnable(int nCon, int nAxis, int nEnable);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetServoInpEnable(int nCon, int nAxis, ref int npEnable);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetServoInp(int nCon, int nAxis, ref int npInp);

    //alm_logic=0, active LOW. (Default)
    //alm_logic=1, active HIGH.
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetServoAlarmLevel(int nCon, int nAxis, int nLevel);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetServoAlarmLevel(int nCon, int nAxis, ref int npLevel);

    //alm_mode=0, motor immediately stops(Default)
    //alm_mode=1, motor decelerates then stops
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetServoAlarmAction(int nCon, int nAxis, int nAction);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetServoAlarmAction(int nCon, int nAxis, ref int npAction);

    //el_logic=0, active LOW.(Default)
    //el_logic=1, active HIGH.
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetLimitLevel(int nCon, int nAxis, int nLevel);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetLimitLevel(int nCon, int nAxis, ref int npLevel);

    //el_act=0, motor immediately stops.(Default)
    //el_act=1, motor decelerates then stops.
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetLimitAction(int nCon, int nAxis, int nAction);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetLimitAction(int nCon, int nAxis, ref int npAction);

    //org_logic=0, active LOW.(Default)
    //org_logic=1, active HIGH.
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetOrgLevel(int nCon, int nAxis, int nLevel);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetOrgLevel(int nCon, int nAxis, ref int npLevel);

    //CPhase_logic=0, active LOW.(Default)
    //CPhase_logic=1, active HIGH.
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetEzLevel(int nCon, int nAxis, int nLevel);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetEzLevel(int nCon, int nAxis, ref int npLevel);

    //soft limit of positive direction -134,217,728 <= P <= 134,217,727
    //soft limit of negative direction -134,217,728 <= N <= 134,217,727
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetSoftLimitPos(int nCon, int nAxis, double dLimitP, double dLimitN);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetSoftLimitPos(int nCon, int nAxis, ref double dpLimitP, ref double dpLimitN);

    //Action: The reacting method of soft limit
    //Action =0, INT
    //Action =1, Immediately stop
    //Action =2, slow down then stop
    //Action =3, Change Velocity
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetSoftLimitAction(int nCon, int nAxis, int nAction);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetSoftLimitAction(int nCon, int nAxis, ref int npAction);

    //nEnable=0, softlimit disale (default)
    //nEnable=1, softlimit enable
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetSoftLimitEnable(int nCon, int nAxis, int nEnable);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetSoftLimitEnable(int nCon, int nAxis, ref int npEnable);

    //limit pos ( 0 <= ResetPos <= 134217727)
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetRCountResetPos(int nCon, int nAxis, double dPos);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetRCountResetPos(int nCon, int nAxis, ref double dpPos);

    //nEnable=0, ring counter(Position RollOver) disale (default)
    //nEnable=1, ring counter(Position RollOver) enable
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetRCountEnable(int nCon, int nAxis, int nEnable);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetRCountEnable(int nCon, int nAxis, ref int npEnable);

    //erc_logic=0, active LOW.(Default)
    //erc_logic=1, active HIGH
    //Slave Motion Board Only  
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetServoCrcLevel(int nCon, int nAxis, int nLevel);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetServoCrcLevel(int nCon, int nAxis, ref int npLevel);

    //crc_on_time=0 12us
    //crc_on_time=1 102us
    //crc_on_time=2 409us
    //crc_on_time=3 1.6ms
    //crc_on_time=4 13ms
    //crc_on_time=5 52ms
    //crc_on_time=6 104ms (Default)
    //crc_on_time=7 erc level out
    //Slave Motion Module Only
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetServoCrcTime(int nCon, int nAxis, int nOnTime);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetServoCrcTime(int nCon, int nAxis, ref int npOnTime);

    //Automatically outputs an CRC signal when the axis is stopped immediately by a +EL,-EL, ALM, or #CEMG input signal. However, the CRC signal is not output when a
    //deceleration stop occurs on the axis. 
    //Even if the EL signal is specified for a normal stop, by setting MOD = "010X000" (feed to the EL position) in the RMD register, 
    //the CRC signal is output if an immediate stop occurs
    //crc_enable=0, manual error counter clear output 
    //crc_enable=1, automatic error counter clear output (Default)
    //Slave Motion Module Only
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetServoCrcEnable(int nCon, int nAxis, int nEnable);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetServoCrcEnable(int nCon, int nAxis, ref int npEnable);

    //crc signal active command 
    //Slave Motion Module Only
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetServoCrcOn(int nCon, int nAxis);

    //crc signal deactive command 
    //Slave Motion Module Only
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetServoCrcReset(int nCon, int nAxis);

    //sd_logic=0, active LOW.(Default)
    //sd_logic=1, active HIGH.
    //Main Local Axis Only
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetSdLevel(int nCon, int nAxis, int nLevel);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetSdLevel(int nCon, int nAxis, ref int npLevel);

    //sd_mode=0, slow down only(Default)
    //sd_mode=1, slow down then stop
    //Main Local Axis Only
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetSdAction(int nCon, int nAxis, int nStop);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetSdAction(int nCon, int nAxis, ref int npStop);

    // SDLT Specify the latch function of the SD input. (0: OFF. 1: ON.)
    //sd_latch=0, do not latch.(Default)
    //sd_latch=1, latch.
    //Main Local Axis Only
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetSdLatch(int nCon, int nAxis, int nLatch);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetSdLatch(int nCon, int nAxis, ref int npLatch);

    //Decelerates (deceleration stop) by turning ON the input
    ////Connected to DI[0]
    //enable=0, Disabled (Default)
    //enable=1, Enabled
    //Main Local Axis Only
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetSdEnable(int nCon, int nAxis, int nEnable);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetSdEnable(int nCon, int nAxis, ref int npEnable);

    //target=0, PA/PB.
    //target=1, EA/EB/EZ.
    //enable=0.
    //enable=1.
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetFilterABEnable(int nCon, int nAxis, int nTarget, int nEnable);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetFilterABEnable(int nCon, int nAxis, int nTarget, ref int npEnable);

    //target=0, PA/PB.
    //target=1, EA/EB/EZ.
    //0000 : 40[ns]    0001 : 60[ns]    0010 : 80[ns]    0010 : 100[ns]
    //0011 : 120[ns]   0100 : 140[ns]   0101 : 160[ns]   0110 : 180[ns]
    //0111 : 200[ns]   1000 : 220[ns]   1001 : 240[ns]   1010 : 260[ns]
    //1100 : 280[ns]   1101 : 300[ns]   1110 : 320[ns]   1111 : 340[ns]
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetFilterABTime(int nCon, int nAxis, int nTarget, int nTime);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetFilterABTime(int nCon, int nAxis, int nTarget, ref int npTime);

    //nCount=0 Command pulse(Default)
    //nCount=1 External Feedback
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCtrSetCount(int nCon, int nAxis, int nCount);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCtrGetCount(int nCon, int nAxis, ref int npCount);

    //Command pulse signal output mode
    //0 OUT/DIR OUT Falling edge, DIR+ is high level
    //1 OUT/DIR OUT Rising edge,  DIR+ is high level
    //2 OUT/DIR OUT Falling edge, DIR+ is low level
    //3 OUT/DIR OUT Rising edge,  DIR+ is low level
    //4 CW/CCW Falling edge(Default)
    //5 CW/CCW Rising edge
    //6 CW/CCW Falling edge Inverse
    //7 CW/CCW Rising  edge Inverse
    //8 Two Phase Mode Pulse Phase lead than Dir
    //9 Two Phase Mode Dir   Phase lead than Pulse
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetPulseType(int nCon, int nAxis, int nType);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetPulseType(int nCon, int nAxis, ref int npType);

    //Encoder pulse input signal mode
    //0x00 1X A/B
    //0x01 2X A/B
    //0x02 4X A/B(Default)
    //0x03 CW/CCW
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetEncType(int nCon, int nAxis, int nType);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetEncType(int nCon, int nAxis, ref int npType);

    //Feedback counter UP / DOWN direction is opposite
    //0 normal counting(Default)
    //1 reverse counting
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetEncDir(int nCon, int nAxis, int nDir);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetEncDir(int nCon, int nAxis, ref int npDir);

    //0 Command pulse(Default) 
    //1 External Feedback   
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetEncCount(int nCon, int nAxis, int nCount);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetEncCount(int nCon, int nAxis, ref int npCount);

    //Motion setting the Velocity limit
    //0 < dVel <= 6553500 ) [pps]  
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetMaxVel(int nCon, int nAxis, double dVel);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetMaxVel(int nCon, int nAxis, ref double dpVel);

    //Set the jOG start velocity
    //0 <= dVel <= 6553500 ) [pps] 
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetInitJogVel(int nCon, int nAxis, double dVel);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetInitJogVel(int nCon, int nAxis, ref double dpVel);

    //Set the POS start velocity
    //0 <= dVel <= 6553500 ) [pps] 
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetInitVel(int nCon, int nAxis, double dVel);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetInitVel(int nCon, int nAxis, ref double dpVel);

    //Jog Motion transfer Velocity setting standards
    //nType = 0 Constant
    //nType = 1 T-Curve
    //nType = 2 S-Curve
    //0 <= dVel <= 6553500 [pps]
    //0 <= Tacc < 60000  [ms]
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetJogVelProf(int nCon, int nAxis, int nProfileType, double dVel, double dTacc);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetJogVelProf(int nCon, int nAxis, ref int npProfileType, ref double dpVel, ref double dpTacc);

    //Motion transfer Velocity setting standards
    //nType = 0 Constant
    //nType = 1 T-Curve
    //nType = 2 S-Curve
    //0 <= dVel <= 6553500 [pps]
    //0 <= Tacc < 60000  [ms]
    //0 <= Tdec < 60000  [ms]
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetVelProf(int nCon, int nAxis, int nProfileType, double dVel, double dTacc, double dTdec);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetVelProf(int nCon, int nAxis, ref int npProfileType, ref double dpVel, ref double dpTacc, ref double dpTdec);

    //Set the deceleration start point detection method
    //nType = 0 AutoDetect
    //nType = 1 ManulDetect
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetDecelType(int nCon, int nAxis, int nType);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetDecelType(int nCon, int nAxis, ref int npType);

    //The ramping down point is the position where deceleration starts. 
    //The data is stored as pulse count, and it cause the axis start to decelerate when remaining pulse count reach the data.
    //-8388608 <= dPul <= 8388607
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetRemainPul(int nCon, int nAxis, double dPulse);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetRemainPul(int nCon, int nAxis, ref double dpPulse);

    //nType= 0 FH AutoDetect.
    //nType= 1 FH ManulDetect
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetCorrVelType(int nCon, int nAxisNo, int nType);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetCorrVelType(int nCon, int nAxisNo, ref int npType);

    //nType= 1 FH ManulDetect  설정시 사용
    // 1 <= nRatio <= 100
    // nRatio = 78 (Default)
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetCorrVelRatio(int nCon, int nAxisNo, int nRatio);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetCorrVelRatio(int nCon, int nAxisNo, ref int npRatio);

    //+el.-el.sd.org. alm.inp
    //+el.-el.sd.org. alm.inp
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetFilterEnable(int nCon, int nAxis, int nEnable);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetFilterEnable(int nCon, int nAxis, ref int npEnable);

    //====================== HOME-RETURN FUNCTIONS ===========================================================
    //nResetPos=0, Not Used
    //nResetPos=1, Command = 0, Actual = 0
    //nResetPos=2, Actual = Command 
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeSetResetPos(int nCon, int nAxis, int nResetPos);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeGetResetPos(int nCon, int nAxis, ref int npResetPos);

    //Automatically outputs an CRC signal when the axis is stopped immediately by a ORG input signal. However, the CRC signal is not output when a
    //deceleration stop occurs on the axis. 
    //Even if the EL signal is specified for a normal stop, by setting MOD = "010X000" (feed to the EL position) in the RMD register, 
    //the CRC signal is output if an immediate stop occurs
    //crc_enable=0
    //crc_enable=1
    //Slave Motion Module Only
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeSetCrcEnable(int nCon, int nAxis, int nEnable);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeGetCrcEnable(int nCon, int nAxis, ref int npEnable);

    //Home search mode setting one axis
    //TYPE=0 ORG ON -> Slow down -> Stop 
    //TYPE=1 ORG ON -> Stop -> Go back(Rev Spd) -> ORG OFF -> Go forward(Rev Spd) -> ORG ON -> Stop(Default)
    //TYPE=2 ORG ON -> Slow down(Low Spd) -> Stop on EZ signal
    //TYPE=3 ORG ON -> EZ signal -> Slow down -> Stop
    //TYPE=4 ORG ON -> Stop -> Go back(Rev Spd) -> ORG OFF -> Stop on EZ signal
    //TYPE=5 ORG ON -> Stop -> Go back(High Spd) -> ORG OFF -> EZ signal -> Slow down -> Stop
    //TYPE=6 EL ON -> Stop -> Go back(Rev Spd) -> EL OFF -> Stop
    //TYPE=7 EL ON -> Stop -> Go back(Rev Spd) -> EL OFF -> Stop on EZ signal
    //TYPE=8 EL ON -> Stop -> Go back(High Spd) -> EL OFF -> Stop on EZ signal
    //TYPE=9 ORG ON -> Slow down -> Stop -> Go back -> Stop at beginning edge of ORG
    //TYPE=10 ORG ON -> EZ signal -> Slow down -> Stop -> Go back -> Stop at beginning edge of EZ;
    //TYPE=11 ORG ON -> Slow down -> Stop -> Go back (High Spd) -> ORG OFF -> EZ signal -> Slow down -> Stop -> Go forward(High Spd) -> Stop at beginning edge of EZ
    //TYPE=12 EL ON -> Stop -> Go back (High Spd) -> EL OFF -> EZ signal -> Slow down -> Stop -> Go forward(High Spd) -> Stop at beginning edge of EZ
    //TYPE=13 EZ signal -> Slow down -> Stop
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeSetType(int nCon, int nAxis, int nType);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeGetType(int nCon, int nAxis, ref int npType);

    //Home search direction of one axis
    //home_dir = 0, CW direction (Default)
    //home_dir = 1, CCW direction
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeSetDir(int nCon, int nAxis, int nDir);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeGetDir(int nCon, int nAxis, ref int npDir);

    //The origin of the origin of the behavior to escape from the distance sensor
    //pps ( -134217728 ~ 134217727 )
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeSetEscapePul(int nCon, int nAxis, double dEscape);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeGetEscapePul(int nCon, int nAxis, ref double dpEscape);

    //EZ Count
    //nEzCount(1 ~ 16)
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeSetEzCount(int nCon, int nAxis, int nEzCnt);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeGetEzCount(int nCon, int nAxis, ref int npEzCnt);

    //Driving home from the relative position of one axis to complete the search
    //pps ( -134217728 ~ 134217727 )
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeSetShiftDist(int nCon, int nAxis, double dShift);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeGetShiftDist(int nCon, int nAxis, ref double dpShift);

    //pps ( 1 ~ 6553500 )
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeSetInitVel(int nCon, int nAxis, double dVel);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeGetInitVel(int nCon, int nAxis, ref double dpVel);

    //Home search drive Vel setting one axis
    //nType=0 Constant
    //nType=1 T-Curve (Default)
    //nType=2 S-Curve
    //dVel    pps ( 1 ~ 6553500 )
    //dRevVel pps ( 1 ~ 6553500 )
    //0 <= Tacc < 60000  [ms]
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeSetVelProf(int nCon, int nAxis, int nProfileType, double dVel, double dRevVel, double dTacc);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeGetVelProf(int nCon, int nAxis, ref int npProfileType, ref double dpVel, ref double dpRevVel, ref double dpTacc);

    //One axis driving home search
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeMove(int nCon, int nAxis);

    //Multi axis driving home search
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiMxHomeMove(int nCon, int nNAxis, int[] naAxis);

    //Home search check one axis driving
    //0 stop
    //1 Home search driving
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeCheckDone(int nCon, int nAxis, ref int npDone);

    //Home search has been completed successfully one axis
    //0 Home search incomplete one axis
    //1 Home search completed one axis
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeSetStatus(int nCon, int nAxis, int nStatus);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxHomeGetStatus(int nCon, int nAxis, ref int npStatus);

    //======================  Velocity mode And Single Axis Position Motion Configure  =======================

    //Driving one axis continuous operation
    //PMI_DIR_P                      0  //Positive Direction
    //PMI_DIR_N                      1  //Negative Direction
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxJogMove(int nCon, int nAxis, int nDir);

    //One axis transported to a specified location
    //nAbsMode = 0 Driving the relative coordinates
    //nAbsMode = 1 Driving the absolute coordinate
    //-134217728 <= pos <= 134217727
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxPosMove(int nCon, int nAxis, int nAbsMode, double dPos);

    //nDone = 0 stop
    //nDone = 1 driving
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxCheckDone(int nCon, int nAxis, ref int npDone);

    //One axis deceleration stop
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxStop(int nCon, int nAxis);

    //One axis emergency stop
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxEStop(int nCon, int nAxis);

    //======================  Velocity mode And Multi Axis Point to Point Motion Configure  ==================

    //Driving multi axis continuous operation
    //PMI_DIR_P                      0  //Positive Direction
    //PMI_DIR_N                      1  //Negative Direction
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiMxJogMove(int nCon, int nNAxis, int[] naAxis, int[] naDir);

    //Multi axis transported to a specified location
    //0 Driving the relative coordinates
    //1 Driving the absolute coordinate
    //-134217728 <= pos <= 134217727
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiMxPosMove(int nCon, int nNAxis, int nAbsMode, int[] naAxis, double[] daDist);

    //motion check multi axis driving
    //0 stop
    //1 driving
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiMxCheckDone(int nCon, int nNAxis, int[] naAxis, ref int npDone);

    //Multi axis deceleration stop
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiMxStop(int nCon, int nNAxis, int[] naAxis);

    //Multi axis emergency stop
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiMxEStop(int nCon, int nNAxis, int[] naAxis);

    //====================== Motion I/O Monitoring FUNCTIONS =================================================

    //BIT0 EMG pin input
    //BIT1 ALM Alarm Signal
    //BIT2 +EL Positive Limit Switch
    //BIT3 -EL Negative Limit Switch
    //BIT4 ORG Origin Switch
    //BIT5 DIR DIR output( 0 : +방향 , 1 : -방향)
    //BIT6 Home Success
    //BIT7 PCS PCS signal input
    //BIT8 CRC CRC pin output
    //BIT9 EZ Index signal
    //BIT10 CLR 입력 신호 상태
    //BIT11 Latch Latch signal input
    //BIT12 SD Slow Down signal input
    //BIT13 INP In-Position signal input
    //BIT14 SVON Servo-ON output status
    //BIT15 ServoAlarmReset output status
    //BIT16 STA signal input
    //BIT17 STP signal input
    //BIT18 SYNC Pos Error signal input
    //BIT19 GANT Pos Erorr signal input
    //BIT20 DRV	 구동중
    //BIT21 CMP  CMP 동작중
    //BIT22 SYNC  SYNC 동작중
    //BIT23 GANT  GANT 동작중
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetMechanical(int nCon, int nAxis, ref uint npMechanical);

    //BIT0 DRV_STOP:   1;	모션 구동 중
    //BIT1 WAIT_DR:    1;	DR 입력 신호 기다림
    //BIT2 WAIT_STA:   1;	STA 입력 신호 기다림
    //BIT3 WAIT_INSYNC:1;	내부 동기 신호 기다림
    //BIT4 WAIT_OTHER: 1;	타축 정지 신호 기다림
    //BIT5 WAIT_:   1;	ERC 출력 완료 기다림
    //BIT6 WAIT_DIR:   1;	방향 변화를 기다림
    //BIT7 BACKLASH:   1;	BACKLASH 상태
    //BIT8 WAIT_PE:    1;	PE 입력 신호 기다림
    //BIT9 IN_FA:      1;	FA 정속 동작 중 ( 홈 스페셜 속도 )
    //BIT10 IN_FL:     1;	FL 정속 동작 중
    //BIT11 IN_FUR:    1;	가속 중
    //BIT12 IN_FH:     1;	FH 정속 동작 중 
    //BIT13 IN_FDR:    1;	감속 중 
    //BIT14 WAIT_INP:  1;	INP 입력 신호 기다림
    //BIT15 IN_CMP:    1;	CMP 동작중
    //BIT16 WAIT_SYNC:  1;	SYNC 동작중
    //BIT17 WAIT_GANT: 1;	GANT 동작중
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetMotion(int nCon, int nAxis, ref uint npMotion);

    //BIT0 EMG Error
    //BIT1 ALM Alarm Signal Error
    //BIT2 +EL Positive Limit Switch Error
    //BIT3 -EL Negative Limit Switch Error
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetErrStatus(int nCon, int nAxis, ref uint npErrStatus);

    //current Vel in pps
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetCmdVel(int nCon, int nAxis, ref double dpVel);

    //Command position counter value
    //-134,217,728 <= <= 143,217,727
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetCmdPos(int nCon, int nAxis, double dPos);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetCmdPos(int nCon, int nAxis, ref double dpPos);

    //Feedback position counter value
    //-134,217,728 <= <= 143,217,727
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetActPos(int nCon, int nAxis, double dPos);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetActPos(int nCon, int nAxis, ref double dpPos);

    //Position error counter value
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetPosError(int nCon, int nAxis, double dPos);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetPosError(int nCon, int nAxis, ref double dpPos);

    //sync_mode=1, 내부 동기 시작 신호에의해 시작 
    //sync_mode=2, 지정축의 정지에 의해 시작
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetSyncType(int nCon, int nAxis, int nType);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetSyncType(int nCon, int nAxis, ref int npType);

    //다른 축 동기 구동 동기 신호
    //sync_condition=0 내부 동기 신호 출력 OFF
    //sync_condition=1 가속 개시 때 이송 
    //sync_condition=2 가속 종료 때 이송
    //sync_condition=3 감속 개시 때 이송
    //sync_condition=4 감속 종료 때 이송
    //sync_condition=5 -SL 신호가 검출 되었을 때 이송 시작
    //sync_condition=6 +SL 신호가 검출 되었을 때 이송 시작
    //sync_condition=7 범용 비교기기에 설정된 조건이 만족하면 이송 
    //sync_condition=8 TRG-CMP 조건이 만족되었을 때 이송을 시작합니다. 
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetSyncAction(int nCon, int nAxis, int nMaskAxes, int nContion);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetSyncAction(int nCon, int nAxis, ref int npMaskAxes, ref int npContion);

    //This function is select a auto speed change method to use when the comparator conditions are satisfied. 
    //By giving an tolerance value
    //Counter = 0 , Command counter
    //Counter = 1 , Feedback counter
    //Counter = 2 , Error Counter 
    //Counter = 3 , General Counter
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetCmpModifySource(int nCon, int nAxis, int nCounter);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetCmpModifySource(int nCon, int nAxis, ref int npCounter);

    //Method =0, 조건 성립 하지 않음
    //Method =1, Counter 방향과 무관
    //Method =2, Counter Up 중
    //Method =3, Counter Down 중
    //Action =0, 사용하지 않음
    //Action =1, Immediately stop
    //Action =2, slow down then stop
    //Action =3, 속도 변경
    // -134217728 < dPos < 134217727 [pps]
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetCmpModifyAction(int nCon, int nAxis, int nMethod, int nAction, double dPos);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetCmpModifyAction(int nCon, int nAxis, ref int npMethod, ref int npAction, ref double dpPos);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxSetCmpModifyVel(int nCon, int nAxis, double dVel);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxGetCmpModifyVel(int nCon, int nAxis, ref double dpVel);

    //====================== Overriding FUNCTIONS ============================================================

    //new target position -134,217,728 <= new pos <= 134,217,727
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxModifyPos(int nCon, int nAxis, double dPos);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiMxModifyPos(int nCon, int nNAxis, int[] naAxes, double[] daPos);

    //new Vel in pps 1 ~ 6553500
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxModifyVel(int nCon, int nAxis, double dOvr);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiMxModifyVel(int nCon, int nNAxis, int[] naAxes, double[] daOvr);

    //new Vel in pps 1 ~ 6553500
    //0 <= Tacc < 60000  [ms]
    //0 <= Tdec < 60000  [ms]
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiAxModifyVelProf(int nCon, int nAxis, double dVel, double dTacc, double dTdec);

    //====================== Coordinat Motion Control ========================================================

    //nCS = 0,1,2,3
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCsSetAxis(int nCon, int nCs, int nNAxis, int[] naAxis);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCsSetInitVel(int nCon, int nCs, double dVel);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCsGetInitVel(int nCon, int nCs, ref double dpVel);

    //Op_type = 0 vector vel, 
    //Op_type = 1 long axis vel, 
    //nType=0 Constant
    //nType=1 T-Curve (Default)
    //nType=2 S-Curve
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCsSetVelProf(int nCon, int nCs, int nOpType, int nProfileType, double dVel, double dTacc, double dTdec);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCsGetVelProf(int nCon, int nCs, int nOpType, ref int npProfileType, ref double dpVel, ref double dpTacc, ref double dpTdec);

    //Line Coordinate Motion 
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCsLinMove(int nCon, int nCs, int nAbsMode, double[] daPos);

    //End Point Circular Coordinate Motion 
    //0 : CW
    //1 : CCW
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCsArcPMove(int nCon, int nCs, int nAbsMode, double[] daCent, double[] daPos, int nDir);

    //Angle Circular Coordinate Motion 
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCsArcAMove(int nCon, int nCs, int nAbsMode, double[] daCent, double dAngle);

    //-- Helical Motion -------------------
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCsHelMove(int nCon, int nHelId, double dCenX, double dCenY, double dPosX, double dPosY, double dPosZ, int nDir);

    //motion check Coordinate axis driving
    //0 stop
    //1 driving
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCsCheckDone(int nCon, int nCs, ref int npDone);

    //Multi axis deceleration stop
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCsStop(int nCon, int nCs);

    //Multi axis emergency stop
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCsEStop(int nCon, int nCs);


    //====================== Continuous Motion ========================================================//
    //연속 보간 구동을 위해 저장된 내부 Queue를 모두 삭제하는 함수이다.
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCsContClearQueue(int nCon);
    //지정된 좌표계에 연속보간에서 수행할 작업들의 등록을 시작한다
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCsContBeginQueue(int nCon);
    //지정된 좌표계에서 연속보간을 수행할 작업들의 등록을 종료한다
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCsContEndQueue(int nCon);
    //저장된 내부 연속 보간 Queue의 구동을 시작하는 함수이다
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCsContMove(int nCon);
    //저장된 내부 연속 보간 Queue의 구동을 정지하는 함수이다
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCsContStop(int nCon);
    //연속 보간 구동 중 현재 구동중인 연속 보간 인덱스 번호를 확인하는 함수이다
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCsContGetCurIndex(int nCon, int nLsi, ref int npIndex);
    //====================== Position Compare FUNCTIONS ===========================================//
    //trg_logic=0, active LOW.
    //trg_logic=1, active HIGH.
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCmpSetLevel(int nCon, int nTrg, int nLevel);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCmpGetLevel(int nCon, int nTrg, ref int npLevel);

    //cmp =0, Compare[0]
    //cmp =1, Compare[1]
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCmpSetAxis(int nCon, int nCmp, int nAxis);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCmpGetAxis(int nCon, int nCmp, ref int npAxis);

    //position 0 <= pule <= 134,217,727
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCmpSetHoldTime(int nCon, int nCmp, int nPulse);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCmpGetHoldTime(int nCon, int nCmp, ref int npPulse);

    //One 포인트 트리거 출력 설정
    //cmp_method =0, CmpValue=Counter (+Dir)
    //cmp_method =1, CmpValue=Counter (-Dir)
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCmpSetSinglePo(int nCon, int nCmp, int nMethod, double dPos);

    //범위 지정 트리거 출력 설정
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCmpSetRangePos(int nCon, int nCmp, int nMethod, double dNPos, double dPPos);

    //등간격 트리거 출력 설정
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCmpSetMultPos(int nCon, int nCmp, int nMethod, int nNum, double dSPos, double dDist);

    //비 등간격 트리거 출력 설정( 사용자가 테이블을 배열 값 지정 )
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCmpSetPosTable(int nCon, int nCmp, int nMethod, int nNum, double[] daPos);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCmpBegin(int nCon, int nCmp);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCmpEnd(int nCon, int nCmp);

    //현재 트리거 출력 횟수 및 출력 위치 확인
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCmpGetPos(int nCon, int nCmp, ref int npNum, ref double dpPos);
    //====================== Master/Slave Motion Control =========================================//

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiSyncSetMaster(int nCon, int nMAxis);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiSyncGetMaster(int nCon, ref int nMAxis);

    //nSAxis = Slave Axis
    //mode=0, motor not stops(Default)
    //mode=1, motor immediately stops
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiSyncSetAction(int nCon, int nSAxis, int nAction);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiSyncGetAction(int nCon, int nSAxis, ref int npAction);

    //오차 범위 지정
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiSyncSetPosErrorLimit(int nCon, int nSAxis, double dLimit);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiSyncGetPosErrorLimit(int nCon, int nSAxis, ref double dpLimit);

    //Master axis position deviation between the Slave axis
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiSyncGetPosError(int nCon, int nSAxis, ref double dpError, ref double dpMaxError);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiSyncBegin(int nCon, int nSAxis);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiSyncEnd(int nCon, int nSAxis);

    //====================== Gantry Motion Control =========================================//

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGantSetMaster(int nCon, int nId, int nMAxis);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGantGetMaster(int nCon, int nId, ref int npMAxis);

    //mode=0, motor not stops(Default)
    //mode=1, motor immediately stops
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGantSetAction(int nCon, int nId, int nSAxis, int nAction);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGantGetAction(int nCon, int nId, int nSAxis, ref int npAction);

    //오차 범위 지정
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGantSetPosErrorLimit(int nCon, int nId, int nSAxis, double dLimit);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGantGetPosErrorLimit(int nCon, int nId, int nSAxis, ref double dpLimit);

    //Master axis position deviation between the Slave axis
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGantGetPosError(int nCon, int nId, int nSAxis, ref double dpError, ref double dpMaxError);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGantBegin(int nCon, int nId, int nSAxis);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGantEnd(int nCon, int nId, int nSAxis);

    //====================== Manual Pulsar FUNCTIONS ==============================================//
    //PA/PB(MPG) input signal mode
    //0x00 1X A/B
    //0x01 2X A/B
    //0x02 4X A/B
    //0x03 CW/CCW(Default)
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiMpgSetInType(int nCon, int nAxis, int nType);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiMpgGetInType(int nCon, int nAxis, ref int npType);

    //Reverse the moving direction from pulse direction
    //Inverse =0, no inverse
    //Inverse =1, Reverse moving direction
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiMpgSetDir(int nCon, int nAxis, int nDir);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiMpgGetDir(int nCon, int nAxis, ref int npDir);

    //Set manual pulser ratio for actual output pulse rate. The formula for
    //pulser output rate is Output Pulse Speed=(PA_PB Velocity) * 4 * (PMG+1)*PDV/2048
    //The PMG=1~32 Multi Factor
    //The PDV=1~2048 Divide Factor
    //The Output Pulse Velocity=(PA_PB Velocity) * 4 * (PMG+1)*PDV/2048
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiMpgSetGain(int nCon, int nAxis, int nMultiFactor, int nDivFactor);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiMpgGetGain(int nCon, int nAxis, ref int npMultiFactor, ref int npDivFactor);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiMpgBegin(int nCon, int nAxis);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiMpgEnd(int nCon, int nAxis);


    //====================== DIGITAL I/O FUNCTIONS ===========================================================

    //통신 Digital In/Out FUNCTIONS
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiDiGetData(int nCon, int nStNo, ref uint unpData);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiDiGetBit(int nCon, int nStNo, int nBit, ref uint unpData);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiDoSetData(int nCon, int nStNo, uint unData);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiDoGetData(int nCon, int nStNo, ref uint unpData);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiDoSetBit(int nCon, int nStNo, int nBit, uint unData);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiDoGetBit(int nCon, int nStNo, int nBit, ref uint unpData);

    //====================== DEBUG-LOGGING FUNCTIONS =========================================================

    //로그 파일 이름 지정
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiDLogSetFile(string szFilename);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiDLogGetFile(ref string spzFilename);

    // 로그 레벨 설정
    // 0 : Not Used
    // 1 : Error
    // 2 : Command Functions
    // 3 : 2 + Digital Out
    // 4 : 3 + Digital Input
    // 5 : All Functions
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiDLogSetLevel(int nLevel);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiDLogGetLevel(ref int npLevel);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiDLogSetEnable(int nEnable);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiDLogGetEnable(ref int npEnable);

    //====================== GENERAL FUNCTIONS ===============================================================

    //모션 보드에 설치된 전체 축 개수
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGnGetAxesNumAll(int nCon, ref int npNAxesNum);

    //스테이션 별 축 개수
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGnGetAxesNumSlave(int nCon, int nStNo, ref int npNAxesNum);

    //스테이션 별 맵핑 축 범위 확인
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGnGetSlaveAxisRange(int nCon, int nStNo, ref int npInitAxis, ref int npEndAxis);

    //모델명 읽어오기
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiConGetModel(int nCon, ref int npModel);

    //F/W 버전 읽어오기
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiConGetFwVersion(int nCon, ref int npVer);

    //H/W 버전 읽어오기
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiConGetHwVersion(int nCon, ref int npVer);

    //dll 버전 읽어오기
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiConGetMApiVersion(int nCon, ref int npVer);

    //보드 LED ON/OFF
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiConSetCheckOn(int nCon, int nOn);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiConGetCheckOn(int nCon, ref int npOn);

    //모션 보드에 설치된 전체 디지털 범용 I/O 개수
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGnGetDioNum(int nCon, ref int npNDiChNum, ref int npNDoChNum);

    //스테이션 별 디지털 범용 I/O 개수
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGetSlaveDioNum(int nCon, int nStNo, ref int npDiNum, ref int npDoNum);

    // 전체 통신 에러 발생 횟수
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGetCommErrNum(int nCon, ref int npErrNum);

    // 전체 통신 에러 발생 횟수 0으로 클리어
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCommErrNumClear(int nCon);

    // 각 스테이션 별 에러 발생 플래그
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGetCyclicErrFlag(int nCon, int nStNo, ref int npFlag);

    // 각 스테이션 별 에러 발생 플래그 해제
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCyclicErrFlagClear(int nCon, int nStNo);

    // 전체 통신 에러 발생 플래그
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGetCyclicErrFlagAll(int nCon, ref uint unpHighFlag, ref uint unpLowFlag);

    // 전체 통신 에러 발생 플래그 해제
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiCyclicErrFlagClearAll(int nCon);

    // 사이클릭 통신 에러 상태
    // 1 || 0  비트
    // 0    0  통신 종료
    // 0    1  사이클릭 통신 중
    // 1    0  사이클릭 통신 종료. 에러 해제 안한 상태
    // 1    1  사이클릭 통신 중 에러 발생
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGetCyclicStatus(int nCon, ref uint unpStatus);

    // 사이클릭 통신 속도 확인. [us] 단위.
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGetCyclicSpeed(int nCon, ref int npTime);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGetSlaveTotal(int nCon, ref int npSlvNum);

    // 매핑된 축의 Station 번호와, Station에서 축 번호를 가져온다. 
    // 축 번호는 Station 번호 순으로 매핑된다.
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGnCheckAxesMap(int nCon, int nAxis, ref int npActStNo, ref int npActAxis);

    //디바이스 정보
    // 4 || 3 || 2 || 1 || 0  비트
    //           0    0    0  : 32점 출력 전용
    //           0    1    0  : 16점 출력 16점 입력 
    //           1    1    1  : 32점 입력 전용
    //      0            : I/O 전용
    //      1            : Motion 전용
    // 0            : 사용 안함
    // 1            : 사용
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGetSlaveInfo(int nCon, int nStNo, ref int npSlvInfo);

    // 1: 사이클릭 통신 에러 발생
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGetEIOE(int nCon, ref uint unpStatus);

    // 1: 사이클릭 통신 중
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGetSBSY(int nCon, ref uint unpStatus);

    //긴급 정지 신호 레벨 
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGnSetEmgLevel(int nCon, int nLevel);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGnGetEmgLevel(int nCon, ref int npLevel);

    //====================== ERROR HANDLING FUNCTIONS ========================================================

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiErrGetCode(int nCon, ref int nCode);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiErrGetString(int nCon, int nCode, ref string spzStr);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiErrAxGetCode(int nCon, int nAxis, ref int npCode);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiSyncGetAxes(int nCon, ref int nMAxisNo, ref int npSAxis);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiGantGetAxes(int nCon, int nId, ref int nMAxisNo, ref int npSAxisNo);

    [DllImport("nmiMNApi.dll")]
    public static extern int nmiConSetSysCommFlag(int nFlag);
    [DllImport("nmiMNApi.dll")]
    public static extern int nmiConGetSysCommFlag(ref int npFlag);

    // Device ID definition //
    public const int TMC_BB8MNP = 0xD8;
    public const int TMC_BB4MNP = 0xD4;
    public const int TMC_BB0MNP = 0xD0;

    public const int TMC_BA800P = 0xB8;
    public const int TMC_BA600P = 0xB6;
    public const int TMC_BA400P = 0xB4;
    public const int TMC_BA200P = 0xB2;

    public const int TMC_BB160P = 0xCF;
    public const int TMC_BB120P = 0xCC;

    public const int TMC_BB800P = 0xC8;
    public const int TMC_BB400P = 0xC4;

    public const int TMC_BB8MNFPX = 0x38;
    public const int TMC_BB4MNFPX = 0x34;
    public const int TMC_BB0MNFPX = 0x30;


    public const int TMC_BB8MNFP = 0x28;
    public const int TMC_BB4MNFP = 0x24;
    public const int TMC_BB0MNFP = 0x20;

    public const int TMC_BB800FP = 0x18;
    public const int TMC_BB400FP = 0x14;

    // PCIe Device ID definition //
    public const int TMC_BB8MNPE = 0xB8;
    public const int TMC_BB6MNPE = 0xB6;
    public const int TMC_BB4MNPE = 0xB4;
    public const int TMC_BB2MNPE = 0xB2;
    public const int TMC_BB0MNPE = 0xB0;

    public const int TMC_BB8MNPEX = 0xE8;
    public const int TMC_BB6MNPEX = 0xE6;
    public const int TMC_BB4MNPEX = 0xE4;
    public const int TMC_BB2MNPEX = 0xE2;
    public const int TMC_BB0MNPEX = 0xE0;

    public const int TMC_BB160PE = 0xFC;
    public const int TMC_BB120PE = 0xFA;
    public const int TMC_BB800PE = 0xF8;
    public const int TMC_BB400PE = 0xF4;
    public const int TMC_BB200PE = 0xF2;

    // Definition of maximum number of things //

    //Device Max
    public const int TMC_MAX_MOT_DEV = 8;  // Maximum number of Motion Devices in one PC
    public const int TMC_MAX_MOT_AXES = 8;  // Maximum number of motion axes


    public const int TMC_MAX_DI = 48; // Maximum number of D/I channels
    public const int TMC_MAX_DO = 48; // Maximum number of D/O channels

    public const int TMC_MAX_STR = 256; //Maximum String Length

    // RING Max
    public const int TMC_MAX_RING_DEC = 2; // Maximum number of Ring in one Motion-Net		

    public const int TMC_MAX_SLAVE_DEC = 64; // Maximum number of Slave Device in one Motion-Net        

    // Motion Chip Registers //
    public enum MP_REG
    {
        MSTS = 0, RMV, PRMV, RFL, PRFL, RFH, PRFH, RUR, PRUR, RDR, PRDR, RMG, PRMG, RDP, PRDP,
        RMD = 15, PRMD, RIP, PRIP, RUS, PRUS, RDS, PRDS, RFA, RENV1, RENV2, RENV3, RENV4, RENV5, RENV6, RENV7,
        RCUN1 = 31, RCUN2, RCUN3, RCUN4, RCMP1, RCMP2, RCMP3, RCMP4, RCMP5, PRCP5, RIRQ, RLTC1, RLTC2, RLTC3, RLTC4,
        RSTS = 46, REST, RIST, RPLS, RSPD, RPSDC, RCI, RIPS, RCIC,
        RFCUN = 55, RFSER, RFSMR, RFGER0, RFGMR0, RFGER1, RFGMR1, RFGER2, RFGMR2, RFGER3, RFGMR3
    };

    public const int emDIO = 0;
    public const int emMOT = 1;

    // Axis index definition //
    public const int emAX0 = 0;
    public const int emAX1 = 1;
    public const int emAX2 = 2;
    public const int emAX3 = 3;
    public const int emAX4 = 4;
    public const int emAX5 = 5;
    public const int emAX6 = 6;
    public const int emAX7 = 7;
    public const int emAX8 = 8;
    public const int emAX9 = 9;
    public const int emAXA = 10;
    public const int emAXB = 11;
    public const int emAXC = 12;
    public const int emAXD = 13;
    public const int emAXE = 14;
    public const int emAXF = 15;

    // Definition for axes mask  //
    public const int emAX0_MASK = 0x00000001;
    public const int emAX1_MASK = 0x00000002;
    public const int emAX2_MASK = 0x00000004;
    public const int emAX3_MASK = 0x00000008;
    public const int emAX4_MASK = 0x00000010;
    public const int emAX5_MASK = 0x00000020;
    public const int emAX6_MASK = 0x00000040;
    public const int emAX7_MASK = 0x00000080;
    public const int emAX8_MASK = 0x00000100;
    public const int emAX9_MASK = 0x00000200;
    public const int emAXA_MASK = 0x00000400;
    public const int emAXB_MASK = 0x00000800;
    public const int emAXC_MASK = 0x00001000;
    public const int emAXD_MASK = 0x00002000;
    public const int emAXE_MASK = 0x00004000;
    public const int emAXF_MASK = 0x00008000;

    // Definition for axes mask  //
    public const int emGAX0_BIT = 0x00000000;
    public const int emGAX1_BIT = 0x00000001;
    public const int emGAX2_BIT = 0x00000002;
    public const int emGAX3_BIT = 0x00000003;
    public const int emGAX4_BIT = 0x00000004;
    public const int emGAX5_BIT = 0x00000005;
    public const int emGAX6_BIT = 0x00000006;
    public const int emGAX7_BIT = 0x00000007;
    public const int emGMPG_BIT = 0x00000008;
    public const int emGPAB_BIT = 0x00000009;

    public const int emBIT_OFF = 0;
    public const int emBIT_ON = 1;

    public const int emOFF = 0;
    public const int emON = 1;

    // Boolean type definition //
    public const int emFALSE = 0;
    public const int emTRUE = 1;

    // Used type definition //
    public const int emNOTUSED = 0;
    public const int emUSED = 1;

    public const int emDISABLED = 0;
    public const int emENABLED = 1;


    // Used type definition //
    public const int emLOW = 0;
    public const int emHIGH = 1;

    // Used type definition //
    public const int emLOGIC_A = 0;
    public const int emLOGIC_B = 1;

    // motion type definition 
    public const int emSTAND = 0; /*steady*/
    public const int emRUNNING = 1; /*running*/


    // stop type definition //
    public const int emESTOP = 0;
    public const int emSSTOP = 1;
    public const int emSTOP = 1;

    //Operation direction 
    public const int emDIR_P = 0; /*(+)Dir*/
    public const int emDIR_N = 1; /*(-)Dir*/


    // speed profile type definition //
    public const int emPROF_C = 0; //Constant Speed Profile
    public const int emPROF_T = 1; //Trapezoidal Speed Profile
    public const int emPROF_S = 2; //S-Curve Speed Profile
    public const int emPROF_N = 3; //Curve Speed Profile

    // speed profile type definition 
    public const int emCONST = 0;
    public const int emTCURVE = 1;
    public const int emSCURVE = 2;
    public const int emNCURVE = 3;

    public const int emINC = 0; /*Relative*/
    public const int emABS = 1; /*Absolute*/

    // Arc operation direction //
    public const int emCW = 0; //Clockwise Direction         ( Angle Decreases  < 0)
    public const int emCCW = 1; //Counter Clockwise Direction ( Angle Increases  > 0)

    public const int emOPEN_LOOP = 0; //OPEN CLOSE LOOP
    public const int emSEMI_LOOP = 1; //SEMI CLOSE LOOP
    public const int emFULL_LOOP = 2; //FULL CLOSE LOOP(추후 예약)

    // Bit order of pmiAxGetMechanical() return value  //
    public const int emMEC_S_EMG = 0x000000001; // EMG 입력 신호 상태
    public const int emMEC_S_ALM = 0x000000002; // 알람 입력 신호 상태
    public const int emMEC_S_ELP = 0x000000004; // POSITIVE 리미트 스위치 입력 신호 상태
    public const int emMEC_S_ELN = 0x000000008; // NEGATIVE 리미트 스위치 입력 신호 상태
    public const int emMEC_S_ORG = 0x000000010; // ORIGIN 스위치 입력 신호 상태
    public const int emMEC_S_DIR = 0x000000020; // 동작 방향 상태 ( 0 : +방향 , 1 : -방향) 
    public const int emMEC_S_OK = 0x000000040; // HOME_OK 입력 신호 상태
    public const int emMEC_S_PCS = 0x000000080; // PCS 입력 신호 상태
    public const int emMEC_S_CRC = 0x000000100; // CRC 출력 신호 상태
    public const int emMEC_S_EZ = 0x000000200; // EZ 입력 신호 상태
    public const int emMEC_S_CLR = 0x000000400; // CLR 입력 신호 상태
    public const int emMEC_S_LTC = 0x000000800; // LATCH 입력 신호 상태
    public const int emMEC_S_SD = 0x000001000; // SLOW DOWN 입력 신호 상태
    public const int emMEC_S_INP = 0x000002000; // IN-POSITION 입력 신호 상태
    public const int emMEC_S_SVON = 0x000004000; //SVON 신호 상태
    public const int emMEC_S_ARST = 0x000008000; //SERVO ALARM RESET 신호 상태
    public const int emMEC_S_STA = 0x000010000; // STA 입력 신호 상태
    public const int emMEC_S_STP = 0x000020000; // STP 입력 신호 상태
    public const int emMEC_S_ESYNC = 0x000040000; // SYNC 펀차 입력 신호 상태
    public const int emMEC_S_EGANT = 0x000080000; // GANTRY 편차 에러 입력 신호 상태
    public const int emMEC_S_DRV = 0x000100000; // 구동중
    public const int emMEC_S_CMP = 0x000200000; // 위치비교 사용중
    public const int emMEC_S_SYNC = 0x000400000; // SYNC 사용중
    public const int emMEC_S_GANT = 0x000800000; // GANTRY 사용중


    public const int emDRV_STOP = 0x00000001; // 모션 정지 중
    public const int emWAIT_DR = 0x00000002; // DR 입력 신호 기다림
    public const int emWAIT_STA = 0x00000004; // STA 입력 신호 기다림
    public const int emWAIT_INSYNC = 0x00000008; // 내부 동기 신호 기다림
    public const int emWAIT_OTHER = 0x00000010; // 타축 정지 신호 기다림
    public const int emWAIT_CRC = 0x00000020; // CRC 출력 완료 기다림
    public const int emWAIT_DIR = 0x00000040; // 방향 변화를 기다림
    public const int emBACKLASH = 0x00000080; // BACKLASH 상태
    public const int emWAIT_MPG = 0x00000100; // PA/PB 입력 신호 기다림
    public const int emIN_FA = 0x00000200; // FA 정속 동작 중 ( 홈 스페셜 속도 )
    public const int emIN_FL = 0x00000400; // FL 정속 동작 중
    public const int emIN_FUR = 0x00000800; // 가속 중
    public const int emIN_FH = 0x00001000; // FH 정속 동작 중 
    public const int emIN_FDR = 0x00002000; // 감속 중 
    public const int emWAIT_INP = 0x00004000; // INP 입력 신호 기다림

    // LEVEL type definition //     				
    public const int emLEVEL_LOW = 0;
    public const int emLEVEL_HIGH = 1;

    // stp stop type definition //  				
    public const int emSTP_NSTOP = 0;
    public const int emSTP_ESTOP = 1;
    public const int emSTP_SSTOP = 2;

    //soft limit action
    public const int emSOFT_NONE = 0;
    public const int emSOFT_ESTOP = 1;
    public const int emSOFT_SSTOP = 2;
    public const int emSOFT_CHVEL = 3;

    // remain pulse stop type definition //
    public const int emAUTO = 0;
    public const int emMANUAL = 1;

    public const int emSD_INIT = 0;
    public const int emSD_STOP = 1;
    public const int emSD_LATCH = 0;

    public const int emERR_NONE = 0; /*사용하지 않음*/
    public const int emERR_ESTOP = 1; /*급   정지*/
    public const int emERR_SSTOP = 2; /*감속 정지*/
    public const int emERR_CHGVEL = 3; /*속도 변경*/

    // Encoder input mode definition //
    public const int emEAB1X = 0x00;
    public const int emEAB2X = 0x01;
    public const int emEAB4X = 0x02;
    public const int emCWCCW = 0x03;


    //  PA/PB input mode definition //
    public const int emPAB1X = 0x00;
    public const int emPAB2X = 0x01;
    public const int emPAB4X = 0x02;
    public const int emPCWCCW = 0x03;

    // Command output mode definition //
    public const int emONE_LOW_HIGH_LOW = 0x00;
    public const int emONE_HIGH_HIGH_LOW = 0x01;
    public const int emONE_LOW_LOW_HIGH = 0x02;
    public const int emONE_HIGH_LOW_HIGH = 0x03;
    public const int emTWO_CW_CCW_LOW = 0x04;
    public const int emTWO_CW_CCW_HIGH = 0x05;
    public const int emTWO_CCW_CW_LOW = 0x06;
    public const int emTWO_CCW_CW_HIGH = 0x07;
    public const int emTWO_PHASE = 0x08;
    public const int emTWO_PHASE_RESERVE = 0x09;

    public const int emCOMM = 0;/*Command*/
    public const int emFEED = 1;/*Feedback*/

    public const int emEQ_PDIR = 0;//CmpData = CmpSrc_Value ( while counting up )
    public const int emEQ_NDIR = 1;// CmpData = CmpSrc_Value ( while counting down )

    // sta method definition //
    public const int emSTA_SOFTWARE = 0;/*Software */
    public const int emSTA_HARDWARE = 1;/* Hardware*/

    // sta action definition //
    public const int emACT_LEVEL = 0;/* Level Trigger */
    public const int emACT_FALL = 1;/* Edge Trigger*/

    // Compare Type //
    public const int emCMP_IDX0 = 0;/*compare[0]*/
    public const int emCMP_IDX1 = 1;/*compare[1]*/
    public const int emCMP_IDX2 = 2;/*compare[2]*/
    public const int emCMP_IDX3 = 3;/*compare[3]*/

    // Gantry Type //
    public const int emGANT_IDX0 = 0;/*Gantry[0]*/
    public const int emGANT_IDX1 = 1;/*Gantry[1]*/
    public const int emGANT_IDX2 = 2;/*Gantry[2]*/
    public const int emGANT_IDX3 = 3;/*Gantry[3]*/

    // motion type definition //
    public const int emFORWARD = 0;/*forward*/
    public const int emRESERVE = 1;/*reserved*/

    // Action when general comparator met the condition //
    public const int emEVT_ONLY = 0;// 인터럽트만 발생
    public const int emEVT_ESTOP = 1;// 인터럽트 및 급 정지
    public const int emEVT_STOP = 2;// 인터럽트 및 감속후 정지
    public const int emEVT_SPDCHG = 3;// 인터럽트 및 속도변경

    // Backlash/Slip correction mode //
    public const int emCORR_DIS = 0;// Disable correction
    public const int emCORR_BACK = 1;// Backlash correction mode
    public const int emCORR_SLIP = 2;// Slip correction mode

    //position trigger output level
    public const int emRISING = 0;
    public const int emFALLING = 1;

    // Interrupt Handler Type //
    public const int emIHT_MESSAGE = 0;
    public const int emIHT_CALLBACK = 1;
    public const int emIHT_EVENT = 2;

    // SetFilterAB의 대상 //

    public const int emPULSAR_AB = 0;
    public const int emENC_AB = 1;

    public const int emHOME_POS_RST0 = 0;// ORG(/EL/EZ) 신호가 발생할 때 COMMAND & FEEDBACK 위치를 0으로 클리어한다.
    public const int emHOME_POS_RST1 = 1;// 원점복귀를 모두 완료하고 나서 COMMAND & FEEDBACK 위치를 모두 0으로 클리어한다.
    public const int emHOME_POS_RST2 = 2;// 원점복귀를 모두 완료하고 나서 FEEDBACK 위치는 그대로 두고 COMMAND 위치를 FEEDBACK 위치에 일치시킨다.

    public const int emHOME_NG = 0;  	// 원점복귀를 정상적으로 완료하지 않음
    public const int emHOME_OK = 1;	// 원점복귀를 정상적으로 완료함.

    // Sync mode //
    public const int emSYNC_DISABLE = 0;
    public const int emSYNC_INT_SYNC = 1;
    public const int emSYNC_OTHER_STOP = 2;

    // Internal sync. conditions //
    public const int emISYNC_ACC_STA = 1;// 0: at start of acceleration
    public const int emISYNC_ACC_END = 2;// 1: at end of acceleration
    public const int emISYNC_DEC_STA = 3;// 2: at start of deceleration
    public const int emISYNC_DEC_END = 4;// 3: at end of deceleration
    public const int emISYNC_SLN = 5;// 4: when (-)software limit met
    public const int emISYNC_SLP = 6;// 5: when (+)software limit met
    public const int emISYNC_GCMP = 7;// 6: when General Comparator condition is satisfied
    public const int emISYNC_TCMP = 8;// 7: when Trigger Comparator condition is satisfied

    //Coordinate Systems
    public const int emMAX_CS = 4;//Maximum Number of Coordinate Systems

    //Coordinate System No.
    public const int emCS0 = 0;
    public const int emCS1 = 1;
    public const int emCS2 = 2;
    public const int emCS3 = 3;

    //Coordinate System No.
    public const int emHEL0 = 0;
    public const int emHEL1 = 1;
    public const int emHEL2 = 2;
    public const int emHEL3 = 3;

    //Coordinate System Mask
    public const int emCS0_MASK = 0x00000001;
    public const int emCS1_MASK = 0x00000002;
    public const int emCS2_MASK = 0x00000004;
    public const int emCS3_MASK = 0x00000008;
    public const int emCS4_MASK = 0x00000010;
    public const int emCS5_MASK = 0x00000020;
    public const int emCS6_MASK = 0x00000040;
    public const int emCS7_MASK = 0x00000080;
    public const int emCS8_MASK = 0x00000100;
    public const int emCS9_MASK = 0x00000200;
    public const int emCSA_MASK = 0x00000400;
    public const int emCSB_MASK = 0x00000800;
    public const int emCSC_MASK = 0x00001000;
    public const int emCSD_MASK = 0x00002000;
    public const int emCSE_MASK = 0x00004000;
    public const int emCSF_MASK = 0x00008000;

    // Internal sync. conditions //
    public const int emCNS_VECTOR = 0;//0:Vector Vel
    public const int emCNS_MASTER = 1;//1:Long Axis Vel

    // Function Log Level //
    public const int emDLOG_NONE = 0;   //LOG 출력 하지 않음
    public const int emDLOG_ERROR_ONLY = 1;   //에러만 발생한 경우 
    public const int emDLOG_MOT_SET = 2;   //모션 관련 함수 + 설정 함수(SET)  
    public const int emDLOG_DO_SET = 3;   //LEVEL 2 + 반환 함수(SET) + 디지털 출력 함수(DO)
    public const int emDLOG_DI_SET = 4;   //LEVEL 3 + 디지털 입력 함수(DI) 
    public const int emDLOG_ALL = 5;   //전부

    // Motion net
    public const int emCOMM_SPEED2_5 = 0;// 2.5Mbps 통신 속도  
    public const int emCOMM_SPEED5 = 1;// 5Mbps   통신 속도   
    public const int emCOMM_SPEED10 = 2;// 10Mbps  통신 속도  
    public const int emCOMM_SPEED20 = 3;// 25Mbps  통신 속도

    //슬레이브 중에서 SB-MN16GPIO-M 제품 
    public const int emNONE_DIO = 0;//  사용 안함
    public const int emONLY_DI = 1;//  입력 전용 
    public const int emONLY_DO = 2;//  출력 전용

    // =======================================
    // == IO Bit
    // =======================================
    public const int TMC_BIT_OFF = 0;
    public const int TMC_BIT_ON = 1;

    // Boolean type definition //
    public const int TMC_FALSE = 0;
    public const int TMC_TRUE = 1;

    // Used type definition //
    public const int TMC_NOTUSED = 0;
    public const int TMC_USED = 1;

    // Used type definition //
    public const int TMC_LOW = 0;
    public const int TMC_HIGH = 1;

    // Axis index definition //
    public const int TMC_AX0 = 0;
    public const int TMC_AX1 = 1;
    public const int TMC_AX2 = 2;
    public const int TMC_AX3 = 3;
    public const int TMC_AX4 = 4;
    public const int TMC_AX5 = 5;
    public const int TMC_AX6 = 6;
    public const int TMC_AX7 = 7;
    public const int TMC_AX8 = 8;
    public const int TMC_AX9 = 9;
    public const int TMC_AXA = 10;
    public const int TMC_AXB = 11;
    public const int TMC_AXC = 12;
    public const int TMC_AXD = 13;
    public const int TMC_AXE = 14;
    public const int TMC_AXF = 15;

    // Definition for axes mask  //
    public const int TMC_AX0_MASK = 0x00000001;
    public const int TMC_AX1_MASK = 0x00000002;
    public const int TMC_AX2_MASK = 0x00000004;
    public const int TMC_AX3_MASK = 0x00000008;
    public const int TMC_AX4_MASK = 0x00000010;
    public const int TMC_AX5_MASK = 0x00000020;
    public const int TMC_AX6_MASK = 0x00000040;
    public const int TMC_AX7_MASK = 0x00000080;
    public const int TMC_AX8_MASK = 0x00000100;
    public const int TMC_AX9_MASK = 0x00000200;
    public const int TMC_AXA_MASK = 0x00000400;
    public const int TMC_AXB_MASK = 0x00000800;
    public const int TMC_AXC_MASK = 0x00001000;
    public const int TMC_AXD_MASK = 0x00002000;
    public const int TMC_AXE_MASK = 0x00004000;
    public const int TMC_AXF_MASK = 0x00008000;

    public const int TMC_OPEN_LOOP = 0;   //OPEN CLOSE LOOP
    public const int TMC_SEMI_LOOP = 1;   //SEMI CLOSE LOOP
    public const int TMC_FULL_LOOP = 2;   //FULL CLOSE LOOP(추후 예약)


    // Bit order of TMCAxGetMechanical() return value  //
    public const int TMC_MST_EMG = 0x000000001; // EMG 입력 신호 상태
    public const int TMC_MST_ALM = 0x000000002; // 알람 입력 신호 상태
    public const int TMC_MST_ELP = 0x000000004; // POSITIVE 리미트 스위치 입력 신호 상태
    public const int TMC_MST_ELN = 0x000000008; // NEGATIVE 리미트 스위치 입력 신호 상태
    public const int TMC_MST_ORG = 0x000000010; // ORIGIN 스위치 입력 신호 상태
    public const int TMC_MST_DIR = 0x000000020; // 동작 방향 상태 ( 0 : +방향 , 1 : -방향) 
    public const int TMC_MST_OK = 0x000000040; // HOME_OK 입력 신호 상태
    public const int TMC_MST_PCS = 0x000000080; // PCS 입력 신호 상태
    public const int TMC_MST_CRC = 0x000000100; // CRC 출력 신호 상태
    public const int TMC_MST_EZ = 0x000000200; // EZ 입력 신호 상태
    public const int TMC_MST_CLR = 0x000000400; // CLR 입력 신호 상태
    public const int TMC_MST_LTC = 0x000000800; // LATCH 입력 신호 상태
    public const int TMC_MST_SD = 0x000001000; // SLOW DOWN 입력 신호 상태
    public const int TMC_MST_INP = 0x000002000; // IN-POSITION 입력 신호 상태
    public const int TMC_MST_SVON = 0x000004000; //SVON 신호 상태
    public const int TMC_MST_ARST = 0x000008000; //SERVO ALARM RESET 신호 상태
    public const int TMC_MST_STA = 0x000010000; // STA 입력 신호 상태
    public const int TMC_MST_STP = 0x000020000; // STP 입력 신호 상태
    public const int TMC_MST_SYNC = 0x000040000; // SYNC 펀차 입력 신호 상태
    public const int TMC_MST_GANT = 0x000080000; // GANTRY 편차 에러 입력 신호 상태

    public const int TMC_DRV_STOP = 0x00000001; // 모션 정지 중
    public const int TMC_WAIT_DR = 0x00000002; // DR 입력 신호 기다림
    public const int TMC_WAIT_STA = 0x00000004; // STA 입력 신호 기다림
    public const int TMC_WAIT_INSYNC = 0x00000008; // 내부 동기 신호 기다림
    public const int TMC_WAIT_OTHER = 0x00000010; // 타축 정지 신호 기다림
    public const int TMC_WAIT_CRC = 0x00000020; // CRC 출력 완료 기다림
    public const int TMC_WAIT_DIR = 0x00000040; // 방향 변화를 기다림
    public const int TMC_BACKLASH = 0x00000080; // BACKLASH 상태
    public const int TMC_WAIT_PE = 0x00000100; // PA/PB 입력 신호 기다림
    public const int TMC_IN_FA = 0x00000200; // FA 정속 동작 중 ( 홈 스페셜 속도 )
    public const int TMC_IN_FL = 0x00000400; // FL 정속 동작 중
    public const int TMC_IN_FUR = 0x00000800; // 가속 중
    public const int TMC_IN_FH = 0x00001000; // FH 정속 동작 중 
    public const int TMC_IN_FDR = 0x00002000; // 감속 중 
    public const int TMC_WAIT_INP = 0x00004000; // INP 입력 신호 기다림
    public const int TMC_IN_CMP = 0x00008000; // CMP 동작중
    public const int TMC_WAIT_SYNC = 0x00010000; // SYNC 입력 신호 기다림
    public const int TMC_WAIT_GANT = 0x00020000; // GANT 입력 신호 기다림

    // LEVEL type definition //
    public const int TMC_LOGIC_A = 0;
    public const int TMC_LOGIC_B = 1;

    public const int TMC_LEVEL_LOW = 0;
    public const int TMC_LEVEL_HIGH = 1;

    // stp stop type definition //
    public const int TMC_STP_NSTOP = 0;
    public const int TMC_STP_ESTOP = 1;
    public const int TMC_STP_SSTOP = 2;


    // stop type definition //
    public const int TMC_ESTOP = 0;
    public const int TMC_SSTOP = 1;

    //soft limit action
    public const int TMC_SOFT_NONE = 0;
    public const int TMC_SOFT_ESTOP = 1;
    public const int TMC_SOFT_SSTOP = 2;
    public const int TMC_SOFT_CHVEL = 3;

    // remain pulse stop type definition //
    public const int TMC_AUTO = 0;
    public const int TMC_MANUAL = 1;

    public const int TMC_SD_SLOW = 0;
    public const int TMC_SD_STOP = 1;

    // 
    public const int TMC_ERR_NONE = 0; /*사용하지 않음*/
    public const int TMC_ERR_ESTOP = 1; /*급   정지*/
    public const int TMC_ERR_SSTOP = 2; /*감속 정지*/
    public const int TMC_ERR_CHGVEL = 3; /*속도 변경*/

    // Encoder input mode definition //
    public const int TMC_EAB1X = 0x00;
    public const int TMC_EAB2X = 0x01;
    public const int TMC_EAB4X = 0x02;
    public const int TMC_CWCCW = 0x03;

    //  PA/PB input mode definition //
    public const int TMC_PAB1X = 0x00;
    public const int TMC_PAB2X = 0x01;
    public const int TMC_PAB4X = 0x02;
    public const int TMC_PCWCCW = 0x03;

    // Command output mode definition //
    public const int TMC_ONE_LOW_HIGH_LOW = 0x00;
    public const int TMC_ONE_HIGH_HIGH_LOW = 0x01;
    public const int TMC_ONE_LOW_LOW_HIGH = 0x02;
    public const int TMC_ONE_HIGH_LOW_HIGH = 0x03;
    public const int TMC_TWO_CW_CCW_LOW = 0x04;
    public const int TMC_TWO_CW_CCW_HIGH = 0x05;
    public const int TMC_TWO_CCW_CW_LOW = 0x06;
    public const int TMC_TWO_CCW_CW_HIGH = 0x07;
    public const int TMC_TWO_PHASE = 0x08;
    public const int TMC_TWO_PHASE_RESERVE = 0x09;

    // motion type definition //	
    public const int TMC_STAND = 0x00; /*steady*/
    public const int TMC_RUNNING = 0x01; /*running*/

    // motion type definition //	
    public const int TMC_FORWARD = 0;/*forward*/
    public const int TMC_RESERVE = 1;/*reserved*/

    public const int TMC_DIR_P = 0;  //Positive Direction
    public const int TMC_DIR_N = 1;  //Negative Direction

    // Position Move type definition //
    public const int TMC_INC = 0;  //Incremental Position 
    public const int TMC_ABS = 1;  //Absolute Position

    // Arc operation direction //
    public const int TMC_CW = 0;  //Clockwise Direction  ( Angle Decreases  < 0)
    public const int TMC_CCW = 1;  //Counter Clockwise Direction ( Angle Increases  > 0)

    // Counter name //
    public const int TMC_COMM = 0; /*Command*/
    public const int TMC_ACT = 1; /*Feedback*/
    public const int TMC_DEV = 2; /*Deviation*/
    public const int TMC_GEN = 3; /*General*/
    public const int TMC_CURVEL = 4; /*현재속도*/

    // speed profile type definition //
    public const int TMC_PROF_C = 0;   //Constant Speed Profile
    public const int TMC_PROF_T = 1;  //Trapezoidal Speed Profile
    public const int TMC_PROF_S = 2;  //S-Curve Speed Profile

    // sta method definition //	
    public const int TMC_STA_SOFTWARE = 0;/*Software */
    public const int TMC_STA_HARDWARE = 1;/* Hardware*/

    // sta action definition //	
    public const int TMC_ACT_LEVEL = 0;  /* Level Trigger */
    public const int TMC_ACT_FALL = 1;  /* Edge Trigger*/

    // Compare Method //
    public const int TMC_EQ_PDIR = 0;  // CmpData = CmpSrc_Value ( while counting up )
    public const int TMC_EQ_NDIR = 1;  // CmpData = CmpSrc_Value ( while counting down )

    // Compare Type //
    public const int TMC_CMP_IDX0 = 0;  /*compare[0]*/
    public const int TMC_CMP_IDX1 = 1;  /*compare[1]*/
    public const int TMC_CMP_IDX2 = 2;  /*compare[2]*/
    public const int TMC_CMP_IDX3 = 3;  /*compare[3]*/

    // Gantry Type //
    public const int TMC_GANT_IDX0 = 0;  /*Gantry[0]*/
    public const int TMC_GANT_IDX1 = 1;  /*Gantry[1]*/
    public const int TMC_GANT_IDX2 = 2;  /*Gantry[2]*/
    public const int TMC_GANT_IDX3 = 3;  /*Gantry[3]*/

    // Method when general comparator met the condition //
    public const int TMC_MTH_NONE = 0;  // 조건 성립 하지 않음
    public const int TMC_MTH_EQ_DIR = 1;  // Counter 방향과 무관
    public const int TMC_MTH_EQ_PDIR = 2;  // Counter Up 중
    public const int TMC_MTH_EQ_NDIR = 3;  // Counter Down 중

    // Action when general comparator met the condition //
    public const int TMC_EVT_ONLY = 0;  // 인터럽트만 발생
    public const int TMC_EVT_ESTOP = 1;  // 인터럽트 및 급 정지
    public const int TMC_EVT_STOP = 2;  // 인터럽트 및 감속후 정지
    public const int TMC_EVT_SPDCHG = 3;  // 인터럽트 및 속도변경


    // Backlash/Slip correction mode //
    public const int TMC_CORR_DIS = 0; // Disable correction 
    public const int TMC_CORR_BACK = 1; // Backlash correction mode 
    public const int TMC_CORR_SLIP = 2; // Slip correction mode

    //position trigger output level
    public const int TMC_RISING = 0;
    public const int TMC_FALLING = 1;

    // Interrupt Handler Type //
    public const int TMC_IHT_MESSAGE = 0;
    public const int TMC_IHT_CALLBACK = 1;
    public const int TMC_IHT_EVENT = 2;

    // SetFilterAB의 대상 //
    public const int TMC_ENC_AB = 0;
    public const int TMC_PULSAR_AB = 1;

    public const int TMC_HOME_POS_RST0 = 0; 	// ORG(/EL/EZ) 신호가 발생할 때 COMMAND & FEEDBACK 위치를 0으로 클리어한다.
    public const int TMC_HOME_POS_RST1 = 1;	// 원점복귀를 모두 완료하고 나서 COMMAND & FEEDBACK 위치를 모두 0으로 클리어한다.
    public const int TMC_HOME_POS_RST2 = 2;	// 원점복귀를 모두 완료하고 나서 FEEDBACK 위치는 그대로 두고 COMMAND 위치를 FEEDBACK 위치에 일치시킨다.

    // Sync mode //
    public const int TMC_SYNC_DISABLE = 0;
    public const int TMC_SYNC_INT_SYNC = 1;
    public const int TMC_SYNC_OTHER_STOP = 2;

    // Internal sync. conditions //
    public const int TMC_ISYNC_ACC_STA = 0;	// 0: at start of acceleration
    public const int TMC_ISYNC_ACC_END = 1;	// 1: at end of acceleration
    public const int TMC_ISYNC_DEC_STA = 2;	// 2: at start of deceleration
    public const int TMC_ISYNC_DEC_END = 3;	// 3: at end of deceleration
    public const int TMC_ISYNC_SLN = 4;	// 4: when (-)software limit met
    public const int TMC_ISYNC_SLP = 5;	// 5: when (+)software limit met
    public const int TMC_ISYNC_GCMP = 6;	// 6: when General Comparator condition is satisfied
    public const int TMC_ISYNC_TCMP = 7;    // 7: when Trigger Comparator condition is satisfied

    //Common
    public const int TMC_MAX_CS = 4; //Maximum Number of Coordinate Systems

    //Coordinate System No.
    public const int TMC_CS0 = 0;
    public const int TMC_CS1 = 1;
    public const int TMC_CS2 = 2;
    public const int TMC_CS3 = 3;

    //Coordinate System Mask
    public const int TMC_CS0_MASK = 0x00000001;
    public const int TMC_CS1_MASK = 0x00000002;
    public const int TMC_CS2_MASK = 0x00000004;
    public const int TMC_CS3_MASK = 0x00000008;
    public const int TMC_CS4_MASK = 0x00000010;
    public const int TMC_CS5_MASK = 0x00000020;
    public const int TMC_CS6_MASK = 0x00000040;
    public const int TMC_CS7_MASK = 0x00000080;
    public const int TMC_CS8_MASK = 0x00000100;
    public const int TMC_CS9_MASK = 0x00000200;
    public const int TMC_CSA_MASK = 0x00000400;
    public const int TMC_CSB_MASK = 0x00000800;
    public const int TMC_CSC_MASK = 0x00001000;
    public const int TMC_CSD_MASK = 0x00002000;
    public const int TMC_CSE_MASK = 0x00004000;
    public const int TMC_CSF_MASK = 0x00008000;

    // Internal sync. conditions //
    public const int TMC_CNS_VECTOR = 0;   //0:Vector Vel
    public const int TMC_CNS_MASTER = 1;   //1:Long Axis Vel

    // Function Log Level //
    public const int TMC_DLOG_LEVEL0 = 0;   //LOG 출력 하지 않음
    public const int TMC_DLOG_LEVEL1 = 1;   //에러만 발생한 경우 
    public const int TMC_DLOG_LEVEL2 = 2;   //모션 관련 함수 + 설정 함수(SET)  
    public const int TMC_DLOG_LEVEL3 = 3;   //LEVEL 2 + 반환 함수(SET) + 디지털 출력 함수(DO)
    public const int TMC_DLOG_LEVEL4 = 4;   //LEVEL 3 + 디지털 입력 함수(DI) 
    public const int TMC_DLOG_LEVEL5 = 5;   //전부

    public const int TMC_COMM_SPEED2_5 = 0;  // 2.5Mbps 통신 속도  
    public const int TMC_COMM_SPEED5 = 1;  // 5Mbps   통신 속도   
    public const int TMC_COMM_SPEED10 = 2;  // 10Mbps  통신 속도  
    public const int TMC_COMM_SPEED20 = 3;  // 25Mbps  통신 속도

    //슬레이브 중에서 SB-MN16GPIO-M 제품 
    public const int TMC_NONE_DIO = 0;   //  사용 안함
    public const int TMC_ONLY_DI = 1;   //  입력 전용 
    public const int TMC_ONLY_DO = 2;   //  출력 전용


    /* Error code (Return code) */
    public const int TMC_RV_OK = 1;   //성공

    public const int TMC_RV_MOT_DEVICE_ERR = -1;     //디바이스 번호 범위 에러
    //MCK Error (100 ~ )
    public const int TMC_RV_MOT_INIT_ERR = -100;   //라이브러리 초기화 실패
    public const int TMC_RV_MOT_FILE_SAVE_ERR = -101;   //모션 설정값을 저장하는 파일 저장에 실패함
    public const int TMC_RV_MOT_FILE_LOAD_ERR = -102;   //모션 설정값이 저장된 파일이 로드가 안됨

    //MC Error (200 ~ )
    public const int TMC_RV_STOP_P_S_END_ERR = -200;  //(+) 방향 소프트웨어 리미트에 의한 정지
    public const int TMC_RV_STOP_N_S_END_ERR = -201;  //(-) 방향 소프트웨어 리미트에 의한 정지
    public const int TMC_RV_STOP_CMP3_ERR = -202;  //CMP3 에 의한 정지
    public const int TMC_RV_STOP_CMP4_ERR = -203;  //CMP4 에 의한 정지
    public const int TMC_RV_STOP_CMP5_ERR = -204;  //CMP5 에 의한 정지
    public const int TMC_RV_STOP_P_H_END_ERR = -205;  //(+) 방향 하드웨어 리미트에 의한 정지
    public const int TMC_RV_STOP_N_H_END_ERR = -206;  //(-) 방향 하드웨어 리미트에 의한 정지 
    public const int TMC_RV_STOP_ALM_ERR = -207;  //서보 알람에 의한 정지
    public const int TMC_RV_STOP_CSTP_ERR = -208;  //CSTP 신호에 의한 정지
    public const int TMC_RV_STOP_EMG_ERR = -209;  //긴급 정지 신호에 의한 정지
    public const int TMC_RV_STOP_ESSD_ERR = -210;  //SD 입력 ON 에 의한 정지
    public const int TMC_RV_STOP_ESDT_ERR = -211;  //보간 동작 DATA 이상에 의해 정지
    public const int TMC_RV_STOP_ESIP_ERR = -212;  //보간 동작 중에 타축의 이상에 의해 정지
    public const int TMC_RV_STOP_ESPO_ERR = -213;  //PA/PB 입력용 버퍼 의 오버플로워 발생에 의한 정지
    public const int TMC_RV_STOP_ESAO_ERR = -214;  //보간 동작 때 위치결정용 카운터의 카운터 범위 OVER 발생에 의한 정지
    public const int TMC_RV_STOP_ESEE_ERR = -215;  //EA/EB 입력 ERROR 발생 때(정지 하지 않음)
    public const int TMC_RV_STOP_ESPE_ERR = -216;  //PA/PB 입력 ERROR 발생 때(정지 하지 않음)
    public const int TMC_RV_STOP_SYNC_ERR = -217;  //SYNC 동작 중에 마스터 축과 편차 에 의해 정지
    public const int TMC_RV_STOP_GANT_ERR = -218;  //GANT 동작 중에 마스터 축과 편차 에 의해 정지


    //MAPI Error (1000 ~ ) 
    public const int TMC_RV_DRV_VER_ERR = -1000;
    public const int TMC_RV_LOC_MEM_ERR = -1001;    //메모리 생성 되지 실패
    public const int TMC_RV_GLB_MEM_ERR = -1002;    //공유 메모리 생성 되지 실패
    public const int TMC_RV_HANDLE_ERR = -1003;    //드바이스 핸들값이 에러
    public const int TMC_RV_CREATE_KERNEL_ERR = -1004;    // 커널 드라이브 생성 에러
    public const int TMC_RV_CREATE_THREAD_ERR = -1005;    //스레드 생성 에러
    public const int TMC_RV_CREATE_EVENT_ERR = -1006;    //이벤트 생성 에러
    public const int TMC_RV_CREATE_FILE_ERR = -1007;    //파일 생성 에러

    //Controller Error (1030 ~ )
    public const int TMC_RV_CON_NOT_FOUND_ERR = -1030;  //CONTROLLER NOT FOUND 에러
    public const int TMC_RV_CON_NOT_LOAD_ERR = -1031;  //CONTROLLER LOAD 에러
    public const int TMC_RV_CON_DIP_SW_ERR = -1032;  //보드 ID 세팅 에러
    public const int TMC_RV_CON_MAX_ERR = -1033;   // CONTROLLER 최대 갯수 에러
    public const int TMC_RV_PCI_BUS_LINE_ERR = -1034;   //PCI 버스 데이타가 이상합니다.
    public const int TMC_RV_MOD_POS_ERR = -1035;   //모듈 순서가 잘못되었습니다.
    public const int TMC_RV_SUPPORT_PROCESS = -1036;   // 지원하지 않은 프로세스
    public const int TMC_RV_SUPPORT_FUCTION_ERR = -1037;   // 지원하지 않은 함수
    public const int TMC_RV_CON_OPEN_MODE_ERR = -1038;   // 수동/자동 모드가 틀림
    public const int TMC_RV_CON_MODEL_TYPE_ERR = -1039;   // 제어기 모델명이 틀림
    public const int TMC_RV_SUPPORT_HARDWARE_ERR = -1040;   // 지원하지 않은 하드웨어

    //Register Error (1050 ~ )
    public const int TMC_RV_PRM_LOAD_ERR = -1050;  //파라미터 로드 에러
    public const int TMC_RV_PRM_VAL_ERR = -1051;  //파라미터 값 에러
    public const int TMC_RV_PRM_FILENAME_ERR = -1052;  //파라미터 파일이 존재하지 않음
    public const int TMC_RV_PRM_FILENAME_DIFF_ERR = -1053;  //이미 오픈된 파라미터 파일과 동일하지 않음 
    public const int TMC_RV_PRM_OPEN_FILENAME_ERR = -1054;  //이미 오픈된 파라미터 파일이 존재

    //Function Error (1100 ~ )
    public const int TMC_RV_NOT_SPT_ERR = -1100; // 모델에서 지원하지 않는 기능
    public const int TMC_RV_DIV_BY_ZERO_ERR = -1101; // DIVIDE BY ZERO 에러
    public const int TMC_RV_TIME_OUT_ERR = -1102; // TIME OUT 에러
    public const int TMC_RV_WM_QUIT_ERR = -1103; // WM_QUIT 발생 에러
    public const int TMC_RV_HEL_COORD_NO_ERR = -1110; // HEL COORDINATE 번호 에러
    public const int TMC_RV_CS_COORD_POS_ERR = -1111; // COORDINATE 좌표 이상 에러
    public const int TMC_RV_CON_NO_ERR = -1120; // 해당 카드번호가 존재하지 않음
    public const int TMC_RV_AXIS_NO_ERR = -1121; // 축 번호 에러
    public const int TMC_RV_MASTER_AXIS_NO_ERR = -1122; // 마스터축 번호 에러 
    public const int TMC_RV_SLAVE_AXIS_NO_ERR = -1123; // 슬레이브축 번호 에러
    public const int TMC_RV_COORD_NO_ERR = -1124; // COORDINATE 번호 에러
    public const int TMC_RV_ARG_RNG_ERR = -1125; // 함수 인자 범위 에러
    public const int TMC_RV_CS_AXIS_ERR = -1126; // COORDINATE AXIS 에러
    public const int TMC_RV_INT_CFG_ERR = -1127; // 인터럽트 설정 에러
    public const int TMC_RV_COORD_AXES_ERR = -1128; // COORDINATE AXIS 갯수 에러
    public const int TMC_RV_CONT_AXES_ERR = -1129; // 연속 모션  AXIS 갯수 에러


    public const int TMC_RV_GROUP_RNG_ERR = -1130; // Group 범위 에러
    public const int TMC_RV_AXES_MIN_ERR = -1131; // AXIS 최소 갯수 에러
    public const int TMC_RV_AXES_MAX_ERR = -1132; // AXIS 최대 갯수  에러
    /////////////////////////////////////////////////////////////////

    public const int TMC_RV_MTN_IN_STOP_ERR = -1140;  // 모션 구동중이어야 되는데 모션 구동중이 아닐 때 에러
    public const int TMC_RV_MTN_DRV_ERR = -1141;  // 모션 정지중이어야 되는데 모션 구동중 일 때 에러
    public const int TMC_RV_HOME_BUSY_ERR = -1142;  // ORG SEARCH 중인 상태
    public const int TMC_RV_DRV_STEADY_ERR = -1143;  // 정지 상태
    public const int TMC_RV_DRV_PAB_ERR = -1144;  // 수동펄스 시작중일때 모션 명령 실행 때 에러
    public const int TMC_RV_DRV_MODIFY_POS_ERR = -1145;  // 모션 에러가 발생 또는 이미 이송이 완료되어 위치 오버라이드가 적용되지 않음
    public const int TMC_RV_PRE_POS_ERR = -1146;  // 프리버퍼 데이타 에러
    public const int TMC_RV_PRE_FULL_ERR = -1147;  // 프리버퍼 데이타 풀 상태 에러

    public const int TMC_RV_MIN_VEL_ERR = -1150;   //  MIN VEL VALUE IS UNDER VALID 
    public const int TMC_RV_MAX_VEL_ERR = -1151;   //  MAX VEL VALUE IS OVER VALID 
    public const int TMC_RV_MIN_STARTV_ERR = -1152;   //  START VEL VALUE IS UNDER VALID SV
    public const int TMC_RV_MAX_STARTV_ERR = -1153;   //  START VEL VALUE IS OVER VALID SV
    public const int TMC_RV_MIN_WORKV_ERR = -1154;   //  WORK  VEL VALUE IS UNDER VALID WV
    public const int TMC_RV_MAX_WORKV_ERR = -1155;   //  WORK  VEL IS OVER VALID WV
    public const int TMC_RV_MIN_ACC_ERR = -1156;   //  ACC TIME IS UNDER VALID AC
    public const int TMC_RV_MAX_ACC_ERR = -1157;   //  ACC TIME IS OVER VALID AC
    public const int TMC_RV_MIN_DEC_ERR = -1158;   //  DEC TIME IS UNDER VALID AC
    public const int TMC_RV_MAX_DEC_ERR = -1159;   //  DEC TIME IS OVER VALID AC

    public const int TMC_RV_MIN_DISTANCE_ERR = -1160;   //  이동 거리가 최소값 이상
    public const int TMC_RV_MAX_DISTANCE_ERR = -1161;   //  이동 거리가 최대값 이상

    public const int TMC_RV_DLOG_ERR = -1180;   // FUNCTION 로그 에러
    public const int TMC_RV_DLOG_LEVEL_ERR = -1181;   // FUNCTION 로그 레벨 에러
    public const int TMC_RV_DLOG_FILENAME_ERR = -1182;   // FUNCTION 로그 파일 에러

    public const int TMC_RV_CMP_CONNECT_ERR = -1200;   //CMP 연결 동작 에러

    /////////////////////////////////////////////////////////////////
    public const int TMC_RV_STATION_COMMUNICATION_ERR = -2000;   //슬레이브 연결 에러
    public const int TMC_RV_STATION_INFO_ERR = -2001;   //슬레이브 정보 획득 에러
    public const int TMC_RV_CONNECT_CYCLIC_ERR = -2002;   //사이클릭 통신 시작 에러 또는 Off 상태
    public const int TMC_RV_STATION_NO_ERR = -2003;   //슬레이브 번호 에러
    public const int TMC_RV_CONNECT_SYS_ERR = -2004;   //시스템 통신 시작 에러	// Gee 2014.08.19
    public const int TMC_RV_COMM_RESET_ERR = -2005;   //모든 통신 리셋 에러		// Gee 2014.08.19
    public const int TMC_RV_SLAVE_ZERO_ERR = -2006;   //사용하는 슬레이브가 0으로 사이클릭 통신 사작	// Gee 2014.08.19
    public const int TMC_RV_GPIO_ERR = -2007;   //GPIO 설정으로 지원하지 않는 함수 에러
    public const int TMC_RV_DATA_TX_ERR = -2008;   //데이터 통신 실패 에러
    public const int TMC_RV_TX_CLR_ERR = -2009;   //수신처리 완료 인터럽트 클리어 에러
    public const int TMC_RV_STATION_TYPE_ERR = -2010;   //슬레이브 모듈의 종류가 함수와 맞지 않음
    public const int TMC_RV_MULTI_AXIS_ERR = -2011;   //멀티무브나 보간 이송시 같은 슬레이브 내의 축이 아님
    public const int TMC_RV_CYCLIC_COMM_ERR = -2012;   //사이클릭 통신 중 통신 에러 발생
    public const int TMC_RV_CONFIG_MISMATCHING_ERR = -2013;   //현재 슬레이브 모듈 구성이 저장된 정보와 일치하지 않음
    public const int TMC_RV_SYSCOMM_BEGIN_ERR = -2014;   //사이클릭 통신 중인데 슬레이브 모듈 정보 갱신 실행 에러
    public const int TMC_RV_DATA_RX_ERR = -2015;   //데이터 통신 실패 에러
    public const int TMC_RV_TX_CYCLIC_ERR = -2016;   //Cyclic 통신 에러로 데이터 전송 실패
    public const int TMC_RV_TX_CPU_ACCESS_ERR = -2017;   //슬레이브 CPU 에러로 데이터 전송 실패
    public const int TMC_RV_TX_STATION_RECEIVE_ERR = -2018;   //슬레이브 수신 에러로 데이터 전송 실패
    public const int TMC_RV_SLAVE_POWER_OFF_ON_ERR = -2019;   //슬레이브 전원이 OFF 후 다시 전원이 ON 상태

    public const int TMC_RV_UNKNOWN_ERR = -9999;  // 알수 없는 에러
}
