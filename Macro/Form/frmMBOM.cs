using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace Macro
{
    /// <summary>
    /// MBOM(Manufacturing Bill of Materials) 관리 폼입니다.
    /// ConfigCode 중복 방지, 문자 길이 검증, 자동 행 관리 기능을 제공합니다.
    /// </summary>
    public partial class frmMBOM : Form
    {
        /// <summary>
        /// frmMBOM 폼의 새 인스턴스를 초기화합니다.
        /// </summary>
        public frmMBOM()
        {
            InitializeComponent();
            UpdateLanguage();
            SetupDataGridView();
            LoadData();
        }

        /// <summary>
        /// XML 파일에서 MBOM 데이터를 로드하여 DataGridView에 표시합니다.
        /// </summary>
        private void LoadData()
        {
            try
            {
                gMBOM.LoadFromXml();

                dgv_MBOM.Rows.Clear();

                if (gMBOM.Items != null)
                {
                    foreach (var mbom in gMBOM.Items)
                    {
                        string[] lensId = mbom.LENSID ?? new string[2];
                        string[] vcmId = mbom.VCMID ?? new string[2];
                        string[] filterId = mbom.FILTERID ?? new string[2];
                        string[] flexId = mbom.FLEXID ?? new string[2];
                        string[] stiffenerId = mbom.STIFFENERID ?? new string[2];

                        dgv_MBOM.Rows.Add(
                            mbom.Use,
                            mbom.ConfigCode ?? string.Empty,
                            mbom.ConfigName ?? string.Empty,
                            lensId.Length > 0 ? lensId[0] ?? string.Empty : string.Empty,
                            lensId.Length > 1 ? lensId[1] ?? string.Empty : string.Empty,
                            vcmId.Length > 0 ? vcmId[0] ?? string.Empty : string.Empty,
                            vcmId.Length > 1 ? vcmId[1] ?? string.Empty : string.Empty,
                            filterId.Length > 0 ? filterId[0] ?? string.Empty : string.Empty,
                            filterId.Length > 1 ? filterId[1] ?? string.Empty : string.Empty,
                            flexId.Length > 0 ? flexId[0] ?? string.Empty : string.Empty,
                            flexId.Length > 1 ? flexId[1] ?? string.Empty : string.Empty,
                            stiffenerId.Length > 0 ? stiffenerId[0] ?? string.Empty : string.Empty,
                            stiffenerId.Length > 1 ? stiffenerId[1] ?? string.Empty : string.Empty
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                gData.SaveLog($"MBOM 데이터 로드 오류: {ex.Message}");
                dgv_MBOM.Rows.Clear();
            }
        }

        /// <summary>
        /// DataGridView의 데이터를 검증하고 XML 파일로 저장합니다.
        /// ConfigCode 중복 검증 및 길이 검증을 포함합니다.
        /// </summary>
        private void SaveData()
        {
            try
            {
                ParameterChangeLog();

                var tempItems = new List<MBOM>();
                for (int i = 0; i < dgv_MBOM.Rows.Count; i++)
                {
                    DataGridViewRow row = dgv_MBOM.Rows[i];
                    if (row.IsNewRow) continue;

                    var mbom = new MBOM(true);
                    mbom.Use = Convert.ToBoolean(row.Cells["Use"].Value ?? false);
                    mbom.ConfigCode = row.Cells["ConfigCode"].Value?.ToString()?.Trim() ?? string.Empty;
                    mbom.ConfigName = row.Cells["ConfigName"].Value?.ToString()?.Trim() ?? string.Empty;

                    // ID 값 검증 및 할당 - 공백과 특수문자 제거
                    mbom.LENSID[0] = CleanIDValue(row.Cells["LENSID1"].Value?.ToString());
                    mbom.LENSID[1] = CleanIDValue(row.Cells["LENSID2"].Value?.ToString());
                    mbom.VCMID[0] = CleanIDValue(row.Cells["VCMID1"].Value?.ToString());
                    mbom.VCMID[1] = CleanIDValue(row.Cells["VCMID2"].Value?.ToString());
                    mbom.FILTERID[0] = CleanIDValue(row.Cells["FILTERID1"].Value?.ToString());
                    mbom.FILTERID[1] = CleanIDValue(row.Cells["FILTERID2"].Value?.ToString());
                    mbom.FLEXID[0] = CleanIDValue(row.Cells["FLEXID1"].Value?.ToString());
                    mbom.FLEXID[1] = CleanIDValue(row.Cells["FLEXID2"].Value?.ToString());
                    mbom.STIFFENERID[0] = CleanIDValue(row.Cells["STIFFENERID1"].Value?.ToString());
                    mbom.STIFFENERID[1] = CleanIDValue(row.Cells["STIFFENERID2"].Value?.ToString());

                    if (string.IsNullOrWhiteSpace(mbom.ConfigCode)) continue;

                    // ConfigCode와 ConfigName 입력 검증 
                    if (mbom.Use && string.IsNullOrWhiteSpace(mbom.ConfigName))
                    {
                        string mandatoryMessage = gMC.Language == eLanguage.Korean
                            ? $"Config Name은 필수 입력 항목입니다. (행 {i + 1})"
                            : $"Config Name is mandatory. (Row {i + 1})";
                        gUtil.MsgBox(mandatoryMessage, 0, TitleType.MsgCaution, FormType.Modal, BtnType.OkOnly);

                        dgv_MBOM.CurrentCell = dgv_MBOM.Rows[i].Cells["ConfigName"];
                        return;
                    }

                    // 중복 ConfigName 검증 (1개 모델당 1개의 ConfigName만 허용, 하지만 여러 ConfigCode 가능)
                    foreach (var existingItem in tempItems)
                    {
                        if (!string.IsNullOrEmpty(mbom.ConfigName) && existingItem.ConfigName == mbom.ConfigName)
                        {
                            string duplicateMessage = gMC.Language == eLanguage.Korean
                                ? $"Config Name '{mbom.ConfigName}'이 중복됩니다. (행 {i + 1})"
                                : $"Duplicate Config Name '{mbom.ConfigName}' found at row {i + 1}";
                            gUtil.MsgBox(duplicateMessage, 0, TitleType.MsgCaution, FormType.Modal, BtnType.OkOnly);

                            dgv_MBOM.CurrentCell = dgv_MBOM.Rows[i].Cells["ConfigName"];
                            return;
                        }
                    }

                    // ConfigCode 길이 검증
                    if (!string.IsNullOrEmpty(mbom.ConfigCode) && mbom.ConfigCode.Length > gDevice.ConfigCodeLength)
                    {
                        string lengthMessage = gMC.Language == eLanguage.Korean
                            ? $"Config Code는 {gDevice.ConfigCodeLength}자를 초과할 수 없습니다. (행 {i + 1})"
                            : $"Config Code cannot exceed {gDevice.ConfigCodeLength} characters. (Row {i + 1})";
                        gUtil.MsgBox(lengthMessage, 0, TitleType.MsgCaution, FormType.Modal, BtnType.OkOnly);

                        dgv_MBOM.CurrentCell = dgv_MBOM.Rows[i].Cells["ConfigCode"];
                        return;
                    }

                    // ID 값 검증
                    string[] idFields = { "LENSID1", "LENSID2", "VCMID1", "VCMID2", "FILTERID1", "FILTERID2", "FLEXID1", "FLEXID2", "STIFFENERID1", "STIFFENERID2" };
                    foreach (string fieldName in idFields)
                    {
                        string originalValue = row.Cells[fieldName].Value?.ToString() ?? string.Empty;
                        string cleanedValue = CleanIDValue(originalValue);

                        if (!string.IsNullOrEmpty(originalValue) && originalValue != cleanedValue)
                        {
                            string cleanMessage = gMC.Language == eLanguage.Korean
                                ? $"{fieldName}에 유효하지 않은 문자가 포함되어 있습니다. (행 {i + 1})\n원본: '{originalValue}'\n정리됨: '{cleanedValue}'"
                                : $"Invalid characters found in {fieldName} at row {i + 1}.\nOriginal: '{originalValue}'\nCleaned: '{cleanedValue}'";

                            gUtil.MsgBox(cleanMessage + "\n\n정리된 값으로 저장하시겠습니까?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);
                            if (!gMsg.MsgOk)
                            {
                                dgv_MBOM.CurrentCell = dgv_MBOM.Rows[i].Cells[fieldName];
                                return;
                            }
                        }
                    }

                    tempItems.Add(mbom);
                }

                gMBOM.Items.Clear();
                gMBOM.Items.AddRange(tempItems);

                gMBOM.SaveToXml();
                string successMessage = gMC.Language == eLanguage.Korean ? "저장되었습니다." : "Saved successfully.";
                gUtil.MsgBox(successMessage, 0, TitleType.MsgCaution, FormType.Modal, BtnType.OkOnly);
            }
            catch (Exception ex)
            {
                string errorMessage = gMC.Language == eLanguage.Korean ? $"저장 실패: {ex.Message}" : $"Save failed: {ex.Message}";
                gUtil.MsgBox(errorMessage, 0, TitleType.MsgCaution, FormType.Modal, BtnType.OkOnly);
            }
        }


        private void btn_Add_Click(object sender, EventArgs e)
        {
            dgv_MBOM.Rows.Add(false, "", "", "", "", "", "", "", "", "", "", "", "");
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (dgv_MBOM.SelectedRows.Count == 0)
            {
                string message = gMC.Language == eLanguage.Korean ? "삭제할 항목을 선택하세요." : "Please select an item to delete.";
                gUtil.MsgBox(message, 0, TitleType.MsgCaution, FormType.Modal, BtnType.OkOnly);
                return;
            }

            string confirmMessage = gMC.Language == eLanguage.Korean ? "선택한 항목을 삭제하시겠습니까?" : "Do you want to delete the selected item?";
            gUtil.MsgBox(confirmMessage, 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
            if (gMsg.MsgOk)
            {
                dgv_MBOM.Rows.RemoveAt(dgv_MBOM.SelectedRows[0].Index);
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            SaveData();
        }

        private void btn_Return_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmMBOM_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void frmMBOM_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        #region DataGridView 설정

        /// <summary>
        /// DataGridView의 편집 모드 및 이벤트를 설정합니다.
        /// 한 번 클릭으로 텍스트 편집이 가능하도록 구성합니다.
        /// </summary>
        private void SetupDataGridView()
        {
            dgv_MBOM.EditMode = DataGridViewEditMode.EditOnEnter;
            dgv_MBOM.CellClick += dgv_MBOM_CellClick;
        }

        /// <summary>
        /// 셀 클릭 시 텍스트 박스 셀의 경우 즉시 편집 모드로 진입합니다.
        /// </summary>
        /// <param name="sender">이벤트 발생자</param>
        /// <param name="e">셀 클릭 이벤트 인수</param>
        private void dgv_MBOM_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                DataGridViewCell cell = dgv_MBOM.Rows[e.RowIndex].Cells[e.ColumnIndex];
                if (cell.GetType() == typeof(DataGridViewTextBoxCell))
                {
                    dgv_MBOM.BeginEdit(true);
                }
            }
        }

        #endregion

        #region ID 값 검증

        /// <summary>
        /// ID 값을 정리하여 유효한 형태로 변환합니다.
        /// 공백, 탭, 개행문자를 제거하고 대문자로 변환하여 반환합니다.
        /// </summary>
        /// <param name="value">정리할 ID 값</param>
        /// <returns>정리된 ID 값 (대문자)</returns>
        private string CleanIDValue(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            string cleaned = value.Trim().Replace("\t", "").Replace("\n", "").Replace("\r", "");

            while (cleaned.Contains("  "))
            {
                cleaned = cleaned.Replace("  ", " ");
            }
            cleaned = cleaned.Replace(" ", "");

            return cleaned.ToUpper();
        }

        #endregion

        /// <summary>
        /// 현재 언어 설정에 따라 폼의 텍스트를 업데이트합니다.
        /// </summary>
        private void UpdateLanguage()
        {
            if (gMC.Language == eLanguage.English)
            {
                this.Text = "MBOM Management";
                grp_MBOMList.Text = "MBOM List";
                lbl_MBOMInfo.Text = "※ Only Value items in the ID array are compared.";
                btn_Add.Text = "Add";
                btn_Delete.Text = "Delete";
                btn_Save.Text = "Save";
                btn_Return.Text = "Close";

                dgv_MBOM.Columns["Use"].HeaderText = "Use";
                dgv_MBOM.Columns["ConfigCode"].HeaderText = "Config Code";
                dgv_MBOM.Columns["ConfigName"].HeaderText = "Config Name";
                dgv_MBOM.Columns["LENSID1"].HeaderText = "LENS ID [1]";
                dgv_MBOM.Columns["LENSID2"].HeaderText = "LENS ID [2]";
                dgv_MBOM.Columns["VCMID1"].HeaderText = "VCM ID [1]";
                dgv_MBOM.Columns["VCMID2"].HeaderText = "VCM ID [2]";
                dgv_MBOM.Columns["FILTERID1"].HeaderText = "FILTER ID [1]";
                dgv_MBOM.Columns["FILTERID2"].HeaderText = "FILTER ID [2]";
                dgv_MBOM.Columns["FLEXID1"].HeaderText = "FLEX ID [1]";
                dgv_MBOM.Columns["FLEXID2"].HeaderText = "FLEX ID [2]";
                dgv_MBOM.Columns["STIFFENERID1"].HeaderText = "STIFFENER ID [1]";
                dgv_MBOM.Columns["STIFFENERID2"].HeaderText = "STIFFENER ID [2]";
            }
            else
            {
                this.Text = "MBOM 관리";
                grp_MBOMList.Text = "MBOM 리스트";
                lbl_MBOMInfo.Text = "※ ID 배열 중에 있는 항목만 비교합니다.";
                btn_Add.Text = "추가";
                btn_Delete.Text = "삭제";
                btn_Save.Text = "저장";
                btn_Return.Text = "닫기";

                dgv_MBOM.Columns["Use"].HeaderText = "사용";
                dgv_MBOM.Columns["ConfigCode"].HeaderText = "Config Code";
                dgv_MBOM.Columns["ConfigName"].HeaderText = "Config Name";
                dgv_MBOM.Columns["LENSID1"].HeaderText = "LENS ID [1]";
                dgv_MBOM.Columns["LENSID2"].HeaderText = "LENS ID [2]";
                dgv_MBOM.Columns["VCMID1"].HeaderText = "VCM ID [1]";
                dgv_MBOM.Columns["VCMID2"].HeaderText = "VCM ID [2]";
                dgv_MBOM.Columns["FILTERID1"].HeaderText = "FILTER ID [1]";
                dgv_MBOM.Columns["FILTERID2"].HeaderText = "FILTER ID [2]";
                dgv_MBOM.Columns["FLEXID1"].HeaderText = "FLEX ID [1]";
                dgv_MBOM.Columns["FLEXID2"].HeaderText = "FLEX ID [2]";
                dgv_MBOM.Columns["STIFFENERID1"].HeaderText = "STIFFENER ID [1]";
                dgv_MBOM.Columns["STIFFENERID2"].HeaderText = "STIFFENER ID [2]";
            }
        }

        /// <summary>
        /// MBOM 데이터의 변경 사항을 추적하여 로그에 기록합니다.
        /// 기존 데이터와 현재 DataGridView의 데이터를 비교하여 추가, 수정, 삭제된 항목을 식별합니다.
        /// </summary>
        public void ParameterChangeLog()
        {
            try
            {
                var existingItems = new Dictionary<string, MBOM>();
                foreach (var item in gMBOM.Items)
                {
                    existingItems[item.ConfigCode] = item;
                }

                foreach (DataGridViewRow row in dgv_MBOM.Rows)
                {
                    if (row.IsNewRow) continue;

                    string configCode = row.Cells["ConfigCode"].Value?.ToString() ?? string.Empty;
                    if (string.IsNullOrEmpty(configCode)) continue;

                    bool newUse = Convert.ToBoolean(row.Cells["Use"].Value ?? false);
                    string newConfigName = row.Cells["ConfigName"].Value?.ToString() ?? string.Empty;
                    string newLensId1 = row.Cells["LENSID1"].Value?.ToString() ?? string.Empty;
                    string newLensId2 = row.Cells["LENSID2"].Value?.ToString() ?? string.Empty;
                    string newVcmId1 = row.Cells["VCMID1"].Value?.ToString() ?? string.Empty;
                    string newVcmId2 = row.Cells["VCMID2"].Value?.ToString() ?? string.Empty;
                    string newFilterId1 = row.Cells["FILTERID1"].Value?.ToString() ?? string.Empty;
                    string newFilterId2 = row.Cells["FILTERID2"].Value?.ToString() ?? string.Empty;
                    string newFlexId1 = row.Cells["FLEXID1"].Value?.ToString() ?? string.Empty;
                    string newFlexId2 = row.Cells["FLEXID2"].Value?.ToString() ?? string.Empty;
                    string newStiffenerId1 = row.Cells["STIFFENERID1"].Value?.ToString() ?? string.Empty;
                    string newStiffenerId2 = row.Cells["STIFFENERID2"].Value?.ToString() ?? string.Empty;

                    if (existingItems.ContainsKey(configCode))
                    {
                        var existing = existingItems[configCode];

                        if (existing.Use != newUse)
                            gData.SaveParameterChangeLog($"[MBOM] {configCode} Use : {existing.Use} -> {newUse}");

                        if (existing.ConfigName != newConfigName)
                            gData.SaveParameterChangeLog($"[MBOM] {configCode} ConfigName : {existing.ConfigName} -> {newConfigName}");

                        if (existing.LENSID[0] != newLensId1)
                            gData.SaveParameterChangeLog($"[MBOM] {configCode} LENSID1 : {existing.LENSID[0]} -> {newLensId1}");

                        if (existing.LENSID[1] != newLensId2)
                            gData.SaveParameterChangeLog($"[MBOM] {configCode} LENSID2 : {existing.LENSID[1]} -> {newLensId2}");

                        if (existing.VCMID[0] != newVcmId1)
                            gData.SaveParameterChangeLog($"[MBOM] {configCode} VCMID1 : {existing.VCMID[0]} -> {newVcmId1}");

                        if (existing.VCMID[1] != newVcmId2)
                            gData.SaveParameterChangeLog($"[MBOM] {configCode} VCMID2 : {existing.VCMID[1]} -> {newVcmId2}");

                        if (existing.FILTERID[0] != newFilterId1)
                            gData.SaveParameterChangeLog($"[MBOM] {configCode} FILTERID1 : {existing.FILTERID[0]} -> {newFilterId1}");

                        if (existing.FILTERID[1] != newFilterId2)
                            gData.SaveParameterChangeLog($"[MBOM] {configCode} FILTERID2 : {existing.FILTERID[1]} -> {newFilterId2}");

                        if (existing.FLEXID[0] != newFlexId1)
                            gData.SaveParameterChangeLog($"[MBOM] {configCode} FLEXID1 : {existing.FLEXID[0]} -> {newFlexId1}");

                        if (existing.FLEXID[1] != newFlexId2)
                            gData.SaveParameterChangeLog($"[MBOM] {configCode} FLEXID2 : {existing.FLEXID[1]} -> {newFlexId2}");

                        if (existing.STIFFENERID[0] != newStiffenerId1)
                            gData.SaveParameterChangeLog($"[MBOM] {configCode} STIFFENERID1 : {existing.STIFFENERID[0]} -> {newStiffenerId1}");

                        if (existing.STIFFENERID[1] != newStiffenerId2)
                            gData.SaveParameterChangeLog($"[MBOM] {configCode} STIFFENERID2 : {existing.STIFFENERID[1]} -> {newStiffenerId2}");
                    }
                    else
                    {
                        gData.SaveParameterChangeLog($"[MBOM] {configCode} Added - Use:{newUse}, LENS:{newLensId1}/{newLensId2}, VCM:{newVcmId1}/{newVcmId2}");
                    }
                }

                foreach (var existing in gMBOM.Items)
                {
                    bool found = false;
                    foreach (DataGridViewRow row in dgv_MBOM.Rows)
                    {
                        if (row.IsNewRow) continue;
                        string configCode = row.Cells["ConfigCode"].Value?.ToString() ?? string.Empty;
                        if (configCode == existing.ConfigCode)
                        {
                            found = true;
                            break;
                        }
                    }
                    if (!found)
                    {
                        gData.SaveParameterChangeLog($"[MBOM] {existing.ConfigCode} Deleted");
                    }
                }
            }
            catch (Exception ex)
            {
                gData.SaveLog($"MBOM Parameter Change Log Error: {ex.Message}");
            }
        }
    }
}