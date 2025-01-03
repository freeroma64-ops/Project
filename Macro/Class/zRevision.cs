using System;
using System.Text;

namespace Macro
{
    public class Revision
    {
        public string GetTitle()
        {
            StringBuilder Title = new StringBuilder();
            Title.Append("== Program Revision History ==" + Environment.NewLine);

            return Title.ToString();
        }
        public string GetHistory()
        {
            StringBuilder Revision = new StringBuilder();

            Revision.Append("Ver.6.3.0 SH Oh" + Environment.NewLine);
            Revision.Append("Create program - 프로그램 작성" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.1 SH Oh" + Environment.NewLine);
            Revision.Append("Modifying the Main Screen Tray Module Image - 메인 화면 트레이 모듈 이미지 수정" + Environment.NewLine);
            Revision.Append("Add LOT ID check pop-up window when Auto Run - 가동 시 LOT ID 체크 팝업 창 추가" + Environment.NewLine);

            Revision.Append("Ver.6.3.2 SH Oh" + Environment.NewLine);
            Revision.Append("Modifying dry run without MES - 무전산 시 드라이런 수정" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.3 SH Oh" + Environment.NewLine);
            Revision.Append("Neck Inline Sequence - 넥인라인 수정" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            return Revision.ToString();
        }
    }
}