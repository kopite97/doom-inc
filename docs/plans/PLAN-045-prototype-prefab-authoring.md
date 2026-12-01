---
id: PLAN-045
type: development
status: completed
title: 프로토타입 대표 프리팹과 편집·동작 검증 기반
updated: 2026-12-01
---

# PLAN-045 프로토타입 대표 프리팹과 편집·동작 검증 기반

## 목표

민트색 생명체와 배양시설 각 하나를 새 프리팹으로 구성한다. 게임 전체를 부팅하지 않고 외형·자식 배치·연결된 밸런스 SO를 편집하고, 작은 검수 씬에서 실제 인스턴스·대기/작업 동작·말풍선 기준점을 확인할 수 있게 한다.
이번 PLAN은 2단계의 제작·기술 검증 작업이다. 1단계와 달리 최소 C# 코드·SO·프리팹·검수 씬이 결과물이다. 정식 아트의 새 기획 적합성·최종 픽셀 규격·크기 비율은 사용자 시각 확인과 구분하며 미확정이면 2단계의 남은 항목으로 기록한다.

## 범위와 요청 근거

- 포함: 정의 SO와 개별 런타임 상태의 최소 구현, 새 표현 컴포넌트와 프리팹 연결, 기존 Sprite를 이용한 대기·작업 재생, 공용 말풍선의 임시 배치 샘플과 개체별 기준점, 정지/동작·UI 포함/제외 검수, Editor 편집·생성 도구와 필요한 Edit/Play Mode 검증.
- 대표 대상은 민트색 개체와 배양시설이다. 민트색의 기존 `PrototypeSupport` 아트와 배양시설 `Cultivation` 아트를 참조한다. 옛 종 분류·생산 코드·JSON 밸런스·로더·플레이 씬은 재사용하지 않는다.
- 제외: 실제 맵·경로 탐색·건설·배양 생산·물류·전투·연구, 저장 파일 IO·복원 구현, 전체 씬 전환, 전체 생명체/시설, 무작위 능력치·트레잇 구현, 대사 선택·로그·Localization 전체 연결, 새 아트 제작·원본 수정, 발광/조명 시스템, 패키지 설치·버전 변경·플랫폼 전환, 빌드·고부하 테스트.
- 2026-12-01 사용자 요청: “2단계도 PLAN이 필요해? 필요하다고 판단되면 작성해”. 프리팹·코드·씬 변경과 실제 검증이 필요한 작업이므로 후보 PLAN을 작성한다. 이 요청은 후보 작성 승인으로 기록하며 실행·활성화 승인은 아직 없다.
- `type: development`다. 임시 또는 재사용 아트로 기능 검증을 충족할 수 있지만 미실행 기능 검증을 아트 대기로 대신하지 않는다.

## 기준 문서와 선행 조건

- [2단계](../todo/pre-production/development-order/02-prefab-authoring.md), [전체 순서](../todo/pre-production/development-order/README.md), [프로토타입 범위](../agents/pre-production/direction/scope.md).
- 선행 [PLAN-044](PLAN-044-prototype-data-state-and-save-contracts.md)는 completed. [TECH-020](../decisions/TECH-020-balance-so-runtime-state.md)·[TECH-022](../decisions/TECH-022-prototype-state-and-persistence-contracts.md)의 설계 계약을 적용한다. 런타임 검증 완료를 승계하지 않는다.
- [아트 디렉션](../game-design/experience/art-direction.md), [프리팹·말풍선 지침](../agents/implementation.md), [아트 작업](../agents/art-assets.md), [Unity 에셋](../agents/unity-assets.md).
- [작업 절차](../agents/workflow.md), [PLAN 관리](AGETNS.md), [프로젝트 구조](../agents/project-structure.md), [스크립트 구조](../agents/script-structure.md), [명명](../agents/naming.md), [객체 설계](../agents/object-design.md), [아키텍처](../agents/architecture.md), [추상화](../agents/abstraction.md).
- [씬 흐름](../agents/scene-flow.md)·[하네스](../agents/harness.md)·[검증](../agents/verification.md)·[Unity 도구](../agents/unity-tools.md)를 적용한다. 실행 시 Unity 스킬의 해당 Editor/CLI 지침과 실제 도구 설명을 확인한다.
- 파일상 Unity 버전은 `6000.3.27f1`, Pipeline `0.9.1-exp.1`, Test Framework `1.6.0`이다. 후보 작성 때 확인한 값이며 실행 시 실제 Editor·패키지·연결 상태를 다시 확인한다.

