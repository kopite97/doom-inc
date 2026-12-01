# PLAN-047 실행 증거

[실행 PLAN](../../PLAN-047-prototype-first-cultivation.md). 2026-12-02, 프로토타입 4단계 개발 완료. 전체 프로토타입/본편 완료가 아니다.

## 실행과 환경

- Unity 6000.3.27f1 / CLI 1.0.0 / Pipeline 0.9.1-exp.1 / Windows Editor. 설치·업그레이드·빌드·고부하는 실행하지 않았다.
- 시작 제품 씬: `Assets/Scenes/Gameplay/Laboratory/PrototypeLaboratory.unity`. 기존 dirty 씬을 저장한 뒤 `UnityProject/Temp/restore/PLAN-047/PrototypeLaboratory-unsaved-preserved.unity`로 보존했다. 최초 디스크 파일과 Scripts/SO/Prefabs/CSV/Scenes/Fonts/ProjectSettings 및 Git 상태도 같은 복구 루트에 보관했다.
- 기존 미커밋 작업을 유지했다. PLAN-045/046의 프로토타입 기반과 Localization 편집 도구를 사용했다. 구 게임의 Thing/Job/생산/저장 로직은 사용하지 않았다.
- 모든 검수 저장은 `UnityProject/Temp/PLAN-047-Saves/`의 개별 실행 폴더다. 기존 사용자 저장을 지우거나 덮어쓰지 않았다.
- 최종 제품 씬과 독립 `Assets/Scenes/Diagnostics/Cultivation/FirstCultivation.unity` 모두 첫 배양 정의/인간/도구/UI를 참조한다. 검수용 개체를 제품 시작에 추가하지 않는다.

## 기능과 검증

| 검증 | 실제 결과 / 증거 |
| --- | --- |
| Edit Mode 관련 전체 | [run-003](editmode-run-003.json) 66/66. 첫 배양 33건, 기존 월드 관련 33건 |
| 추가 실패 경계 | [run-004](editmode-run-004-edge-final.json) 6/6. 이전 4건 재확인 + 접근 불가능한 가까운 작업 칸 대체 + 실제 원료 소진 후 저장/이동/탄생 2건 추가 |
| Edit Mode 최종 고유 합계 | 68건 통과, 첫 배양 35건 포함. 합계에 재실행 중복을 더하지 않음 |
| Play Mode 최종 | [run-006](playmode-run-006-final.json) 11/11, 첫 배양 3 + 월드 5 + 프리팹 3. 건너뜀 0 |
| Domain Reload off 직접 실행 | [시작](direct-domain-on-start.json), [탄생](direct-domain-on-birth.json)의 실제 `domainReload:false`. 파일명은 on을 시도한 초기 실행명이고 실제 off 결과를 그대로 보존 |
| Domain Reload on 직접 실행 | [설정](domain-on-setting.json) enabled=false/flags=0 후 정상 Play 진입, [최종 결과](direct-domain-on-verified.json) `domainReload:true`, 인간 2/생명체 1/작업량 20 |
| 번역 | ko/en 40개 신규 키와 역전돼 있던 기존 초기화 실패/재시도 2개를 검토 후 가져오기. ValidateImported가 CSV/테이블 일치를 확인 |
| Console/컴파일 | [마지막 콘솔](console-final.json) compilationFailed=false, 현재 consoleErrors=0. 누적 오류는 아래 수정 전 테스트/준비 오류 이력이며 삭제하지 않음 |

사용한 주요 명령은 `unity command script recompile`, `script recompile_status`, `test run --mode editor --filter DoomInc.Tests --async_tests true`, `test run --mode play --filter DoomInc.Tests --async_tests true`, `test status`다. 모든 명령은 `--project-path C:/Dev/Unity/Doom_Inc/UnityProject --json`을 사용했다. 마지막 추가 Edit Mode는 `DoomInc.Tests.Cultivation.FirstCultivationEdgeTests`로 한정했다.

실제 버튼 클릭·선택 이벤트 → 이동/채취 → 원료 10을 한 번 소비 → 20 작업량 → 민트 한 마리를 검증했다. 생성 HP/속도/트레잇 효과와 실제 이동, 독립 상태·SO 보존, 중복 지시, 코스트 예약, 원료 없음/경로 없음/대상 제거·소진/출현 칸 막힘과 회복을 확인했다. A*는 기존 간격·접수/확장 예산을 사용하고 원료 재탐색은 0.5초, 주인공 목적지 판단은 2초다. 개체별 Update를 추가하지 않았다.

저장은 대화 중·지시 전·이동·부분 채취·소비 직후·배양 중·탄생 직전·탄생 후 실제 JSON 왕복으로 확인했다. 마지막 원료 채취와 소비는 같은 논리 명령 안에서 확정되므로 별도의 미소비 전체 원료 상태를 저장 경계로 노출하지 않는다. 이전 스키마 1, 누락/중복 ID·잘못된 능력치/트레잇·소비/소유/작업 단계 모순을 거절한다. 쓰기 실패·백업 확인·5분 자동 저장과 대화 정지 시간 제외도 확인했다.

