using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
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
        public Dictionary<string, stMarkedData> DictMarkedData = new Dictionary<string, stMarkedData>();
        private Queue<string> MarkedDataQueue = new Queue<string>();

        public void ClearMarkedData()
        {
            lock (Lock_MarkedData)
            {
                try
                {
                    DictMarkedData.Clear();
                    MarkedDataQueue.Clear();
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

                    if (DictMarkedData == null)
                        DictMarkedData = new Dictionary<string, stMarkedData>();
                    if (MarkedDataQueue == null)
                        MarkedDataQueue = new Queue<string>();

                    if (DictMarkedData.ContainsKey(sBarcode)) return;

                    var data = new stMarkedData() { Barcode = sBarcode, Time = DateTime.Now };
                    DictMarkedData.Add(sBarcode, data);
                    MarkedDataQueue.Enqueue(sBarcode);

                    while (DictMarkedData.Count > gSet.MarkedDataStorageCnt)
                    {
                        string oldestKey = MarkedDataQueue.Dequeue();
                        DictMarkedData.Remove(oldestKey);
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

                    if (DictMarkedData == null) return false;

                    var stData = new Stopwatch();
                    stData.Start();

                    bool found = DictMarkedData.TryGetValue(sBarcode, out Result);

                    stData.Stop();
                    //1000000 만개에 약 20 msec
                    gData.SaveLog(string.Format("[MarkedData] FindMarkedData Scan Time {0}  Data Count {1}", stData.ElapsedMilliseconds, DictMarkedData.Count));

                    return found && !string.IsNullOrEmpty(Result.Barcode);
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

                var list = MarkedDataLoad.ListMarkedData;
                if (list != null)
                {
                    DictMarkedData = new Dictionary<string, stMarkedData>(list.Count);
                    MarkedDataQueue = new Queue<string>(list.Count);
                    foreach(var item in list)
                    {
                        if (!DictMarkedData.ContainsKey(item.Barcode))
                        {
                            DictMarkedData.Add(item.Barcode, item);
                            MarkedDataQueue.Enqueue(item.Barcode);
                        }
                    }
                }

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
                MarkedDataSave.ListMarkedData = new List<stMarkedData>(DictMarkedData.Values);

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