## 구현과 검수 경계

### 최소 데이터·표현

1. 생명체·시설의 종류별 정의 SO를 새로 만들고 프리팹에서 직접 참조한다. 생명체 코스트·체력과 시설 내구도 등 샘플에 필요한 설정만 둔다. 미정 수치는 개발용 확인값으로 표시하고 확정 밸런스로 기록하지 않는다.
2. 같은 SO를 참조하는 개체마다 별도 일반 C# 상태 객체를 만든다. 현재 체력·시설의 현재 내구도 등 실제로 구현한 값을 사용해 독립성을 검증한다. 운반·생산 진척을 검사하려고 미구현 게임 규칙을 하네스에 만들지 않는다.
3. 프리팹의 MonoBehaviour는 상태와 Sprite 표시를 연결한다. 런타임 상태가 SO를 변경하지 않으며, 외형·동작 설정은 밸런스 필드와 구분한다. 프리팹에 같은 밸런스 값을 복제하지 않는다.
4. 두 대상이 공유하는 프레임 재생 책임만 작게 공통화한다. Sprite 순서·프레임 시간은 기존 제출 명세를 확인해 새 표현용 SO에 연결한다. 기존 애니메이션 재생 코드는 참조하지 않는다. Idle·Work/Working의 대표 방향부터 검증하며 전 방향 게임 이동은 후속이다.
5. `SpeechBubbleAnchor` 자식 Transform을 개체 프리팹에서 조정하는 방식을 기술 후보로 검증한다. 공용 말풍선 프리팹 내부의 텍스트·배경 배치와 기준점을 분리한다. 이번에는 임시 짧은 문구의 위치 확인만 지원한다.
6. 기존 어셈블리 소속을 유지하는 범위에서 `DoomInc.Prototype` namespace로 새 구현을 구분한다. 같은 어셈블리에 있다는 이유로 기존 게임 코드를 호출하지 않는다. 새 Play Mode 테스트 폴더에는 필요한 테스트 어셈블리만 추가한다. 기존 어셈블리 이름 변경·대량 이관은 하지 않는다.

### 편집·재생·시각 확인

- Prefab Mode에서 자식·Sprite·기준점을 조정하고 연결된 SO를 열어 수치를 편집한다. Inspector 기본 편집으로 충분한 부분에 전용 밸런스 편집창을 만들지 않는다.
- 검수 씬은 제품 프리팹을 직접 참조한다. 제품 코드·프리팹은 Diagnostics 코드·씬에 의존하지 않는다. 검수용 초기 상태 주입과 실제 게임 명령을 구분한다.
- 검수 UI에서 정지·대기·작업 프리뷰와 UI 포함/제외를 전환한다. 프리뷰 재생이 개체 탄생·자원 생성·실제 생산 완료를 일으키지 않는다.
- 같은 카메라·배치에서 1280×720과 1920×1080의 UI 포함/제외를 비교한다. 이 해상도는 검수 조건이며 최소 사양 확정이 아니다. 셀 눈금·사람 크기 기준 실루엣은 검수 도형으로 표시하고 정식 주인공 아트로 취급하지 않는다.
- PPU는 기존 지침의 32를 유지한다. 소스 픽셀·피벗·불투명 크기·월드 표시 크기·카메라 수치·화면상 크기를 기록하고 두 가지 표시 비율을 비교한다. 비교 전 수치를 최종 규격으로 확정하지 않는다.
- 민트색·배양시설을 실제 표시 크기로 정지 → 대기/작업 순서로 확인한다. 대표 장면 중 작은 연구소의 비교를 위한 최소 배치이며 첫 배양·첫 건설의 실제 플레이는 4·5단계에서 연결한다.
- 새 기획의 수림 평지·자연광·시점 적합성은 별도 시각 항목이다. 옛 아트의 지하 조명·탑다운 시점을 새 규칙으로 채택하거나 원본을 임의 수정하지 않는다.

## 결과물 저장 위치

기준 루트는 `C:/Dev/Unity/Doom_Inc`다. 아래 코드·에셋·증거를 생성했고 `.meta`는 Unity가 생성했다. 실행 결과·화면·실제 참조는 [증거 색인](evidence/PLAN-045/README.md), 소유·공통화·편집 선택은 [TECH-023](../decisions/TECH-023-prototype-prefab-authoring.md)에 있다.

