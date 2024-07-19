using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Xml.Serialization;

namespace Macro
{
    public struct stMarkedData
    {
        public string LotID;
        public string Barcode;
        public DateTime Time;
    }
    public class CMarkedData  // MarkedData 저장 용
    {
        public List<stMarkedData> ListMarkedData = new List<stMarkedData>();
    }
    public sealed class MarkedData : SingletonBase<MarkedData>
    {
        object Lock_MarkedData = new object();
        public List<stMarkedData> ListMarkedData = new List<stMarkedData>();
        public void ClearMarkedData()
        {
            lock (Lock_MarkedData)
            {
                try
                {
                    ListMarkedData = new List<stMarkedData>();
                    SaveData();
                }
                catch
                {
                }
            }
        }
        public void AddMarkedData(string sBarcode)
        {
            lock (Lock_MarkedData)
            {
                try
                {
                    if (!gUse.MarkedDataCheck) return;

                    if (ListMarkedData == null)
                        ListMarkedData = new List<stMarkedData>();

                    ListMarkedData.Add(new stMarkedData() { Barcode = sBarcode, Time = DateTime.Now });

                    if (ListMarkedData.Count > gSet.MarkedDataStorageCnt)
                    {
                        ListMarkedData.RemoveRange(0, ListMarkedData.Count - gSet.MarkedDataStorageCnt);
                    }
                }
                catch
                {
                }
            }
        }
        public bool FindMarkedData(string sBarcode, ref stMarkedData Result)
        {
            lock (Lock_MarkedData)
            {
                try
                {
                    if (!gUse.MarkedDataCheck) return false;

                    if (ListMarkedData == null) return false;

                    var stData = new Stopwatch();
                    stData.Start();

                    Result = ListMarkedData.Find(x => x.Barcode == sBarcode);

                    stData.Stop();
                    //1000000 만개에 약 20 msec
                    gData.SaveLog(string.Format("[MarkedData] FindMarkedData Scan Time {0}  Data Count {1}", stData.ElapsedMilliseconds, ListMarkedData.Count));

                    if (string.IsNullOrEmpty(Result.Barcode))
                    {
                        return false;
                    }
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
        public void LoadData()
        {
            Stopwatch sw = new Stopwatch();
            sw.Restart();

            var path = gDir.Setting + "\\MarkedData.xml";

            try
            {
                XmlSerializer reader = new XmlSerializer(typeof(CMarkedData));
                StreamReader file = new StreamReader(path);

                CMarkedData MarkedDataLoad = new CMarkedData();
                MarkedDataLoad = (CMarkedData)reader.Deserialize(file);

                MarkedData.Instance.ListMarkedData = MarkedDataLoad.ListMarkedData;

                file.Close();

                sw.Stop();
                Debug.Print("Marked Data Load Time : {0}ms", sw.ElapsedMilliseconds);
                return;
            }
            catch (Exception ex)
            {
                gUtil.MsgBox("Marked Data Load Fail : " + ex.Message, 0, TitleType.MsgCaution, FormType.Normal, BtnType.OkOnly, "", "", "");
                return;
            }
        }
        public void SaveData()
        {
            Stopwatch sw = new Stopwatch();
            sw.Restart();

            XmlSerializer writer = new XmlSerializer(typeof(CMarkedData));

            var path = gDir.Setting + "\\MarkedData.xml";
            FileStream file = File.Create(path);

            try
            {
                CMarkedData MarkedDataSave = new CMarkedData();
                MarkedDataSave.ListMarkedData = ListMarkedData;

                writer.Serialize(file, MarkedDataSave);
                file.Close();

                sw.Stop();
                Debug.Print("Marked Data Save Time : {0}ms", sw.ElapsedMilliseconds);
                return;
            }
            catch (Exception ex)
            {
                file.Close();
                gData.SaveLog("Marked Data Save Fail : " + ex.Message);
                return;

            }
        }
    }
}
