using System;
using System.Text;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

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

            Revision.Append("Ver.6.3.1" + Environment.NewLine);
            Revision.Append("Modifying the Main Screen Tray Module Image - 메인 화면 트레이 모듈 이미지 수정" + Environment.NewLine);
            Revision.Append("Add LOT ID check pop-up window when Auto Run - 가동 시 LOT ID 체크 팝업 창 추가" + Environment.NewLine);

            Revision.Append("Ver.6.3.2" + Environment.NewLine);
            Revision.Append("Modifying dry run without MES - 무전산 시 드라이런 수정" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.3" + Environment.NewLine);
            Revision.Append("Neck Inline Sequence - 넥인라인 수정" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

<<<<<<< HEAD
<<<<<<< HEAD
            Revision.Append("Ver.6.3.4" + Environment.NewLine);
=======
            Revision.Append("Ver.6.3.4 SH Oh" + Environment.NewLine);
>>>>>>> 2d263d9901e968179343557bec1d7aef7a2a77a9
=======
            Revision.Append("Ver.6.3.4 SH Oh" + Environment.NewLine);
=======
            Revision.Append("Ver.6.3.4" + Environment.NewLine);
>>>>>>> origin/main
>>>>>>> origin/Edit
            Revision.Append("Window7 PLMM 설비 기준(X, Y, XR, YB) 로 수정 예정 - Modified to Window7 PLMM facility standard(X, Y, XR, YB)" + Environment.NewLine);
            Revision.Append("LG 마크 선택 시, Idle 기존 상태 유지▶ When selecting LG mark, maintain existing status of Idle" + Environment.NewLine);
            Revision.Append("Align 진행 시, NG 발생하면 Retry 후 자동시작 / Stop / 트레이 배출 로 수정 예정 - During alignment, if NG occurs, auto start after Retry / Stop / tray discharge path modification" + Environment.NewLine);
            Revision.Append("마킹 후 비전검사 진행 시, NG 발생하면 비전 재시도 / 트레이 배출 로 수정 예정 - When conducting vision inspection after marking, if NG occurs, re - attempt vision / modify tray drain path" + Environment.NewLine);
            Revision.Append("트레이 배출을 누를시, 멈춤이 아니라 다음트레이 끌고 오는 동작 삭제 - When pressing the tray drain, delete the action of dragging the next tray rather than stopping" + Environment.NewLine);
            Revision.Append(Environment.NewLine);
<<<<<<< HEAD
<<<<<<< HEAD
=======
=======
>>>>>>> origin/Edit

            Revision.Append("Ver.6.3.5 SY Lee" + Environment.NewLine);
            Revision.Append("잔류 체크 사용 후 메세지 팝업 및 부저 1번 발생" + Environment.NewLine);
            Revision.Append("Main화면 Lot Info 복사 기능 추가" + Environment.NewLine);
            Revision.Append(Environment.NewLine);
<<<<<<< HEAD
>>>>>>> 2d263d9901e968179343557bec1d7aef7a2a77a9
=======
=======
>>>>>>> origin/main
>>>>>>> origin/Edit
            return Revision.ToString();
        }
    }
}