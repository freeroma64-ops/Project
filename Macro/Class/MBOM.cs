using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace Macro
{
    public class gMBOM
    {
        public static List<MBOM> Items = new List<MBOM>();

        /// <summary>
        /// 지정된 ConfigCode에 해당하는 MBOM 항목을 찾습니다.
        /// </summary>
        /// <param name="configCode">찾을 Config Code</param>
        /// <returns>해당하는 MBOM 항목 (없으면 새로운 빈 MBOM 반환)</returns>
        public static MBOM FindMBOM(string configCode)
        {
            foreach (var mbom in Items)
            {
                if (mbom.Use && mbom.ConfigCode == configCode)
                    return mbom;
            }
            return new MBOM(true);
        }

        /// <summary>
        /// LOT ID에 해당하는 MBOM 항목을 찾습니다.
        /// LOT ID의 4~7번째 문자(ConfigName)와 MBOM ConfigName이 일치하는지 확인하여 검색합니다.
        /// </summary>
        /// <param name="lotID">LOT ID</param>
        /// <returns>해당하는 MBOM 항목 (없으면 새로운 빈 MBOM 반환)</returns>
        public static MBOM FindMBOMByLotID(string lotID)
        {
            // LOT ID에서 ConfigName 추출 (4~7번째 문자)
            if (string.IsNullOrEmpty(lotID) || lotID.Length < 7)
                return new MBOM(true);

            string configNameFromLotID = lotID.Substring(3, 4);

            foreach (var mbom in Items)
            {
                if (mbom.Use)
                {
                    if (!string.IsNullOrEmpty(mbom.ConfigName) && mbom.ConfigName == configNameFromLotID)
                        return mbom;
                }
            }
            return new MBOM(true);
        }

        /// <summary>
        /// MBOM 배열에서 지정된 ID가 유효한지 확인합니다.
        /// </summary>
        /// <param name="mbomArray">검증할 MBOM 배열</param>
        /// <param name="targetID">확인할 대상 ID</param>
        /// <returns>유효한 ID이면 true, 그렇지 않으면 false</returns>
        public static bool IsValidID(string[] mbomArray, string targetID)
        {
            if (string.IsNullOrEmpty(targetID)) return true;
            if (mbomArray == null) return true;

            bool hasMbomData = false;
            foreach (string mbomID in mbomArray)
            {
                if (!string.IsNullOrEmpty(mbomID))
                {
                    hasMbomData = true;
                    if (mbomID == targetID)
                        return true;
                }
            }

            if (!hasMbomData) return true;

            return false;
        }

        /// <summary>
        /// MBOM 데이터를 XML 파일로 저장합니다.
        /// </summary>
        /// <exception cref="Exception">저장 실패 시 예외 발생</exception>
        public static void SaveToXml()
        {
            try
            {
                string directory = Path.GetDirectoryName(gDir.MBOM);
                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                XmlSerializer serializer = new XmlSerializer(typeof(List<MBOM>));
                using (StreamWriter writer = new StreamWriter(gDir.MBOM))
                {
                    serializer.Serialize(writer, Items);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"MBOM XML 저장 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// XML 파일에서 MBOM 데이터를 로드합니다.
        /// </summary>
        public static void LoadFromXml()
        {
            try
            {
                if (!File.Exists(gDir.MBOM))
                {
                    Items = new List<MBOM>();
                    gData.SaveLog("MBOM XML 파일이 존재하지 않습니다. " + gDir.MBOM);
                    return;
                }

                XmlSerializer serializer = new XmlSerializer(typeof(List<MBOM>));
                using (StreamReader reader = new StreamReader(gDir.MBOM))
                {
                    Items = (List<MBOM>)serializer.Deserialize(reader) ?? new List<MBOM>();
                }
            }
            catch (Exception ex)
            {
                Items = new List<MBOM>();
                gData.SaveLog($"MBOM XML 로드 실패: {ex.Message}");
            }
        }
    }
}