| 산출물 | 루트 아래 디렉터리·파일명 | 상태 |
| --- | --- | --- |
| PLAN·목록 | `docs/plans/PLAN-045-prototype-prefab-authoring.md`, `docs/plans/README.md` | 승인·실행 결과 갱신 |
| 생명체·시설 정의 | `UnityProject/Assets/Scripts/Data/Definitions/Creature/CreatureBalanceDefinition.cs`, `UnityProject/Assets/Scripts/Data/Definitions/Facility/FacilityBalanceDefinition.cs` | 생성·검증 완료 |
| 개별 상태 | `UnityProject/Assets/Scripts/Gameplay/Creature/CreatureRuntimeState.cs`, `UnityProject/Assets/Scripts/Gameplay/Facility/FacilityRuntimeState.cs` | 생성·검증 완료 |
| 프리팹 표현 연결 | `UnityProject/Assets/Scripts/Presentation/Creature/PrototypeCreatureView.cs`, `UnityProject/Assets/Scripts/Presentation/Facility/PrototypeFacilityView.cs` | 생성·검증 완료 |
| 프레임 설정·재생 | `UnityProject/Assets/Scripts/Data/Presentation/Animation/SpriteAnimationSet.cs`, `UnityProject/Assets/Scripts/Presentation/Animation/SpriteFramePlayer.cs` | SO 클래스는 프로젝트 구조 지침에 따라 Data에 배치. 생성·검증 완료 |
| Editor 생성·열기 | `UnityProject/Assets/Scripts/Editor/Authoring/PrefabAuthoringSetup.cs` | 생성·검증 완료. 기존 에셋을 덮어쓰지 않는 재실행 검사 포함 |
| 검수 연결·UI | `UnityProject/Assets/Scripts/Presentation/Diagnostics/Authoring/PrefabAuthoringPreview.cs` | 생성·검증 완료 |
| 정의 SO | `UnityProject/Assets/SO/Creature/MintCreatureBalance.asset`, `UnityProject/Assets/SO/Facility/CultivationFacilityBalance.asset` | 생성·검증 완료. 기존 SO와 분리 |
| 표현 SO | `UnityProject/Assets/SO/Presentation/Creature/MintCreatureAnimation.asset`, `UnityProject/Assets/SO/Presentation/Facility/CultivationFacilityAnimation.asset` | 생성·검증 완료 |
| 제품 프리팹 | `UnityProject/Assets/Prefabs/Creature/MintCreature.prefab`, `UnityProject/Assets/Prefabs/Facility/CultivationFacility.prefab` | 생성·검증 완료 |
| 임시 말풍선 배치 | `UnityProject/Assets/Prefabs/UI/SpeechBubble/Temp_SpeechBubble.prefab` | 생성·검증 완료. Unity UI 기본 도형 사용, 신규 PNG 없음 |
| 검수 씬 | `UnityProject/Assets/Scenes/Diagnostics/Authoring/PrefabAuthoring.unity` | 생성·검증 완료. 제품 빌드 씬 목록에 추가하지 않음 |
| Edit Mode 검사 | `UnityProject/Assets/Scripts/Tests/EditMode/Foundation/Authoring/PrefabAuthoringTests.cs` | 생성·검증 완료. 기존 테스트 어셈블리 안에 배치 |
| Play Mode 검사 | `UnityProject/Assets/Scripts/Tests/PlayMode/Authoring/PrefabAuthoringPlayModeTests.cs`, `UnityProject/Assets/Scripts/Tests/PlayMode/Authoring/DoomInc.Authoring.PlayMode.Tests.asmdef` | 생성·검증 완료 |
| 기술 선택·목록 | `docs/decisions/TECH-023-prototype-prefab-authoring.md`, `docs/decisions/README.md` | TECH-023 기록 |
| 단계 연결 | `docs/todo/pre-production/development-order/02-prefab-authoring.md` | 실행 결과 연결, 사용자 시각 확인 대기 |
| 증거 색인·에셋 대응 | `docs/plans/evidence/PLAN-045/README.md`, `docs/plans/evidence/PLAN-045/run-001/assets-and-settings.json` | 생성 완료 |
| 테스트·환경 복원 | `docs/plans/evidence/PLAN-045/run-001/editmode-results.json`, `docs/plans/evidence/PLAN-045/run-001/playmode-results.json`, `docs/plans/evidence/PLAN-045/run-001/editor-log.txt`, `docs/plans/evidence/PLAN-045/run-001/environment-restoration.md` | 생성 완료 |
| 화면·동작·비율 검토 | `docs/plans/evidence/PLAN-045/run-001/static-ui-1280x720.png`, `docs/plans/evidence/PLAN-045/run-001/static-world-1280x720.png`, `docs/plans/evidence/PLAN-045/run-001/static-ui-1920x1080.png`, `docs/plans/evidence/PLAN-045/run-001/static-world-1920x1080.png`, `docs/plans/evidence/PLAN-045/run-001/animation-review.md`, `docs/plans/evidence/PLAN-045/run-001/scale-review.md` | 생성 완료. 재생은 시간 차이의 프레임·상태 관찰을 기록 |
| 문서 검사 | `docs/plans/evidence/PLAN-045/run-001/agent-docs-validation.txt` | 실행 후 기록 |
| 실행 전 보존 기준 | `docs/plans/evidence/PLAN-045/run-001/baseline-files.json`, `docs/plans/evidence/PLAN-045/run-001/editor-before.json` | 기존 변경·아트·환경 해시와 열린 씬·설정 기록 |
| 추가 환경·실제 편집 증거 | `docs/plans/evidence/PLAN-045/run-001/prefab-editing.json`, `editor-after.json`, `editor-status-final.json`, `preserved-files.json`, `capture-restored.json`, `console-final.json`, `console-errors-history.json` (같은 run-001 아래) | 생성 완료 |
| 실제 화면·동작 관찰 | `docs/plans/evidence/PLAN-045/run-001/preview-initial.json`, `preview-second.json`, `preview-1280x720.json`, `preview-world-1280x720.json`, `preview-world-1920x1080.json`, `scale-b-1280x720.json`, `scale-b-1920x1080.json`, `source-pixel-bounds.json`, `scale-b-ui-1280x720.png`, `scale-b-ui-1920x1080.png`, `work-01.json`, `work-02.json`, `idle-01.json`, `idle-02.json`, 같은 이름의 동작 `.png`, `capture-resampled-diagnostic.png` (같은 run-001 아래) | 생성 완료. 최초 확대 캡처는 정식 크기 비교에서 제외 |
| Domain Reload 활성 검증 | `docs/plans/evidence/PLAN-045/run-002/playmode-results.json` | 3/3 통과 |
| Editor 어셈블리 연결 | `UnityProject/Assets/Scripts/Editor/MobileGame.Foundation.Editor.asmdef` | 기본 UI 프리팹 생성용 Unity.ugui 참조 추가. 기존 이름·역할 유지 |

