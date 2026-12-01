# PLAN-045 실행 증거

- 대상: [PLAN-045](../../PLAN-045-prototype-prefab-authoring.md), [TECH-023](../../../decisions/TECH-023-prototype-prefab-authoring.md).
- 2026-12-01 / Windows / Unity 6000.3.27f1 / CLI 1.0.0 / Pipeline 0.9.1-exp.1 / Test Framework 1.6.0.
- 기존 Editor 프로세스 없음 확인 후 같은 버전으로 열었다. 기존 Android 대상은 유지했으며 PC Editor에서 검수했다. 빌드·플랫폼 변경·패키지 설치는 하지 않았다.

## 결과

| 항목 | 증거 | 결과 |
| --- | --- | --- |
| 컴파일·참조 | [에셋/설정](run-001/assets-and-settings.json), [최종 Editor 상태](run-001/editor-status-final.json) | 컴파일 완료, 새 SO/프리팹/씬 로드, Diagnostics 빌드 목록 제외 |
| Edit Mode | [run-001](run-001/editmode-results.json) | 6/6 통과, 실패·건너뜀 0 |
| Play Mode, Domain Reload 비활성 | [run-001](run-001/playmode-results.json) | 3/3 통과, 실패·건너뜀 0 |
| Play Mode, Domain Reload 활성 | [run-002](run-002/playmode-results.json) | 3/3 통과, 실패·건너뜀 0 |
| 실제 Prefab Mode 편집 | [메뉴 실행](run-001/prefab-editing.json), [Editor 로그](run-001/editor-log.txt) | 기준점 편집→새 인스턴스 반영, 공용 말풍선 크기 편집→두 인스턴스 반영 후 원복 |
| 화면·비율 | [크기 검토](run-001/scale-review.md) | 실제 두 해상도, UI 포함/제외, A/B 비교 준비 |
| 동작·시간 | [동작 검토](run-001/animation-review.md) | 대기/작업 프레임 증가와 정지/재개, 논리 상태 불변 |
| 보존·복원 | [환경 복원](run-001/environment-restoration.md), [파일 비교](run-001/preserved-files.json) | 원본 아트·기존 폰트 변경·설정 보존 |
| 문서 검사 | [최종 검사](run-001/agent-docs-validation.txt) | 기존 PLAN-001~043 링크 오류 213건과 신규 오류 구분 |

## 실행과 편집 방법

1. Unity 메뉴 `Tools > Doom Inc > Authoring > Open Preview Scene`을 연다. 미저장 씬이 있으면 먼저 사용자가 저장/폐기를 결정해야 하므로 도구는 전환을 거절한다.
2. Play에서 Static / Idle / Work / Pause·Resume / Scale A·B / Hide UI를 사용한다. 숨긴 UI는 H로 복구한다. 이 화면의 Work는 실제 생산을 수행하지 않는다.
3. Project에서 `Assets/Prefabs/Creature/MintCreature.prefab` 또는 `Assets/Prefabs/Facility/CultivationFacility.prefab`을 Prefab Mode로 연다. View의 Definition을 열어 밸런스를 편집하고 Visual 자식으로 외형 크기를 조정한다.
4. 개체 말풍선 위치는 `SpeechBubbleAnchor`, 내부 배치는 `Assets/Prefabs/UI/SpeechBubble/Temp_SpeechBubble.prefab`에서 조정한다.
5. `Create Missing Sample Assets`는 누락 에셋 생성용이며 기존 편집을 초기화하지 않는다. `Verify Prefab Editing`은 검수용 시험 편집 후 원래 값을 복원한다.

```powershell
$projectPath = Join-Path (Get-Location) 'UnityProject'
unity command script recompile --project-path $projectPath --json
unity command script recompile_status --project-path $projectPath --json
unity command test run --mode editor --filter DoomInc.Tests.PrefabAuthoringTests --project-path $projectPath --json
unity command editor invoke_menu --path 'Tools/Doom Inc/Authoring/Open Preview Scene' --project-path $projectPath --json
unity command test run --mode playmode --filter DoomInc.Tests.PrefabAuthoringPlayModeTests --async_tests true --project-path $projectPath --json
unity command test status --project-path $projectPath --json
```

다음 검수는 `run-003` 이후 별도 경로에 기록한다. Editor 도구의 최초 캡처 경로는 run-001이며 이미 존재하는 파일을 덮어쓰지 않는다. 재검수에서는 새 실행 경로를 지정하도록 도구를 조정한다.

## 미확정·미검증

기능·기술 검증은 완료했다. 새 기획의 최종 시점·픽셀 규격·표시 비율·배경/자연광 적합성과 사용자 시각 승인은 대기다. 현재 신규 Sprite 요청은 없고 기존 제공 아트를 변경 없이 사용했다. 임시 말풍선과 사람 기준 도형은 정식 제품 아트가 아니다. 전체 게임, 저장 IO, 실제 배양·작업, 전 방향 이동, 빌드와 고부하는 미검증이다.
