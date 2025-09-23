using System.Drawing;

namespace Macro
{
    public struct LaserParam
    {
        public double Power;
        public double Speed;
        public double Frequency;
    }
    public enum LaserType
    {
        Rayxion = 0,
        Keyence = 1
    }
    public enum KeyenceSWType
    {
        MarkingBuilderV3, MarkingBuilderPlus
    }
    public enum LaserCommand
    {
        NONE = -1,

        //Keyence
        ProgramNo = 0, JobNo, Ready, AllPosition, GroupOffset, StartMarking, StopMarking, HeightCorrection, LaserPowerCheck, CharacterString, MarkingParameter,

        //Rayxion
        MKOPEN = 100, MKSTART, MKSTOP, MKSMOD, MKTMOD, MKBMOD, MKMOVE, MKSKAKE, MKROTATE, MKSLANT,
        MKMIRROR, MKCOLOR, MKQUIT, MKSHOW, MKLAYER, MKDELETE, MKSELECT, MKMSTART, MKPOINT, MKELLIPSE,
        MKOMSTART, MKRECIPE,

        //Rayxion V3
        LASER_START = 200, LASER_STOP, LASER_MODIFY, FILE_OPEN
    }
    public enum LaserResponse
    {
        WAIT = -1,

        //Keyence
        OK = 0x00,

        //Rayxion
        NOERROR = 0x00,
        MARKINGEND = 0x01,
        FORMATERROR = 0x02,
        MARKINGERROR = 0x03,
        UNKNOWNERROR = 0x04,
        BUSY = 0x05,
        FINDERROR = 0x06,
        NODATA = 0x07,
        MARKINGSTART = 0x08,
        FILENOTFOUND = 0x09,

        ERROR,

        //Rayxion V3
        LASER_START_END,
        LASER_START_FAIL,
        FILE_OPEN_END,
        FILE_OPEN_FAIL,
    }

    public class LaserControl
    {
        public LaserControl() { }
        public LaserControl(int _ID) { }
        public LaserControl(int _ID, KeyenceSWType _KeyenceSWType = KeyenceSWType.MarkingBuilderV3) { }
        public virtual void Connect() { }
        public virtual void Disconnect() { }
        public virtual bool SendData(LaserCommand Cmd, string _Data = "") { return false; }
        public virtual SocketControlLib.States SocketState { get; }
        public virtual LaserCommand m_SendCommand { get; set; }
        public virtual LaserResponse m_Status { get; set; }
        public virtual LaserParam m_Parameter { get; set; }
        public virtual double m_dMeasurePowerResult { get; set; }
    }
}