검수 재실행은 `run-002`부터 증가시키며 과거 결과·화면을 덮어쓰지 않는다. 파일명·역할이 바뀌면 구현 전에 이 표를 갱신한다.

## 재사용 아트와 신규 요청

| 대상 | 확인한 적용 파일 | 출처·취급 |
| --- | --- | --- |
| 민트색 생명체 | [PrototypeSupport.png](../../UnityProject/Assets/Sprites/Creature/PrototypeSupport/PrototypeSupport.png) | [PLAN-026 요청](../../UnityProject/Assets/Sprites/Require/PLAN-026/README.md)의 SPR-003, r002. 기존 Idle/Move/Work 4방향 자료 중 필요한 프레임을 참조 |
| 배양시설 | [Cultivation.png](../../UnityProject/Assets/Sprites/Facility/Cultivation/Cultivation.png) | [PLAN-029 요청](../../UnityProject/Assets/Sprites/Require/PLAN-029/README.md)의 SPR-002, r001. Idle/Working 참조 |

원본 PNG·슬라이싱·GUID·기존 SO·프리팹을 변경하지 않고 기존 Sprite 하위 에셋을 연결했다. 새 검수 씬에서 재생·표시를 검증했고 PNG·메타 해시 보존을 확인했다. 새 기획의 최종 시각 적합성은 사용자 확인 대기다.
현재 신규 Sprite 요청은 없다. 실행 중 정식 교체가 필요하다고 확인되면 기존 요청과 중복 여부를 조사하고 `UnityProject/Assets/Sprites/Require/PLAN-045/README.md`에 실제 필요한 요청만 발행한다. 요청 전에는 이 폴더를 만들지 않는다. 원본 아트 제작·픽셀 수정은 이 PLAN의 범위가 아니다.

## 작업 목록

