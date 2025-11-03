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
            Revision.Append("Ver.6.3.53 SY Lee" + Environment.NewLine);
            Revision.Append("파라미터 변경 CSV 저장 추가 - Added parameter change CSV save" + Environment.NewLine);
            Revision.Append("인라인 시퀀스 Ver 44로 복원 - Restore Inline Sequence to Ver 44 " + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.52 SY Lee" + Environment.NewLine);
            Revision.Append("MBOM 중복 체크 로직 수정 (ConfigCode → ConfigName) - Fixed MBOM duplicate check logic (ConfigCode → ConfigName)" + Environment.NewLine);
            Revision.Append("MBOM ON/OFF 권한 제어 추가 (OP 레벨 제한) - Added MBOM ON/OFF permission control (OP level restriction)" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.51 SY Lee" + Environment.NewLine);
            Revision.Append("MBOM Config Name 기능 추가 - Added MBOM Config Name function" + Environment.NewLine);
            Revision.Append("LOT ID 기반 MBOM 자동 검색 - LOT ID based MBOM automatic search" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.50 SY Lee" + Environment.NewLine);
            Revision.Append("레이저 타입 추가(키엔스) - Add laser type (keyence)" + Environment.NewLine);
            Revision.Append("MBOM 검사 기능 추가 - Added MBOM inspection function" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.49 SY Lee" + Environment.NewLine);
            Revision.Append("설비 정지 IDLE 보고 수정 - Modifying Facility Stop IDLE Reporting" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.48 SH Oh" + Environment.NewLine);
            Revision.Append("UPH 저하 문제. 메모리 누수 수정 - fix Memory Leak" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.47 SY Lee" + Environment.NewLine);       
            Revision.Append("CheckLotID 화면 바코드 스캔 후 자동 커서 이동 - Auto cursor movement after barcode scan in CheckLotID screen" + Environment.NewLine);
            Revision.Append("마킹 비전 바코드 검사 실패 알람 조건 수정 - Fix marking vision barcode inspection fail alarm condition" + Environment.NewLine);
          
            Revision.Append("Ver.6.3.46 SH Oh" + Environment.NewLine);
            Revision.Append("UPH 저하 문제. 코그넥스 에지 라인 검사 메모리 누수 해결 - Cognex Edge Line Inspection Memory Leak Resolution" + Environment.NewLine);
            Revision.Append("NEW 설비 상태 보고 사용시 LOT END IdleStarved MES 보고 - New facility status report LOT END IdleStarved MES report when using " + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.45 SY Lee" + Environment.NewLine);
            Revision.Append("셔틀 로딩 위치 확인 후 LOT END - LOT END after checking shuttle loading location" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.44 SY Lee" + Environment.NewLine);
            Revision.Append("MES 통신 규격 변경 (10102→10108) - Change MES Communication Specification (10102→10108)" + Environment.NewLine);
            Revision.Append("LOT scan/수신 시 상태 변경 (Idle→IdleStarved) - Change state during LOT scan/receive (Idle→IdleStarved)" + Environment.NewLine);
            Revision.Append("마킹 완료 신호 NG 시 NG 보고 없이 에러 만 발생 - Marked signal NG causes only error without NG report" + Environment.NewLine);
            Revision.Append("카메라 Grab 이벤트 수신 처리 수정 - Modifying Camera Grab Event Receipt Processing" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.43 SY Lee" + Environment.NewLine);
            Revision.Append("NECK 인라인 작업시 LOT 섞임 방지- Prevent LOT mixing during NECK inline operation" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.42 SY Lee" + Environment.NewLine);
            Revision.Append("카메라 Grab 이벤트 수신 처리 수정 - Modifying Camera Grab Event Receipt Processing" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.41 SY Lee" + Environment.NewLine);
            Revision.Append("UPH 저하 문제 해결 - 비전 처리 최적화 - Solve UPH degradation issue - Vision processing optimization" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.40 SY Lee" + Environment.NewLine);
            Revision.Append("마킹 데이터 검색 로직 성능 개선(List -> Dictionary) - Improved marking data search logic performance (List -> Dictionary)" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.39 SY Lee" + Environment.NewLine);
            Revision.Append("인라인 모드 정상 시작 시 Lot ID 팝업 제거 - Remove Lot ID popup during normal start in inline mode" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.38 SY Lee" + Environment.NewLine);
            Revision.Append("일반 모드 START 시 Lot ID 확인 팝업 추가, 인라인 모드 Lot 혼합 방지 - Add Lot ID popup for normal mode, prevent lot mixing in inline mode" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.37 SY Lee" + Environment.NewLine);
            Revision.Append("커버 트레이 기능 수정- Modify Cover Tray Out" + Environment.NewLine);
            Revision.Append("치수 결과 오프셋 X2, Y2 저장 오류 수정 - Dimension result offset X2, Y2 storage error correction" + Environment.NewLine);
            Revision.Append("NECK 인라인 작업시 LOT 섞임 방지- Prevent LOT mixing during NECK inline operation" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.36 SY Lee" + Environment.NewLine);
            Revision.Append("LOT 수신 시 모듈 이미지 삭제 수정 - Modifying module image deletion on LOT reception" + Environment.NewLine);
            Revision.Append("InlineComplete 상태 및 로더 트레이 유무 확인하여 LOT 섞임 문제 방지 - Prevents lot mixing by verifying 'InlineComplete' status and tray presence at the loader" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.35 SY Lee" + Environment.NewLine);
            Revision.Append("AlphaMotion_MotionNet IO 수정 - Modify AlphaMotion_MotionNet I/O" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.34 SY Lee" + Environment.NewLine);
            Revision.Append("ADMIN 상태에서도 자동 도어 인터락 동작" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.33 SY Lee" + Environment.NewLine);
            Revision.Append("메인화면 디코딩 문자 짤림 개선(Max 25 문자) - Main screen marking module ID text truncation improvement(Max 25 Text)" + Environment.NewLine);
            Revision.Append("LAS LOG 저장 순서 변경(Coordinate -> 시간) - Change the order of LAS LOG storage (Cordinate -> Time) " + Environment.NewLine);
            Revision.Append("트레이 배출 시 미 작업 모듈 EMPTY로 MES 보고 - Report MES to pre-operation module EMPTY at tray Out " + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.32 SY Lee" + Environment.NewLine);
            Revision.Append("SetEquipmentStateChange 수정 - Modify SetEquipmentStateChange + Environment.NewLine" + Environment.NewLine);
            Revision.Append("LOT 수신시 메인화면 모듈 이미지 삭제 - Delete main screen module image when LOT is Receive " + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.31 SY Lee" + Environment.NewLine);
            Revision.Append("LOT 완공시 메인화면 모듈 이미지 삭제 - Delete main screen module image when LOT is completed " + Environment.NewLine);
            Revision.Append("LOT END시 NECK에 바코드 데이타 전송 기능 수정 - Modifying the capability of sending barcode data to NECK during LOT END " + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.30 SY Lee" + Environment.NewLine);
            Revision.Append("L 패턴 검사 알람 미 발생 수정 - Correct L Pattern Examination Alarm No Occurrence" + Environment.NewLine);
            Revision.Append("CheckLotID 로그 추가 - Add CheckLotID Logs" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.29 SY Lee" + Environment.NewLine);
            Revision.Append("LOT END시 NECK에 바코드 데이타 전송 기능 수정 - Modifying the capability of sending barcode data to NECK during LOT END " + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.28 SY Lee" + Environment.NewLine);
            Revision.Append("레이저 마킹 종료 알람 발생 오류 수정 72 - > 32 " + Environment.NewLine);
            Revision.Append("바코드 각도 계산 시 외곽 사각형 라인 기준으로 변경 " + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.27 SY Lee" + Environment.NewLine);
            Revision.Append("LOT END시 NECK에 바코드 데이타 전송 기능 추가 " + Environment.NewLine);
            Revision.Append("커버 트레이 제거 기능 추가 " + Environment.NewLine);
            Revision.Append("셔틀 홈 구동시 트레이 감지 삭제 " + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.26 SY Lee" + Environment.NewLine);
            Revision.Append("LOT ID 수신 보완 - Modify LOT Recieve " + Environment.NewLine);
            Revision.Append("메인 화면 프로그램 버전 안 보이도록 수정 - Modify Visible Program Version " + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.25 SY Lee" + Environment.NewLine);
            Revision.Append("AutoAutoRunLotIDCompare 발생 조건 수정 및 추가 - Modify AutoAutoRunLotIDCompare Pop-Up " + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.24 SY Lee" + Environment.NewLine);
            Revision.Append("LASLOG 모듈 저장 시간 수정 -  Modify LASLOG Save Module Time" + Environment.NewLine);
            Revision.Append("Tray Pocket ID EMPTY 보고 수정 -  Modify Tray Pocket ID EMPTY" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.23 SY Lee" + Environment.NewLine);
            Revision.Append("Align 이미지 저장 버그 수정 -  Modify Save Align Saveimage" + Environment.NewLine);
            Revision.Append("SaveMarkingResult 저장 시간 수정 -  Modify SaveMarkingResult" + Environment.NewLine);
            Revision.Append("Offline Lot 작업 후 Online 전환시 자동으로 Offline 작업 LOT 취소 -  Automatically cancel offline job LOT when switching Online after Offline Lot job" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.22 SY Lee" + Environment.NewLine);
            Revision.Append("LOT END될 경우 셔틀 트레이 로더로 이동 -  Move to shuttle tray loader if LOT END" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.21 Sh OH" + Environment.NewLine);
            Revision.Append("X2,Y2 옵션 미사용 시 검사 안함 -  X2,Y2 option not checked when not used" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.20 SY Lee" + Environment.NewLine);
            Revision.Append("메인 트레이 배출 수정" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.19 SY Lee" + Environment.NewLine);
            Revision.Append("로그 번들 갯수 수정 - Modify Bundle Count Log" + Environment.NewLine);
            Revision.Append("LOT 완료 수정 - Modify LOT END" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.18 SY Lee" + Environment.NewLine);
            Revision.Append("2번들 대기 수정 - Modify 2Bundle" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.17 SY Lee" + Environment.NewLine);
            Revision.Append("잔량 체크 후 장비 정지 사용 옵션 추가 - Add option to use equipment stop after checking the remaining capacity " + Environment.NewLine);
            Revision.Append("셔틀 트레이 ID 검사 알람 발생 후 자동 배출 - Automatic eject after Shuttle tray ID alarm is triggered" + Environment.NewLine);
            Revision.Append("잔량 체크 개별 선택으로 변경 - Change Remaining Check to Individual Selection" + Environment.NewLine);
            Revision.Append("만재 센서 알람 번호 수정 - Modifying Manjae Sensor Alarm Number" + Environment.NewLine);
            Revision.Append("Neck Inline 연속 Lot 작업 수정 - Modify Neck Inline Continuous Lot Job" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.16 SY Lee" + Environment.NewLine);
            Revision.Append("알람 발생 후 트레이 배출 시 LOT ID 비교 팝업 삭제 -Delete LOT ID comparison pop-up when tray is discharged after alarm " + Environment.NewLine);
            Revision.Append("LOT시작 후 미 마킹이 있고, 트레이가 없을 경우 알람 발생 추가(1번들) - If there is unmarked after LOT start, and there is no tray, add alarm (No.1) " + Environment.NewLine);
            Revision.Append("LOT 작업 중 신규 LOT 받지 않음 - Do not receive new LOT during LOT operation" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.15 SY Lee" + Environment.NewLine);
            Revision.Append("알람 63번 삭제 - Delete Alaram 63 " + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.14 SY Lee" + Environment.NewLine);
            Revision.Append("Dry Run일 경우 레이저 사용 안 하도록 수정 - Edit Dry Run Use Laser" + Environment.NewLine);
            Revision.Append("Neck Inline 사용시 재 가동 불가 수정 - Edit Starting again  Neck Inline Problems" + Environment.NewLine);

            Revision.Append("Ver.6.3.13 SY Lee" + Environment.NewLine);
            Revision.Append("Tray ID MES 알람 버그 수정  - Edit Tray ID MES TRAY_ID_CONFIRM Alarm" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.12 SY Lee" + Environment.NewLine);
            Revision.Append("조명 관련 버그 수정  - Edit Light Controller Problems" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.11 SY Lee" + Environment.NewLine);
            Revision.Append("모듈 제품 감지 딜레이 추가  - ADD Module Detect Delay" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.10 SY Lee" + Environment.NewLine);
            Revision.Append("SaveLASLOG 수정 - Edit SaveLASLOG " + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.9 SY Lee" + Environment.NewLine);
            Revision.Append("누름바 알람 상시 확인 - Always check the press bar alarm " + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.8 SY Lee" + Environment.NewLine);
            Revision.Append("가동 시 LOT ID 비교 사용 오프라인 사용 가능 - Use LOT ID comparison when up and running Off-line enabled" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.7 SY Lee" + Environment.NewLine);
            Revision.Append("잔량 체크 후 장비 정지 사용 옵션 추가 - Add option to use equipment stop after checking the remaining capacity " + Environment.NewLine);
            Revision.Append("셔틀 트레이 ID 검사 알람 발생 후 자동 배출 - Automatic eject after Shuttle tray ID alarm is triggered" + Environment.NewLine);
            Revision.Append("잔량 체크 개별 선택으로 변경 - Change Remaining Check to Individual Selection" + Environment.NewLine);
            Revision.Append("만재 센서 알람 번호 수정 - Modifying Manjae Sensor Alarm Number" + Environment.NewLine);
            Revision.Append("Neck Inline 연속 Lot 작업 수정 - Modify Neck Inline Continuous Lot Job" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.6 SY Lee" + Environment.NewLine);
            Revision.Append("Neck Inline  RECEIVEREADY and Get Tray Modify" + Environment.NewLine);
            Revision.Append("Already Mark Fail Modify" + Environment.NewLine);
            Revision.Append("Tray Out Modify" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.5 SY Lee" + Environment.NewLine);
            Revision.Append("잔류 체크 사용 후 메세지 팝업 및 부저 1번 발생" + Environment.NewLine);
            Revision.Append("Main화면 Lot Info 복사 기능 추가" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.4" + Environment.NewLine);
            Revision.Append("Window7 PLMM 설비 기준(X, Y, XR, YB) 로 수정 예정 - Modified to Window7 PLMM facility standard(X, Y, XR, YB)" + Environment.NewLine);
            Revision.Append("LG 마크 선택 시, Idle 기존 상태 유지▶ When selecting LG mark, maintain existing status of Idle" + Environment.NewLine);
            Revision.Append("Align 진행 시, NG 발생하면 Retry 후 자동시작 / Stop / 트레이 배출 로 수정 예정 - During alignment, if NG occurs, auto start after Retry / Stop / tray discharge path modification" + Environment.NewLine);
            Revision.Append("마킹 후 비전검사 진행 시, NG 발생하면 비전 재시도 / 트레이 배출 로 수정 예정 - When conducting vision inspection after marking, if NG occurs, re - attempt vision / modify tray drain path" + Environment.NewLine);
            Revision.Append("트레이 배출을 누를시, 멈춤이 아니라 다음트레이 끌고 오는 동작 삭제 - When pressing the tray drain, delete the action of dragging the next tray rather than stopping" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.3" + Environment.NewLine);
            Revision.Append("Neck Inline Sequence - 넥인라인 수정" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.2" + Environment.NewLine);
            Revision.Append("Modifying dry run without MES - 무전산 시 드라이런 수정" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.1" + Environment.NewLine);
            Revision.Append("Modifying the Main Screen Tray Module Image - 메인 화면 트레이 모듈 이미지 수정" + Environment.NewLine);
            Revision.Append("Add LOT ID check pop-up window when Auto Run - 가동 시 LOT ID 체크 팝업 창 추가" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            Revision.Append("Ver.6.3.0 SH Oh" + Environment.NewLine);
            Revision.Append("Create program - 프로그램 작성" + Environment.NewLine);
            Revision.Append(Environment.NewLine);

            return Revision.ToString();
        }
    }
}