## 화면 검토

실제 Game View를 고정 해상도로 설정해 Screen Space Overlay를 포함한 PNG를 확인했다. [검수 스크립트](Inspect047.cs)는 공통 명령으로 상태를 만들며 제품 어셈블리에 포함되지 않는다. 화면 캡처는 일시적으로 `Assets/Temp/PLAN-047-Captures/`에 생성한 뒤 이 증거 폴더로 이동했다.

- 한국어 1280×720: [첫 만남](start-ko-1280-final.png), [조수 선택/강조](assistant-ko-1280-final.png), [배양 10/20](cultivating-ko-1280-final.png), [탄생·빠른 발](birth-ko-1280-final.png).
- 영어 1920×1080: [첫 만남 최종](start-en-1920-run-002.png), [배양](cultivating-en-1920-final.png), [탄생](birth-en-1920-final.png).
- 교차 확인: [영어 1280×720](birth-en-1280-final.png), [한국어 1920×1080](birth-ko-1920-final.png).
- 최초 화면 검사에서 인간이 바닥 뒤에 가려지는 문제를 고쳤다. 진행 막대는 sprite 없는 Image에서도 채움 폭이 보이도록 수정했다. 두 번째 검사에서 영어 선택 제목의 높이를 늘리고 새 세션의 이전 알림을 지웠다. 최종 조회에서 TMP overflow 0이었다.
- 시작 0초, 배양 중 약 22.75초/10작업량, 첫 탄생 약 32.75초/20작업량. 고정 0.05초 검수 입력의 예시이며 최종 밸런스나 모든 경로의 보장 시간은 아니다.
- 임시 인간/초상/도구/지면 자재로 기능과 읽기 가능성을 확인했다. 정식 아트의 사용자 시각 승인으로 간주하지 않는다. [6개 정적 Sprite 요청](../../../../UnityProject/Assets/Sprites/Require/PLAN-047/README.md)은 미수령이다.

## 수정 전 실패와 재검증

- 첫 테스트 검색은 아직 새 파일 import/compile 전이라 0건이었다. 통과로 세지 않고 컴파일 후 27/27을 확인한 [run-001](editmode-run-001.json)을 남겼다.
- 씬 준비 도구가 dirty 씬을 거절한 뒤 원래 내용을 저장/복구 사본으로 보존했다. 씬 전환 시 임시 프리팹/정의 참조가 해제되는 문제는 저장 후 AssetDatabase에서 다시 읽도록 수정했다. [첫 Play 실패](playmode-run-001.json) 0/3 → [수정 후](playmode-run-002.json) 3/3.
- [Edit run-002](editmode-run-002.json) 63/64는 기존 비호환 테스트가 스키마 2를 잘못된 버전으로 가정했기 때문이다. 임의의 미지원 버전 999로 바꾸고 실제 스키마 1 거절 테스트는 별도로 유지했다.
- [월드 Play 실패](world-playmode-run-001.json) 4/5는 새 조수 시작 칸과 기존 테스트 생명체 생성 칸이 겹쳤기 때문이다. 빈 검수 칸으로 이동한 후 [run-003](playmode-run-003.json) 11/11. 기존 회귀에서는 새 필수 대화를 마친 뒤 원래 기능을 검사한다.
- 임시 검수 코드의 JsonConvert 이중 참조 오류는 CLR 객체 반환으로 해결했다. domain-on 이름의 초기 시도는 실제 off였으며, enum/설정값을 직접 확인하고 정상 진입한 최종 on 결과만 on 검증으로 사용한다. Play 진입 전 실행한 State 조회의 실패와 reload 중 연결 재수립도 보존했다. 테스트 실행 이름만으로 환경을 판단하지 않았다.

## 복원과 남은 범위

Game View 크기/선택은 [복원 결과](capture-size-restore.json)를 확인했다. Play를 종료하고 runInBackground=false, Enter Play 옵션 enabled=true/flags=1로 돌렸다. 검수 중 변한 MulmaruDynamic과 두 ProjectSettings 파일을 작업 시작 사본으로 복원했다. [파일 차이 목록](environment-file-differences.json)은 복원 전 목록이며 최종 파일 일치는 [환경 검증](environment-final.json)에서 확인한다. [Editor 최종 상태](editor-final.json)와 [씬 상태](scene-final.json), [실제 변경 에셋](changed-assets.json)도 보존했다. 제품 씬은 의도한 변경을 유지하고 dirty=false로 남긴다.

빌드·기기 입력·Android 수명·고부하/할당 성능은 미검증이다. 영어/한국어 데스크톱 Editor 기능과 화면 기준이다. 일반 생명체의 자율 일감/운반/건설은 5단계, 반복 배양은 6단계, 연구/전투/전체 세션 UI는 각 후속 단계다. 기존 과거 PLAN-001~043의 끊어진 링크 213개는 범위 밖이며 전체 문서 검사 통과로 기록하지 않는다.