- [x] 선행 설계·대표 대상·기존 아트·예정 파일과 검증 범위 확인.
- [x] 승인 후 실행 환경·기존 변경·씬/Play/Reload 설정·기준 SO/아트 상태를 기록한다.
- [x] 최소 정의·런타임 객체·표현 연결을 구현하고 상태 소유와 초기화·정리 경계를 기록한다.
- [x] 기존 제출 명세의 프레임·시간을 확인하고 표현 SO와 작은 공용 프레임 재생기를 연결한다.
- [x] 새 프리팹·SO·임시 말풍선 배치·검수 씬을 Unity에서 생성하고 참조·메타를 확인한다.
- [x] 전체 게임 부팅 없이 Prefab Mode 편집과 검수 씬의 정지/대기/작업·UI 전환을 확인한다.
- [x] 정의 공유·개별 상태·표현 연결·반복 실행·필수 참조 누락에 대한 실제 테스트를 수행한다.
- [x] 화면 두 크기의 UI 포함/제외, 대기/작업과 표시 비율 후보를 비교해 시각 확인 자료를 준비한다.
- [x] 사용자 시각 확인 여부·최종 규격의 확정/후속 상태·아트 요청 유무를 기록한다.
- [x] Editor 환경·시험용 변경을 복원하고 문서·단계 연결·실제 증거로 완료를 판정한다.

## 완료 기준과 검증

| 기준 | 확인 방법 | 증거 |
| --- | --- | --- |
| 실행 전 프리팹·SO 편집 가능 | 연결된 정의를 찾아 샘플 수치와 자식 배치를 변경하고 새 인스턴스 반영 확인. 시험용 변경은 복원 | 편집 절차·변경 전후 상태 |
| 공유 정의와 개별 상태 독립 | 같은 정의의 생명체 두 마리·시설 두 대 중 A만 변경. B와 원본 SO 불변. 재생성 후 깨끗한 초기 상태 | Edit/Play Mode 결과·원본 비교 |
| 실제 에셋 연결 정상 | 재임포트·컴파일·Prefab/씬 로드, 없는 정의/프레임은 명시 오류. 에셋 누락을 기본값으로 숨기지 않음 | 콘솔·에셋 대응표·검사 결과 |
| 동작 검수가 게임과 분리 | 작은 씬에서 정지·대기·작업, 프레임 진행·정지·재개 확인. 기존 게임 초기화·생산·저장 호출 없음 | 재생 관찰·직접 실행 기록 |
| 기준점과 공용 배치 구분 | A의 기준점 이동이 A의 말풍선 위치만 변경. 공용 말풍선 내부 편집은 공유 레이아웃에 반영 | 화면·참조 검사 |
| 표시 크기 비교 가능 | 두 화면 크기·UI 포함/제외·두 비율의 식별성 비교, PPU32·원본 크기 보존 | 화면·scale-review.md |
| 수명·작업환경 보존 | 반복 Play, Domain Reload 활성/비활성에서 상태·이벤트 누수 확인. 원래 씬·설정·Play 상태 복원 | 테스트·environment-restoration.md |
| 상태·기록 일치 | 문서 검사와 변경 diff 확인. 기존 오류와 새 오류 분리 | 검사 로그·PLAN |

일반 Editor 재컴파일·필요한 Edit Mode·Play Mode만 기본 검증에 포함한다. 테스트 수는 실행 후 기록하며 0개 발견·미실행을 통과로 처리하지 않는다. 빌드·고부하는 제외한다.
위 기능·기술 검증과 시각 비교 자료 준비를 마치면 development PLAN을 완료할 수 있다. 최종 아트 승인·픽셀 규격·크기 비율이 미확정이면 사용자 확인 대기와 2단계 후속 항목을 명시한다. 이를 2단계의 모든 아트 판단 완료로 표시하지 않는다.

## 현재 상황과 다음 행동

