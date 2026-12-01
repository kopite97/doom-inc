# PLAN-046 실행 증거

- [실행 PLAN](../../PLAN-046-prototype-world-and-spatial-foundation.md)의 구현·검수를 완료했다. [기능·최적화·화면·한계 기록](run-001/review.md)을 먼저 읽는다.
- 시작 환경: Unity 6000.3.27f1, CLI 1.0.0, Pipeline 0.9.1-exp.1. CLI 최신 조회는 1.1.0을 반환했으나 승인 범위의 업그레이드 제외를 유지했다.
- 시작 씬: `Assets/Scenes/Diagnostics/Authoring/PrefabAuthoring.unity`, dirty=false, Play stopped, runInBackground=false. Enter Play options enabled=true, DisableDomainReload. 기존 빌드 타깃 Android 유지.
- 콘솔 기준: cursor 26, session `821e52b20cfb4a08a7d2c9a70a335d4f`; 현재 consoleErrors=0, compilationFailed=false. 과거 누적 error 1건은 앞선 작업 기록이며 지우지 않았다.
- 기존 변경 131개 파일의 복구 사본: `UnityProject/Temp/PLAN-046-Baseline/workspace-before.zip`, 경로·SHA256은 같은 폴더 `manifest.json`. 되돌릴 때 이 작업이 수정한 파일만 원래 상대 경로로 복원하고 새 파일은 변경 목록과 대조한다. 기존 사용자 변경을 Git reset으로 제거하지 않는다.
- 최종 [Edit Mode 33/33](run-001/editmode-lifecycle-final.json), [Play Mode 8/8](run-001/playmode-lifecycle-final.json). [XML](run-001/editmode.xml)은 Pipeline JSON에서 변환한 요약이며 원본 Unity XML은 아니다.
- [직접 Play 반복](run-001/domain-cycles.jsonl), [복구 결과](run-001/save-recovery.json), [기본 비용](run-001/spatial-observations.json), [프레임 할당 관찰](run-001/allocation-observations.json), [환경 복원](run-001/environment-restore.json). 화면은 review의 링크에서 확인한다.
- 초기 실패·수정 후 통과 기록을 보존했다. 빌드·고부하·OS 종료 연결 검증은 실행하지 않았다.
