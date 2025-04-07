using System;
using System.Diagnostics;
namespace Macro
{
    public class gSeq
    {
        public static SeqManual Manual = new SeqManual();
        public static SeqLD LD = new SeqLD();
        public static SeqShuttle Shuttle = new SeqShuttle();
        public static SeqLaser Laser = new SeqLaser();
        public static SeqULD ULD = new SeqULD();
        public static SeqSendData SendData = new SeqSendData();

    }
    /// <summary>
    /// Manual 시컨스를 제외 한 모든 시컨스시 필수 인터페이스
    /// </summary>
    internal interface ISequence
    {
        /// <summary>
        /// 시컨스 동작
        /// </summary>
        void Sequence();
        /// <summary>
        /// 시컨스 리셋
        /// </summary>
        void SequenceReset();
        /// <summary>
        /// 원점 복귀
        /// </summary>
        void Home();
        /// <summary>
        /// 축 이동 인터락
        /// </summary>
        bool Interlock();
        /// <summary>
        /// 시컨스 스텝
        /// </summary>
        int m_nStep { get; set; }
        /// <summary>
        /// 시컨스 에 사용 할 시간
        /// </summary>
        Stopwatch m_Time { get; set; }
        /// <summary>
        /// 원점 복귀 스텝
        /// </summary>
        int m_nHomeStep { get; set; }
        /// <summary>
        /// 개별 원점 복귀
        /// </summary>
        bool m_bSemiHome { get; set; }
    }
    /// <summary>
    /// 스메마,컨베어,통신,레이저,잉크 등 상시 가동이 필요 한 시컨스시 필수로 인터페이스
    /// </summary>
    internal interface IAlwaysRunSequence
    {
        /// <summary>
        /// 상시 가동 인 스텝을 확인 하여 상시 시컨스 동작 한다.
        /// 인터페이스 부분, 컨베이어 모터 시컨스 등 사용. 축 구동엔 되도록 사용 금지
        /// </summary>
        bool AlwaysRun(bool bStopReset = false);
        /// <summary>
        /// true 시 상시 시컨스 동작을 일시 멈춘다
        /// AlwaysRun 스텝 에서 에러 발생 시 true
        /// gOP.OPStart() 에서 true 로 만들어 준다.
        /// </summary>
        bool m_bAlwaysRunStop { get; set; }
    }
    /// <summary>
    /// 컨베어 Slow 체크 시 필수로 인터페이스
    /// </summary>
    internal interface IConveyorSlowSequence
    {
        /// <summary>
        /// 슬로우 체크 센서 감지 되면 컨베어 속도 저속으로 변경.
        /// Scan.cs 클래스에서 선언
        /// </summary>
        void SlowCheck();
        bool m_bSlowCheck { get; set; }
    }
    /// <summary>
    /// 레이저 시컨스 시 필수 인터페이스
    /// </summary>
    internal interface ILaserSequence : IAlwaysRunSequence
    {
        /// <summary>
        /// 마킹 데이터 설정 시컨스
        /// </summary>
        void DataSet();
        void JobChange();
    }
    /// <summary>
    /// 잉크젯 시컨스 시 필수 인터페이스
    /// </summary>
    internal interface IInkSequence : IAlwaysRunSequence
    {
        void DataSet();
        /// <summary>
        /// 마킹 된 데이터 삭제
        /// </summary>
        void JobChange();
    }
    /// <summary>
    /// 매거진 시컨스 시 필수 인터페이스
    /// </summary>
    internal interface IMagSequence
    {
        /// <summary>
        /// 현재 슬롯 카운트
        /// </summary>
        int m_nSlotCount { get; set; }
        void InCVRun(bool bRun);
        /// <summary>
        /// 투입 컨베어 시컨스
        /// </summary>
        void InCVRun();
        Stopwatch m_swInCVStep { get; set; }
        bool m_bInCVRun { get; set; }
        ulong m_nInCVTime { get; set; }
        void OutCVRun(bool bRun);
        /// <summary>
        /// 배출 컨베어 시컨스
        /// </summary>
        void OutCVRun();
        int m_nOutCVStep { get; set; }
        bool m_bOutCVRun { get; set; }
        Stopwatch m_swOutCVTime { get; set; }
    }
    /// <summary>
    /// 수동 시컨스 시 필수 인터페이스
    /// </summary>
    internal interface IManualSequence
    {
        void OnceBuzzer(bool bRun);
        /// <summary>
        /// 부저 ON 후 0.5 초 후 OFF
        /// </summary>
        void OnceBuzzer();
        void AutoLevelDown(bool bRun);
        /// <summary>
        /// 설정 시간 지나면 레벨 다운.
        /// </summary>
        void AutoLevelDown();
    }
}