- 대표 프리팹·밸런스/표현 SO·일반 C# 상태·프레임 재생·말풍선 기준점·독립 검수 씬과 Editor 도구를 구현했다. 실제 테스트·Prefab Mode 편집·두 해상도/두 비율 검토·환경 복원을 마쳤다.
- development 완료 기준을 충족하여 completed로 전환했다. 현재 active 0개이며 다음 PLAN은 활성화하지 않았다.
- 다음 행동: 사용자가 [표시 비율과 아트 비교 자료](evidence/PLAN-045/run-001/scale-review.md)를 확인한다. 최종 픽셀 규격·크기 비율·새 시점/자연광 적합성은 대기이며 2단계의 모든 아트 판단 완료를 뜻하지 않는다. 다음 개발 PLAN을 자동 생성·활성화하지 않는다.
- 기존 `Assets/Animations/`는 조사 시 없었다. 이 PLAN은 프레임 설정·재생 방식을 사용하며 Animator·Animation Clip 디렉터리를 미리 만들지 않는다.
- 이전 문서 변경과 `UnityProject/Assets/Fonts/Mulmaru/MulmaruDynamic.asset` 변경을 보존했다. 기존 아트 PNG/메타·프로젝트 설정·패키지·빌드 씬 목록의 보존은 해시로 확인했다. 기존 씬·Reload·백그라운드·Game View 크기를 복원했으며 Editor는 원래 씬을 연 정지 상태다.
- 기존 문서 검사: 과거 PLAN의 로컬 링크 오류 213건. 현재 범위의 새 오류와 구분하며 전체 통과로 보고하지 않는다.

## 검증 결과와 상태 전환

| 날짜 | 확인 | 결과 |
| --- | --- | --- |
| 2026-12-01 | 후보 작성 전 문서 검사·프로젝트 버전/패키지·아트/어셈블리 파일 조회 | PLAN 44개, active 0개, 기존 링크 오류 213건. 파일 존재·설정만 확인. Unity 연결·실행 미확인 |
| 2026-12-01 | 후보·목록·2단계 연결 후 문서 검사, 변경 문서 `git diff --check` | PLAN·목록 45개, active 0개. 기존 PLAN-001~043의 링크 오류 213건 유지, 신규 오류·diff 공백 오류 없음. 전체 검사 종료 코드 1이며 게임 테스트 미실행 |
| 2026-12-01 | Unity 컴파일·에셋 생성·재로딩·Edit Mode | [6/6 통과](evidence/PLAN-045/run-001/editmode-results.json). 상태 독립성·원본 보존·잘못된 정의/프레임·실제 SO 편집·생성 도구 재실행 확인 |
| 2026-12-01 | Play Mode·반복 초기화·Domain Reload 두 조건 | 비활성 [3/3](evidence/PLAN-045/run-001/playmode-results.json), 활성 [3/3](evidence/PLAN-045/run-002/playmode-results.json). 실패/건너뜀 0. 정지·재개·프레임·상태·기준점·말풍선 수명 확인 |
| 2026-12-01 | 실제 Prefab Mode·화면·환경 | [증거 색인](evidence/PLAN-045/README.md). 기준점·공용 배치 시험 편집 후 복원. 실제 1280×720/1920×1080 비교와 A/B 비율·대기/작업 기록. 사용자 시각 확인 대기 |
| 2026-12-01 | 콘솔·보존 | 현재 콘솔 오류/경고 0, 컴파일 실패 없음. 캡처 상대 경로 거절 1건의 과거 로그를 보존하고 실제 Game View 크기/ScreenCapture로 해결. [환경 복원](evidence/PLAN-045/run-001/environment-restoration.md) |
| 2026-12-01 | 완료 전 문서·diff 검사 | PLAN·목록 45개, 기존 과거 PLAN 링크 오류 213건만 유지. 신규 링크/줄 수 오류·diff 공백 오류 없음. 전체 검사 종료 코드 1은 유지하며 [원본 로그](evidence/PLAN-045/run-001/agent-docs-validation.txt)에 완료 후 상태도 기록 |

- 2026-12-01: 신규 → proposed. 사용자의 2단계 PLAN 작성 요청에 따라 작성했다. 실행 승인·active 전환은 아직 없다.
- 2026-12-01: proposed → active. 사용자가 “이제 PLAN-045를 승인할게”라고 실행을 승인했다. 전환 전 active 0개와 기존 링크 오류 213건을 확인했다. 승인된 구현·일반 Editor 검증 범위를 실행하며 빌드·고부하 테스트는 제외한다.
- 2026-12-01: active → completed. 대표 에셋·편집 도구·검수 씬 구현, 컴파일·Edit 6개·Play 3개씩 Reload 두 조건·Prefab Mode 편집·실제 두 해상도/비율 관찰·보존/복원을 확인했다. 최종 시각 승인과 2단계 아트 판단은 후속으로 명시하며 다음 PLAN은 실행하지 않는다.
