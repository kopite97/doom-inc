# 환경 보존·복원

- 시작: 실행 중 Unity Editor 없음. CLI로 6000.3.27f1을 열고 준비 완료 후 제어했다. 시작 중 연결 불가 응답은 임포트·컴파일 완료 후 해소됐다. 버전·패키지·플랫폼을 변경하지 않았다.
- [시작 상태](editor-before.json): Temp_Laboratory 씬, Play 정지, enterPlayModeOptionsEnabled=true, DisableDomainReload, playModeStartScene=null, background=false, Android 대상.
- run-001 Play 검사: Domain Reload 비활성. run-002: enterPlayModeOptionsEnabled=false로 재로드 활성. 두 조건에서 각각 3개 통과.
- [복원 상태](editor-after.json): 원래 씬·Reload 설정·background 복원. EditorSettings는 SaveAssets까지 수행해 파일에도 원래 값을 반영했다. [보존 파일 비교](preserved-files.json)의 모든 항목이 true다.
- [최종 Editor](editor-status-final.json): Play 정지·컴파일 종료. 처음 없던 Editor는 검수 후 열린 상태로 남겨 사용자가 이어서 확인할 수 있게 했다.
- [캡처 크기 복원](capture-restored.json): 원래 선택 index 17, 크기 목록 18개. 새로 추가한 두 해상도만 제거했다. Auto Tick 설정은 변경하지 않았다.
- 기존 MulmaruDynamic.asset 사용자 변경, 두 Sprite PNG와 메타, 패키지 manifest, EditorSettings와 빌드 씬 목록의 해시가 시작 시점과 같다. 기존 SO·프리팹·Gameplay 씬을 저장·수정하지 않았다.
- 시험 SO 값·Prefab Mode 기준점·공용 말풍선 크기는 finally에서 복원했다. 현재 개발 확인값은 코스트 1, 체력 100, 내구도 200이다. 최종 밸런스가 아니다.
- 최초 Pipeline `capture game_view`에 `../docs/...`를 넘긴 호출은 경로 검증에서 거절됐다. [오류 원문](console-errors-history.json)을 보존했다. 이후 고정 Game View와 ScreenCapture의 절대 출력 경로로 기록했다. 최초 생성된 Assets/Temp 캡처는 증거로 복사한 뒤 이번에 생성된 해당 파일·폴더만 AssetDatabase로 제거했다.
- [최종 콘솔](console-final.json)의 현재 오류·경고는 0, compilationFailed=false다. Pipeline 누적 오류 1건은 위 캡처 경로 거절이며 런타임 오류가 아니다. 콘솔을 지워 해결했다고 처리하지 않았다.
- 빌드·Player 컴파일·고부하·게임 저장 IO는 실행하지 않았다. 프레임 관찰은 기능 확인이며 성능 측정이 아니다.
