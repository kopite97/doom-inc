---
id: PLAN-046
type: development
status: completed
title: 프로토타입 맵·공간 탐색·이동·세션 저장 기반
updated: 2026-12-01
---

# PLAN-046 맵과 기본 플레이 기반

## 목표

250 × 250칸 수림 평지에서 카메라로 주변을 살피고 개체를 선택해 상태를 확인한다. 같은 실행 기반에 검수용 개체를 생성하고 이동시켜 장애물 우회·주변 대상 조회·변경 반영을 확인하며, 저장 후 다시 열어 개체 ID·위치·상태·맵 변경을 이어간다.
이번 결과는 첫 배양·건설·자동 전투를 연결할 기반이다. 검수용 이동 지시를 제품의 직접 이동·전투 명령으로 제공하지 않는다.

## 범위와 요청 근거

- 2026-12-01 사용자가 Spatial Hash와 대안의 검토를 요청한 뒤, 이번 단계에 포함할 범위를 확인하고 “검토 결과를 포함해서 PLAN을 작성”하도록 요청했다. 후보 작성 근거이며 실행·활성화 승인은 아니다.
- 같은 날 후속 요청: 다수 개체를 중앙 Update 하나에서 조율하고, 앞선 최적화·기능 검토 사항도 모두 반영한다. 아래 중앙 갱신·A* 처리 간격/예산·상태 전이·장애물 안전성·시간 독립·복원 기준으로 구체화한다. 계획 보완 요청이며 실행 승인은 아니다.
- 포함: Tilemap 지형 표시, 셀별 공간 상태, 자연물 배치·생명체/시설의 공간 등록, 배열 기반 Uniform Grid, 기본 A* 이동, 경로 재사용·무효화, 카메라·선택·일시정지·최소 HUD, 세션 수명, 최소 실제 파일 저장·복원과 실패 처리, 검수 도구·테스트.
- 포함: PLAN-045에서 새로 만든 정의·런타임 상태·프리팹 연결의 확장. 그보다 이전 Map·Job·로더·저장·플레이 씬 코드는 재사용하지 않는다. 기존 아트와 설치된 Unity 패키지 사용 여부는 별도로 판단한다.
- 제외: 배양·능력치 추첨·트레잇·채취 보상·운반·예약·작업 우선순위 배정·건설 진행·방·연구·전투·승패 구현, 타이틀/시작 선택/결과를 포함한 전체 네 씬 흐름, 저장 목록 제품 UI와 정상 종료의 플랫폼 연결.
- 포함: 단일 월드 Update 진입점, 활성 대상 목록과 등록/해제, SpriteFramePlayer의 중앙 구동 전환, A* 요청 대기열·일반 요청 간격·프레임별 작업량 제한·중단/재개 가능한 탐색. 후속 검토로 이전의 요청 분산 제외 범위를 이 최소 구성에 한해 변경한다.
- 제외: HPA*·Flow Field·연결 영역 캐시·Quadtree·Jobs/Burst·GPU 탐색, 대규모 처리 전용 스케줄러·작업 배정 최적화, 정식 아트 제작, 패키지 설치·업그레이드·플랫폼 전환, 빌드·고부하 테스트.
- 프로토타입에서 구현하되 상태 소유·공간 조회·저장 경계는 본편에서도 유지할 수 있게 한다. 본편 콘텐츠 구현, 프로토타입 저장과 본편의 파일 호환, 모든 맵 크기의 성능 보장을 포함하지 않는다.

## 기준 문서와 선행 조건

- [프로토타입 3단계](../todo/pre-production/development-order/03-world-and-session.md)·[개발 순서](../todo/pre-production/development-order/README.md)·[범위](../agents/pre-production/direction/scope.md).
- [맵](../game-design/systems/maps.md)·[자원](../game-design/systems/resources.md)·[작업](../game-design/systems/work.md)·[화면과 조작](../game-design/experience/interface.md)·[저장과 재개](../game-design/experience/wireframes/session/README.md#저장과-재개).
- [TECH-020](../decisions/TECH-020-balance-so-runtime-state.md)·[TECH-021](../decisions/TECH-021-prototype-scene-flow.md)·[TECH-022](../decisions/TECH-022-prototype-state-and-persistence-contracts.md#적용-범위)·[TECH-023](../decisions/TECH-023-prototype-prefab-authoring.md)·[TECH-024](../decisions/TECH-024-map-spatial-query-direction.md).
- 중앙 갱신의 현재 수명·상태 관리 기준은 [TECH-026](../decisions/TECH-026-entity-lifecycle-and-update-ownership.md)이다. [TECH-025](../decisions/TECH-025-central-world-update.md)의 독립적인 기능별 등록 분류는 대체되었다. A* 간격/예산·정지·시간 독립 방향은 유지하며 세부 초기값·파일 경로·검증은 이 PLAN에서 관리한다.
- 선행 [PLAN-044](PLAN-044-prototype-data-state-and-save-contracts.md)와 [PLAN-045](PLAN-045-prototype-prefab-authoring.md)는 completed다. 044의 설계 검토·045의 프리팹 검증을 맵·저장 구현 검증으로 승계하지 않는다. 045의 남은 최종 외형 판단은 보존하고 기존 프리팹을 기능 연결에 사용한다.
- [작업 절차](../agents/workflow.md)·[PLAN 관리](AGETNS.md)·[구현](../agents/implementation.md)·[아키텍처](../agents/architecture.md)·[객체 설계](../agents/object-design.md)·[추상화](../agents/abstraction.md).
- [프로젝트 구조](../agents/project-structure.md)·[스크립트 구조](../agents/script-structure.md)·[명명](../agents/naming.md)·[Unity 에셋](../agents/unity-assets.md)·[아트](../agents/art-assets.md)·[Localization](../agents/localization.md).
- [씬 흐름](../agents/scene-flow.md)·[하네스](../agents/harness.md)·[검증](../agents/verification.md)·[Unity 도구](../agents/unity-tools.md). 실행 때 Unity 스킬과 실제 Editor/패키지 상태를 재확인한다.

## 검토 결과와 선택안

| 검토 대상 | 이번 PLAN의 선택 | 이유·대안·한계 |
| --- | --- | --- |
| 화면과 논리 맵 | 일반 C# 공간 상태 + 바닥 Tilemap + 개체별 View | 표시와 저장 원본을 분리한다. 62,500칸마다 GameObject를 만들지 않는다. Tilemap을 경로 탐색 원본으로 읽지 않는다. |
| 지형·점유·통행 | 좌표를 인덱스로 바꾸는 셀 배열 | 고정 범위에서 직접 조회한다. 정적 통행 장애물과 이동 개체의 존재 목록을 구분한다. |
| 주변 대상 검색 | 배열 기반 Uniform Grid 한 가지 구현 | Spatial Hash와 같은 균일 공간 분할을 사용하지만 해시 테이블은 사용하지 않는다. 고정 맵에서는 직접 인덱싱이 단순하다. 해시 버킷은 넓고 희소한 맵의 후속 대안으로 남긴다. |
| 인덱스 갱신 | 생성·제거·논리 위치/점유 변경에 반응 | 전체 개체를 매 프레임 재등록하지 않는다. 구역을 넘은 이동에만 소속 버킷을 바꾸며, 같은 구역 안의 거리 판정은 최신 논리 위치를 쓴다. |
| 중앙 갱신 | 공용 진입점이 종류별 관리자를 호출하고, 각 관리자가 담당 개체의 수명·상태 전이·내부 활성 목록을 관리 | 상태 원본은 개체, 공간 원본은 세션에 유지한다. 개체를 이동·보간·애니메이션 관리자에 각각 등록하지 않는다. |
| 경로 계산 | 재개 가능한 그리드 A*·재사용 검색 버퍼·요청 대기열 | 일반 요청 간격과 프레임 노드 예산을 분리한다. 요청 수만 제한해서 큰 탐색 하나가 프레임을 독점하게 하지 않는다. |
| 경로 재사용 | 목표·공간 변경 버전으로 유효성 관리 | 같은 요청을 매 프레임 탐색하지 않는다. 통행 버전 변경 시 재탐색을 예약하고 대기열에서 분산 처리한다. 국소 경로 무효화는 후속 최적화다. |
| 저장 | TECH-022의 명시적 JSON DTO·격리된 파일 저장소 | 캐시·Unity 참조를 저장하지 않고 원본에서 재구축한다. 후속 기능의 가상 필드를 미리 만들지 않는다. |

배열 격자가 실제로 더 빠르다는 측정 결과는 아직 없다. 이 선택은 현재 맵 범위·구현 복잡도를 근거로 하며, 비교용 두 제품 구현체를 만들거나 고부하 벤치마크를 완료 조건으로 요구하지 않는다.
탐색의 최적화는 기존 작업 우선순위를 바꾸지 않는다. 주변 검색의 거리와 작업에서 사용할 거리 기준은 별개이며, 작업 거리·동률 정책은 해당 단계의 규칙에 따라 결정한다.

## 구현과 검수 경계

### 1. 맵·정의·상태

- 좌표 범위는 각 축 0 이상 250 미만, 월드의 1 Unity 단위를 1칸으로 대응한다. 원점·셀 중심·다중 칸 중심과 화면 좌표 변환을 한곳에서 계산한다. PPU·표현 배율은 PLAN-045의 에셋 기준과 분리한다.
- 고정 맵 정의에 지형·초기 자연물 배치를 편집하고, 새 세션이 읽어 개별 공간 상태를 만든다. 중앙 빈터·근거리 자원·서로 다른 방향의 원거리 자원이라는 기획을 따른다. 완성 시설이나 배양된 생명체를 정식 시작 배치에 추가하지 않는다.
- 자연물은 종류 정의 ID·개체 ID·위치·존재 상태를 가진다. 이번에는 배치·제거·복원까지만 다루며 채취량·재생·생산 경제를 확정하지 않는다. 검수 도구의 제거는 채취 보상 기능이 아니다.
- 세션이 위치·점유·ID 발급기를 소유한다. 기존 개체 런타임 상태의 체력 등은 해당 개체가 소유한다. SO·View·공간 인덱스에 두 번째 변경 가능한 상태 원본을 만들지 않는다.
- 다중 칸 시설의 점유 중복·맵 밖 배치는 공통 명령에서 거절한다. 자연물 통행·이동 비용 등 현재 미정인 값은 정의의 초기 검수값으로 명시하며 최종 밸런스로 기록하지 않는다.

### 2. 공간 조회와 이동

- 초기 탐색 버킷은 8 × 8칸으로 제안한다. 맵 끝의 부분 버킷을 처리한다. 타일 크기와 별도 설정이며, 일반 검수에서 후보 수를 관찰해 조정하고 실제 채택값을 기록한다.
- 원·사각 범위 조회에서 겹치는 버킷의 후보를 수집한 뒤 실제 거리/점유 범위로 필터링한다. 생명체 중심점과 시설 점유 영역의 판정 기준을 API에서 구분한다. 여러 버킷에 등록된 개체는 ID로 중복 제거한다.
- 최근접 조회는 검색 영역을 확장하고, 아직 방문하지 않은 영역이 더 가까운 결과를 가질 수 없을 때 종료한다. 같은 거리의 조회 결과는 ID 순으로 안정화한다. 이 순서를 작업 배정 동률 규칙으로 자동 승계하지 않는다.
- 초기 이동은 8방향, 직선 비용 10·대각 비용 14와 일치하는 휴리스틱을 사용하는 기술 설정으로 제안한다. 대각 양옆 중 하나라도 막히면 모서리를 통과하지 않는다. 지형 가중 비용을 추가할 때는 휴리스틱의 하한 조건을 다시 검증한다.
- 논리 이동은 셀 경계를 기준으로 상태를 확정하고 View가 보간한다. 이동 중 저장은 마지막 확정 셀·목적지를 저장하며 보간 중인 Transform이나 경로 노드 목록을 저장하지 않는다. 로드 후 해당 셀에서 경로를 다시 계산한다.
- 다음 셀과 대각 양옆의 통행을 이동 확정 전에 검사한다. 목표 변경·통행 버전 변경·복원 때 재탐색을 요청한다. 목표 개체가 제거되면 그 목표에 대한 이동·탐색을 취소한다. 바뀌지 않은 도달 불가 요청은 매 프레임 또는 0.2초마다 재탐색하지 않는다.
- 이동 개체 간 회피·독점 자리 예약은 이번에 구현하지 않는다. 동일 셀에 여러 이동 개체가 있을 수 있으며 조회는 모두 반환한다. 정적 점유와 개체 존재를 혼동하지 않아 후속 예약 규칙을 추가할 수 있게 한다.

### 2-1. A* 요청 주기와 프레임 예산

- 일반 재탐색 요청은 중앙 대기열에 등록하고 **0.2초 간격**으로 실행 가능한 요청으로 전환한다. 초기 조정값이며, 전체 개체의 A*를 0.2초마다 다시 실행하는 방식이 아니다. 일시정지·로딩을 제외한 실제 경과 시간으로 간격을 센다. 재개·긴 프레임 때 누락된 접수 주기를 몰아서 반복하지 않는다.
- 새 목적지·진행 경로 차단은 접수 간격을 건너뛰어 우선 요청으로 등록한다. 즉시 반응은 이동 정지/요청 등록을 뜻하며, A*를 예산 밖에서 끝까지 즉시 계산한다는 뜻이 아니다. 일반 요청은 등록 순서로 처리하고 우선 요청 연속 승격 뒤 일반 요청도 승격하는 방식으로 기아를 막는다.
- 초기 검수 설정은 세션 전체 **프레임당 노드 처리 256회**, 진행 중 검색 최대 2개, 검색당 순환 처리 32회로 제안한다. 노드 처리에는 open 집합의 항목 꺼내기·오래된 항목 폐기도 포함한다. 최대 4개의 우선 요청 승격 뒤 대기 중 일반 요청 1개를 먼저 승격한다. 실제 채택값과 관찰 비용을 증거에 남긴다.
- 진행 중 검색은 매 프레임 예산 안에서 이어서 계산한다. open/closed·비용·부모 정보는 중간 상태로 보존하고, 큐에서 아직 시작하지 않은 요청마다 전체 맵 크기 버퍼를 할당하지 않는다. 검색 작업 공간은 동시 실행 수에 맞춰 재사용한다.
- 완료 후 경로 역추적·결과 작성도 같은 프레임 작업 예산에 포함해 여러 프레임으로 분할한다. 검색 준비의 전체 배열 초기화도 요청마다 반복하지 않도록 방문 세대 표식 등으로 재사용한다. 큰 경로를 반환하는 마지막 프레임만 무제한 연산하지 않는다. 노드 수 제한은 CPU 밀리초 상한 보장이 아니므로 실제 비용을 별도로 기록한다.
- 개체별 최신 요청만 유지한다. 검색 시작 시의 세션 세대·개체 ID·목표 순번·시작 셀·통행 버전을 결과 적용 전에 다시 검사한다. 적용 불가능한 결과는 폐기하고 아직 유효한 목적지만 최신 상태로 재요청한다.
- 초기 구현은 통행 버전 변화에 전체 경로를 보수적으로 무효화한다. 현재 이동 구간이 안전하면 그 구간만 마친 뒤 정지하고 새 경로를 기다린다. 먼 장애물 변경으로도 재탐색될 수 있는 한계를 기록한다. 변경 영역별 국소 무효화는 이번에 구현하지 않는다.

### 2-2. 이동 상태와 장애물 안전성

- 이동 상태는 대기·탐색 대기·탐색 중·이동 중·도착·도달 불가·취소로 구분한다. 계산 예산 소진/요청 대기는 도달 불가가 아니다. 도달 불가는 유효한 그래프의 탐색 후보가 소진된 경우 등에만 확정한다.
- 목표 교체 시 이전 요청을 취소하고, 목표 개체 제거 시 이전 목표를 좌표 목표로 조용히 바꾸지 않는다. 상태와 이유를 최소 HUD·하네스에서 관찰한다. 재요청 가능한 도달 불가 캐시는 목표·출발 셀·통행 버전으로 구분한다.
- 정적 장애물 추가 명령은 이동 개체의 현재 셀·이미 시작한 이동 구간의 도착 셀·대각 이동에 필요한 양옆 셀을 막는 경우 거절한다. 거절 시 맵·점유·버전을 변경하지 않는다. 미래 경로의 셀은 변경할 수 있으며 해당 개체가 다음 구간을 시작하기 전 재검사·정지한다. 이는 이번 배치 명령의 안전성 계약이며 미래 건설 예약·회피 규칙을 구현하는 것은 아니다.
- 이동은 게임 경과 시간과 속도로 진행하며, 여러 셀 이동량이 누적되어도 중간 셀과 대각 통행 검사를 생략하지 않는다. 동일 경로에서 같은 이동 시간에 대한 거리·도착 상태를 서로 다른 프레임 시간 분할로 검증한다. 탐색 대기 시간은 이동 시간과 구분해 기록한다.

### 2-3. 중앙 갱신과 개체 수명

- `WorldUpdateDriver.Update` 하나가 월드 갱신 진입점이다. `WorldUpdateManager`는 일반 C# 객체로 명령 반영 → 탐색 예산 처리 → 이동/상태 확정과 공간 인덱스 반영 → 저장 캡처 경계 → 표현 갱신 순서를 조율한다. 기능별 Manager/상태 객체에 필요한 참조를 전달한다.
- `CreatureManager`는 생명체의 등록·제거·조회·이동/상태 전이, `FacilityManager`는 시설의 최소 등록·제거·조회·개별 상태 연결을 맡는다. 시설의 생산/회차 진행은 이번에 만들지 않는다. 민트색·주머니처럼 정의 값만 다른 종별로 Manager를 복제하지 않는다.
- 공용 진입점은 전체 GameObject 목록을 순회하지 않는다. 종류별 관리자가 단일 수명 경계가 되며, 이동 계산은 등록 목록이 없는 `MovementStepper` 같은 보조 코드로 호출한다. 필요한 내부 활성 목록도 같은 관리자가 상태 전이와 함께 갱신한다. 외부 개체가 보간·애니메이션 목록에 따로 등록하지 않는다.
- View는 담당 개체의 상태를 받아 위치 보간과 Sprite 재생을 한 번의 명시적 표시 호출에서 처리한다. 씬의 `PrototypeLaboratoryEntry`가 종류별 관리자와 표현의 연결을 맡고 ID→View 참조를 보관한다. 이 대응표는 표시 참조일 뿐 별도 게임 상태나 독립 활성 그룹이 아니다. 게임 로직이 View 타입을 참조하지 않도록 생성/변경/제거 결과·조회로 연결한다.
- `WorldPresentationManager`·`WorldMovementViewManager`·`SpriteAnimationManager`는 이번 결과물에서 제외한다. 공통 프레임 계산·보간은 보조 코드로 공유하고 프레임이 변할 때만 Sprite를 할당한다. 동일 View를 한 프레임에 중복 진행하지 않는다.
- 개체의 Update·LateUpdate·FixedUpdate와 개체별 반복 Coroutine은 사용하지 않는다. 생성·제거·복원을 담당 관리자 경계로 처리하고 공간 등록/해제·A* 취소·표현 연결까지 반영한다. View 비활성화·화면 밖 표시 생략은 논리 개체의 제거와 구분한다. 순회 중 변경·중복 등록/해제·로드 실패·세션 종료·Domain Reload 끔에서도 호출 누락/중복/잔여 참조가 없도록 한다.
- 정적인 자연물·정지 시설은 매 프레임 순회 대상에 넣지 않는다. 화면 밖 개체의 논리는 계속 진행한다. 화면 표시 생략을 게임 진행 정지로 사용하지 않는다. 화면 밖 표현의 별도 최적화는 필요할 때 검토한다.
- 기존 `SpriteFramePlayer.Update`를 제거하고 `Advance`를 중앙 표현 단계에서 호출한다. PLAN-045의 독립 검수 씬은 `PrefabAuthoringPreview`의 씬 소유 호출로 재생해 기존 미리보기를 보존한다. 자체 구동과 중앙 구동이 중첩되지 않게 한다.
- 세션 일시정지·로딩 때 월드 이동·논리 시계·애니메이션·탐색 처리를 정지하며 재개 때 정지 기간을 누적하지 않는다. 카메라·선택·저장 UI는 계속 사용할 수 있다. 개체 상태 전체를 중앙 클래스에 복제하거나 전역 static 목록으로 공유하지 않는다.

### 2-4. 이번 구현과 후속 지침의 경계

| 구분 | 이번 PLAN의 처리 | 후속 접근 경로 |
| --- | --- | --- |
| 생명체 수명·이동·상태와 View 연결 | 현재 맵·이동·저장 검증에 필요한 실제 구현 | [TECH-026 현재 기준](../decisions/TECH-026-entity-lifecycle-and-update-ownership.md#현재-기준) |
| 시설 수명·개별 상태·표현 | 기존 대표 시설을 배치/제거/복원할 최소 관리만 구현 | [TECH-026 등록 경로](../decisions/TECH-026-entity-lifecycle-and-update-ownership.md#등록과-변경의-단일-경로) |
| A* 공용 서비스 | 접수 간격·예산·결과 반환 구현. 결과 적용은 생명체 담당 관리자에서 검사 | 이 PLAN의 2-1·2-2절 |
| 첫 배양·작업 판단·건설 | 이번에는 구현하지 않고 수명/상태 전이 지침을 필수 기준으로 연결 | [4단계](../todo/pre-production/development-order/04-first-cultivation.md)·[5단계](../todo/pre-production/development-order/05-work-and-construction.md) → TECH-026 |
| 시설 가공·반복 배양 | 생산·회차 Tick·대기열·중단/재개·갱신 주기는 후속 기능에서 정의 | [5단계](../todo/pre-production/development-order/05-work-and-construction.md)·[6단계](../todo/pre-production/development-order/06-repeat-cultivation.md) → TECH-026 |
| 본편·추가 개체 유형 | 현재 기준과 적용 시점을 문서화하고 후속 PLAN에 구현·검증을 지정 | [PLAN 관리 지침](AGETNS.md) → [TECH-026 단계별 적용](../decisions/TECH-026-entity-lifecycle-and-update-ownership.md#단계별-적용과-접근-경로) |

후속 에이전트는 해당 기능의 PLAN 작성/재개 때 TECH-026을 기준 문서에 연결하고 상태 원본·수명 담당자·호출 주기·실패/복원 검증을 적는다. 문서에 미래 기능이 언급됐다는 이유로 빈 Manager·가상 필드·미구현 생산 루프를 지금 추가하지 않는다.

### 3. 세션·씬·관찰

- 세션 생성자가 맵·개체·조회·이동·시계를 연결한다. Unity 진입 컴포넌트가 공통 초기화를 호출하고 준비가 끝나면 입력을 연다. 새 전역 싱글톤·DI 프레임워크·범용 공간 인덱스 계층을 도입하지 않는다.
- 새 Gameplay 연구소 씬과 최소 Bootstrap 진입점을 준비한다. Bootstrap은 기본적으로 공통 초기화까지만 수행하며 제품 타이틀을 건너뛰어 새 판을 자동 생성하지 않는다. 개발용 시작 요청을 명시적으로 주입한 경우에만 연구소로 진입한다.
- 연구소 Editor 직접 실행도 같은 초기화·세션 생성/복원 경로를 사용한다. 개발용 고정 시작 입력과 검수 개체 추가는 Diagnostics/테스트가 제공하며 제품 씬은 Diagnostics에 의존하지 않는다. 실제 조수 선택·첫 배양 시작 연결은 4·10단계에 남긴다.
- 카메라 드래그·휠 확대/축소·맵 경계 제한, 클릭 선택·선택 해제, 일시정지·재개, 선택 개체의 종류·위치·현재 상태, 저장 성공/실패를 최소 HUD에서 확인한다. 제품 표시 문구는 주제별 CSV·Localization으로 연결한다.
- 이동 목적지 지정·시설 생성·장애물 추가/제거·조회 범위 표시는 진단 도구에서 공통 명령을 호출한다. 주인공 직접 조작·전투 명령·새 작업 UI를 제품에 추가하지 않는다.
- 새 판·로드 성공·종료 시 기존 View·선택·이벤트 구독·캐시를 정리한다. 정지 상태에서도 카메라와 선택은 가능하지만 논리 이동·세션 시각·자동 저장용 플레이 경과 시간은 진행하지 않는다.

### 4. 저장·복원

- 최소 스키마 1에 판 ID·시작 입력·맵 정의 ID와 실제 공간 변경·자연물/생명체/시설의 ID·정의 ID·위치·개별 상태·이동 목적지·시계·정지 상태·다음 ID를 기록한다. 공간 인덱스·경로·프리팹 참조는 제외한다.
- 중앙 갱신 등록 목록·A* 대기열/검색 버퍼·프레임 예산 잔여량은 저장하지 않는다. 복원 성공 후 새 세션 세대로 활성 목록을 구성하고 유효한 이동 의도에 대해 경로를 재요청한다. 취소/도착 상태에 목적지를 남겨 이동을 재개하지 않으며, 대상 ID와 필수 참조는 게시 전에 검증한다. 이전 세션의 진행 중 검색과 결과는 모두 폐기한다.
- 정의 카탈로그에서 빈/중복 ID를 검사하고, 구현된 정의의 논리 값·맵 정의를 포함한 안정적인 콘텐츠 서명을 생성한다. 표시 이름·번역·Sprite 경로는 서명에서 제외한다.
- 실제 파일 IO로 수동 저장·최신 저장 읽기·판별 격리를 구현한다. 일시정지 등을 제외한 실시간 300초 주기는 주입 가능한 시계로 연결하고 성공 시만 간격을 초기화한다. 실패 시 재시도를 제공하며 매 프레임 파일 쓰기를 반복하지 않는다.
- `current.json`·`previous.json`·`pending.json`의 검증·교체·복구는 TECH-022를 따른다. 저장 요청을 직렬화하고 판 ID·세션 세대·요청 순번으로 오래된 완료가 현재 판에 적용되지 않게 한다. 파일 IO 실패 대역을 위한 좁은 경계만 추상화한다.
- 읽기 실패·없는 정의·중복 ID·부적절한 점유·손상·버전/콘텐츠 불일치는 현재 세션과 원본 파일을 보존한 채 거절한다. 전체 후보 세션의 검사와 인덱스 재구축이 성공한 뒤에만 교체한다.
- 백업 복구는 저장 시각·진행 후퇴 안내와 명시적 확인을 거친다. 최소 확인/오류 UI를 이번에 제공하되 타이틀의 판 선택 목록은 10단계에서 연결한다.
- 이미 존재하는 `result.json`과 미확정 종료 흔적은 복원 전 검사해 재개를 차단한다. 종료 기록 작성·실제 패배/목표 완료·결과 화면은 8~10단계에서 구현한다.
- 메뉴 복귀·정상 종료가 사용할 저장 성공/실패 결과 경계를 준비하고 테스트한다. 실제 메뉴 전환·OS 종료 차단 연결과 전체 저장 목록은 10단계다. Editor Play 중지를 정상 종료 저장 완료의 증거로 사용하지 않는다.

## 결과물 저장 위치

다음 경로는 저장소 루트 기준의 구현·검수 산출물이다. 상세 실행 결과는 [검증 기록](evidence/PLAN-046/run-001/review.md)에서 확인한다. 표의 같은 행에 나열한 파일은 해당 디렉터리에 둔다. 구현 중 필요에 따라 분리하면 생성 전에 이 표를 갱신한다. Unity `.meta`는 Editor가 생성한다.

| 산출물 | 기준 루트·디렉터리·파일명 | 구분 |
| --- | --- | --- |
| 맵·자연물 정의 | `UnityProject/Assets/Scripts/Data/Definitions/World/PrototypeMapDefinition.cs`, `NaturalObjectDefinition.cs` | 구현 완료 |
| 좌표·공간 원본·인덱스·경로 | `UnityProject/Assets/Scripts/Core/Spatial/Prototype/MapCell.cs`, `MapSpatialState.cs`, `MapSpatialCommands.cs`, `UniformSpatialGrid.cs`, `GridAStarPathfinder.cs` | 구현 완료; 과거 Core/Spatial 구현과 구분 |
| 자연물 상태 | `UnityProject/Assets/Scripts/Gameplay/World/NaturalObjectState.cs` | 구현 완료 |
| 이동 상태·계산 | `UnityProject/Assets/Scripts/Gameplay/Movement/MovementState.cs`, `MovementStepper.cs` | 구현 완료; 생명체 관리자가 호출하는 보조 코드, 자체 등록 목록 없음 |
| 종류별 수명·상태 관리 | `UnityProject/Assets/Scripts/Gameplay/Creature/CreatureManager.cs`, `UnityProject/Assets/Scripts/Gameplay/Facility/FacilityManager.cs` | 구현 완료; 시설은 최소 수명·상태 연결만, 생산 기능 제외 |
| 중앙 논리 갱신·탐색 요청 | `UnityProject/Assets/Scripts/GameFlow/Session/Prototype/WorldUpdateManager.cs`, `UnityProject/Assets/Scripts/Core/Spatial/Prototype/PathRequestManager.cs`, `PathSearchState.cs` | 구현 완료; Unity Update 콜백은 없음 |
| 중앙 Unity 진입 | `UnityProject/Assets/Scripts/Presentation/World/WorldUpdateDriver.cs` | 구현 완료; Driver 한 곳에서 월드 Update 수신, 표현 연결은 아래 LaboratoryEntry·개체 View에 둠 |
| 프레임 재생의 중앙 구동 전환 | `UnityProject/Assets/Scripts/Presentation/Animation/SpriteFramePlayer.cs`, `UnityProject/Assets/Scripts/Presentation/Diagnostics/Authoring/PrefabAuthoringPreview.cs`, `UnityProject/Assets/Scripts/Tests/PlayMode/Authoring/PrefabAuthoringPlayModeTests.cs` | PLAN-045 산출물 연결 완료; 독립 검수 기능 회귀 포함 |
| 세션·ID·시계·생성 연결 | `UnityProject/Assets/Scripts/GameFlow/Session/Prototype/PrototypeSession.cs`, `PrototypeSessionFactory.cs`, `PrototypeSessionManager.cs`, `PrototypeDefinitionCatalog.cs`, `PrototypeSaveManager.cs` | 구현 완료 |
| 기존 새 개체 상태 연결 | `UnityProject/Assets/Scripts/Gameplay/Creature/CreatureRuntimeState.cs`, `UnityProject/Assets/Scripts/Gameplay/Facility/FacilityRuntimeState.cs` | PLAN-045 산출물 연결 완료 |
| 저장 DTO·직렬화 | `UnityProject/Assets/Scripts/Persistence/Snapshots/Prototype/PrototypeSessionSnapshot.cs`, `UnityProject/Assets/Scripts/Persistence/Serialization/Prototype/PrototypeSaveCodec.cs`, `PrototypeContentSignature.cs` | 구현 완료 |
| 파일 저장·복원 | `UnityProject/Assets/Scripts/Persistence/Storage/Prototype/PrototypeSaveStore.cs`, `IPrototypeSaveFileAccess.cs`, `PrototypeSaveFileAccess.cs`, `UnityProject/Assets/Scripts/Persistence/Restoration/Prototype/PrototypeSessionRestorer.cs` | 구현 완료 |
| 초기화·연구소 진입 | `UnityProject/Assets/Scripts/Presentation/Bootstrap/PrototypeBootstrap.cs`, `UnityProject/Assets/Scripts/Presentation/World/PrototypeLaboratoryEntry.cs` | 구현 완료 |
| 지형·자연물·선택 표시 | `UnityProject/Assets/Scripts/Presentation/World/PrototypeMapView.cs`, `NaturalObjectView.cs`, `WorldSelectionView.cs` | 구현 완료 |
| 카메라·선택 입력 | `UnityProject/Assets/Scripts/Presentation/Input/World/WorldCameraInput.cs`, `WorldSelectionInput.cs` | 구현 완료 |
| HUD·저장 확인 | `UnityProject/Assets/Scripts/Presentation/UI/World/WorldHudView.cs`, `SaveRecoveryView.cs` | 구현 완료 |
| 기존 프리팹·View | `UnityProject/Assets/Prefabs/Creature/MintCreature.prefab`, `UnityProject/Assets/Prefabs/Facility/CultivationFacility.prefab`, `UnityProject/Assets/Scripts/Presentation/Creature/PrototypeCreatureView.cs`, `UnityProject/Assets/Scripts/Presentation/Facility/PrototypeFacilityView.cs` | 재사용·연결 연결 완료; 원본 아트 보존 |
| 고정 맵·자연물 정의 에셋 | `UnityProject/Assets/SO/World/ForestPlainMap.asset`, `ForestTree.asset`, `StoneDeposit.asset`, `StarterBiomass.asset` | 구현 완료; 수량/통행 초기값은 검수용으로 기록 |
| 지형 타일·임시 표시 | `UnityProject/Assets/SO/World/Tiles/Temp_GrassTile.asset`, `Temp_BareGroundTile.asset`, `UnityProject/Assets/Prefabs/World/NaturalObject/Temp_NaturalObject.prefab` | 구현 완료; 임의 표시로 기능 검증 |
| 임시 Sprite | `UnityProject/Assets/Sprites/World/Prototype/Temp_Grass.png`, `Temp_BareGround.png`, `Temp_Tree.png`, `Temp_Stone.png`, `Temp_Biomass.png` | 구현 완료; 단순 구분용 임의 에셋, 정식 제작 아님 |
| 제품 씬·HUD | `UnityProject/Assets/Scenes/Gameplay/Bootstrap/PrototypeBootstrap.unity`, `UnityProject/Assets/Scenes/Gameplay/Laboratory/PrototypeLaboratory.unity`, `UnityProject/Assets/Prefabs/UI/World/Temp_WorldHud.prefab`, `Temp_SaveRecovery.prefab` | 구현 완료; 기존 Temp 씬 보존 |
| 제품 텍스트 | `UnityProject/Assets/CSV/Localization/PrototypeWorld.csv`; `UnityProject/Assets/SO/Localization/Tables/PrototypeWorld/PrototypeWorld.asset`, `PrototypeWorld Shared Data.asset`, `PrototypeWorld_ko.asset`, `PrototypeWorld_en.asset` | CSV·테이블 생성 완료; 설치된 Localization 패키지로 표시 연결 |
| 검수 씬·도구 | `UnityProject/Assets/Scenes/Diagnostics/World/WorldFoundation.unity`, `UnityProject/Assets/Scripts/Presentation/Diagnostics/World/WorldFoundationPreview.cs`, `UnityProject/Assets/Scripts/Editor/World/WorldFoundationSetup.cs` | 구현 완료; 공통 제품 처리 호출 |
| Edit Mode 검사 | `UnityProject/Assets/Scripts/Tests/EditMode/Foundation/World/MapSpatialTests.cs`, `SpatialQueryTests.cs`, `MovementPathTests.cs`, `WorldPersistenceTests.cs` | 구현 완료 |
| 중앙 갱신·요청 처리 검사 | `UnityProject/Assets/Scripts/Tests/EditMode/Foundation/World/WorldUpdateTests.cs`, `PathRequestTests.cs` | 구현 완료 |
| Play Mode 검사 | `UnityProject/Assets/Scripts/Tests/PlayMode/World/WorldFoundationPlayModeTests.cs`, `DoomInc.World.PlayMode.Tests.asmdef` | 구현 완료; Editor Play Mode 전용 |
| 런타임 저장 | `Application.persistentDataPath/PrototypeSaves/<RunId>/current.json`, `previous.json`, `pending.json` | 실행 시 생성; 기존 사용자 데이터와 테스트 격리 |
| Editor 검수 저장 | `UnityProject/Temp/PLAN-046-Saves/<CaseId>/<RunId>/current.json`, `previous.json`, `pending.json`, `result.json`, `result.pending.json` | 격리 검수용 생성; 종료 기록은 거절 검증용 fixture |
| 검증 색인·실행 기록 | `docs/plans/evidence/PLAN-046/README.md`; `run-001/environment.json`, `editmode.xml`, `playmode.xml`, `unity.log`, `spatial-observations.json`, `save-recovery.json`, `environment-restore.json`, `review.md` | 생성 완료 |
| 화면 증거 | `docs/plans/evidence/PLAN-046/run-001/world-overview.png`, `selection-and-path.png`, `save-restored.png`, `save-failure.png` | 생성 완료 |
| 계획·결정·접근 경로 | 이 PLAN, [TECH-024](../decisions/TECH-024-map-spatial-query-direction.md), [PLAN MAP](README.md), [3단계](../todo/pre-production/development-order/03-world-and-session.md) | 후보 작성 시 변경 |

검수 재실행은 `run-002`부터 증가시키며 기존 증거를 덮어쓰지 않는다. 최초 경로를 지정했어도 실행 전 빈 증거 폴더를 만들지 않는다. 사용자 저장 루트를 테스트가 청소하거나 덮어쓰지 않는다.
새 아트 제작 요청은 현재 발행하지 않는다. 임시 자연물·바닥·HUD의 교체 대상과 사용 위치를 구현 결과에 기록한다. 정식 Sprite가 필요해지면 독립 아트 절차에 따라 `UnityProject/Assets/Sprites/Require/PLAN-046/README.md`를 작성·연결한다. 이 경로는 조건부 예정이며 현재 미생성이다.

## 작업 목록

- [x] Spatial Hash·Uniform Grid·경로 탐색의 역할, 포함/유보 범위와 검증 기준 검토
- [x] 결과물 파일명·확장자·검수 위치와 선행 문서 연결
- [x] 후속 검토 전체 반영: 중앙 갱신, A* 접수 간격/작업 예산/공정성, 재탐색 집중 완화, 대기/취소/오래된 결과, 장애물 안전성, 시간 독립, 복원 후 목록/요청 재구축
- [x] 실행 승인 후 유일한 active PLAN으로 전환하고 실제 Unity 환경·기존 변경 확인
- [x] 고정 맵 정의·좌표·셀 상태·개체 ID·세션 수명 구현
- [x] Uniform Grid 등록/갱신/제거·범위/최근접 조회 구현
- [x] 중앙 Update·종류별 단일 수명 경계·내부 활성 목록·개체 View 표시 호출·프레임 재생 전환 및 기존 검수 씬 연결
- [x] A* 요청 간격·대기열·프레임 예산·중단/재개·오래된 결과 폐기 구현
- [x] 논리 이동·경로 재사용/무효화·대기/취소 상태·장애물 안전성과 일시정지 연결
- [x] Tilemap·프리팹·카메라·선택·최소 HUD와 공통 초기화 연결
- [x] JSON 저장·파일 교체·실패 보존·백업 확인 복구·호환 검사·후보 세션 복원 연결
- [x] 검수 장면과 필요한 Edit/Play Mode 검사, 실제 사용자 조작 검수 수행
- [x] 일반 플레이의 기본 비용 관찰, 한계·임시 아트·미구현 후속 범위 기록
- [x] TECH-024의 실제 채택값·근거·검증 링크 및 단계 확인 결과 갱신

## 완료 기준과 검증 방법

| 기준 | 실행할 검증 | 필요한 증거 |
| --- | --- | --- |
| 250 × 250 맵과 공간 상태 일치 | 경계 좌표·셀/월드 왕복·다중 칸 점유·맵 밖/중복 배치 거절, 전체 맵 생성 및 자연물 변경 표시 | Edit Mode 결과·전체 맵 화면 |
| 공간 조회 정확성 | 작은 수작업 데이터와 고정 입력의 단순 전체 조회를 기준으로 원/사각/최근접 결과 비교. 빈 영역·반경 밖·동률·버킷/맵 경계·다중 버킷 시설·생성/이동/제거 확인 | SpatialQueryTests·관찰 JSON |
| 경로·변경 반영 | 작은 맵의 알려진 최저 비용/독립 Dijkstra 기준과 A* 비교, 대각 모서리·막힌 목적지·도중 장애물 추가/제거·목표 제거·변경 없는 경로 재사용 확인 | MovementPathTests·경로 화면 |
| A* 주기·예산·공정성 | 주입 시계로 0.19/0.20초 접수, 변경 없는 대상 미요청, 우선 요청의 접수 대기 생략, 소수 요청과 작은 예산으로 여러 프레임 분할/공정성/역추적 분할 검증. 분할 전후 동일 경로 비용, 프레임 처리 상한 확인 | PathRequestTests·관찰 JSON; 고부하 시나리오 아님 |
| 오래된 결과·이동 상태 | 검색 중 목표 변경/제거·시작 셀/통행 버전 변화·새 판/복원 후 결과 거절. 탐색 대기/중·도달 불가·취소 구분, 취소 후 재이동 없음 | PathRequestTests·HUD 기록 |
| 이동·장애물 안전성 | 현재 셀·이동 구간·대각 보호 셀의 장애물 추가 거절과 원본 불변, 미래 경로 변경 시 안전 정지, 여러 프레임 시간 분할의 동일 이동 결과·중간 셀 검사 | MovementPathTests·Play Mode 결과 |
| 중앙 갱신·수명 | 개체별 반복 Unity 콜백과 외부 다중 등록 없음, 종류별 담당 외 개체 미갱신, 등록/제거 한 번으로 공간·A*·View 정리, 상태 전이와 내부 활성 목록 일치, 한 프레임의 View 중복 진행 없음, 순회 중 생성/제거·View 숨김/재표시·정지/재개·화면 밖 진행·두 세션 격리 확인 | WorldUpdateTests·Play Mode 결과·소스 확인 |
| 갱신/탐색 중 저장 복원 | 탐색 대기/진행·이동·도착·취소 상태에서 저장하고 원본 ID/위치/유효 목표만 복원. 중앙 목록·검색 버퍼 재구축, 이전 세션 결과 적용과 중복 등록 없음 | WorldPersistenceTests·저장 복원 보고 |
| 상태와 화면 일치 | 선택/해제·카메라·확대·UI 클릭의 월드 입력 차단·정지/재개·View 보간·진단 명령의 공통 처리 확인 | Play Mode 결과·수동 검수 기록 |
| 실제 파일 왕복 | 서로 다른 두 판의 저장을 격리하고 개체 ID·정의·체력·위치·맵 변경·시계·정지·목적지·다음 ID 복원. 캐시는 재구축하고 View는 중복 없이 생성 | 저장 복원 보고·복원 화면 |
| 실패·호환성 보존 | 단계별 파일 쓰기/검증/교체 실패 주입, 손상·없는 정의·중복 ID·잘못된 점유·스키마/서명 불일치·복구 취소/확인/실패·종료 흔적 거절 | 파일 해시/상태 전후 비교·오류 화면 |
| 저장 시점·늦은 완료 | 주입 시계로 299/300초·정지/로딩 제외·성공 초기화/실패 유지, 이전 세션의 늦은 완료 차단, 저장 실패 시 전환 허가 안 됨 확인 | WorldPersistenceTests·보고 |
| 반복 실행과 정리 | Bootstrap 개발 진입과 연구소 직접 실행, 준비 실패/재시도, 새 판/로드/종료 반복, Domain Reload 켬/끔에서 중복 이벤트·View·ID·선택 잔여 없음 | Play Mode 결과·환경 복원 기록 |
| 기본 비용 파악 | 정상 250 × 250 맵과 소수 검수 개체에서 활성/정적 개체 수·중앙 호출 수·조회 후보 수·요청 대기 시간·프레임별 탐색 처리 수·시간·할당량 관찰. 환경·실제 개체 수·버킷 크기·접수 간격·예산을 함께 기록 | spatial-observations.json; 성능 보장/스트레스 통과로 표현하지 않음 |
| 텍스트·참조·화면 | 필요한 CSV/테이블 키와 한국어·영어 표시, 1280×720·1920×1080에서 선택/저장 UI 조작·가독성, Editor 컴파일·누락 참조 검사 | 검수 기록·화면·로그 |
| 선행 기능 보존 | PLAN-045의 정의 공유·개별 상태 독립·Prefab 편집 연결 중 변경 영향이 있는 검사만 회귀 | 해당 테스트 결과 |
| 저장소·환경 보존 | 문서 링크·PLAN 상태·차이 검사, 사용자 변경/저장·기존 씬·에셋·Editor 설정 보존/복원 | 문서 결과·환경 복원 기록 |

빌드·고부하 테스트는 [검증 지침](../agents/verification.md)에 따라 명시적 요청 없이 실행하지 않으며 기본 완료 조건에서 제외한다. PC 출시 방향과 현재 Editor의 빌드 타깃은 구분하고, 이번에는 플랫폼을 전환하지 않는다. Editor 검증으로 출시 성능·PC Player 종료·Android 동작을 확인했다고 기록하지 않는다.
프로세스 강제 종료·전원 차단 내구성 전체 검증과 실제 OS 정상 종료 연결은 미검증 한계로 남긴다. 이번 파일 실패 검사는 제품 저장을 손상시키지 않는 격리 루트·실패 주입으로 수행한다.

## 현재 상황과 다음 행동

- 마지막 확인: 2026-12-01 승인 범위 구현·검수를 완료했다. Edit Mode 33/33, Play Mode 8/8 통과. [실행 증거](evidence/PLAN-046/run-001/review.md)에 화면·실패 처리·비용·한계를 기록했다.
- 다음 행동: active 0개로 대기한다. 다음 개발은 [4단계 첫 배양](../todo/pre-production/development-order/04-first-cultivation.md)의 PLAN 작성·승인 후 진행한다. 다음 PLAN을 자동 활성화하지 않았다.
- 채택값: 버킷 8칸, 이동 2칸/초, 일반 요청 0.2초, 프레임 예산 256, 동시 검색 2개·순환 32회. 실제 작업 거리·배정 동률·동적 회피는 후속 기능에서 결정한다. 본편의 수명·상태 접근 경로는 TECH-026을 유지한다.
- 알려진 문제: 문서 검사에는 이전 PLAN-001~043의 기획 이동에 따른 기존 링크 오류 213건이 있다. 과거 증거·기획 링크를 이번 기능 범위에 섞어 수정하지 않는다.

## 검증 결과

| 날짜 | 대상·환경·실행 방법 | 기대 결과·실제 결과 | 판정·증거 |
| --- | --- | --- | --- |
| 2026-12-01 | 후보 작성 전 `node scripts/validate-agent-docs.mjs` | PLAN 45개·active 0개, 기존 링크 오류 213건 | 상태 확인. 전체 검사 통과 아님 |
| 2026-12-01 | 후보 작성 후 `node scripts/validate-agent-docs.mjs`, 변경 문서 `git diff --check` 및 신규 PLAN 공백 검사 | PLAN·목록 각 46개, active 0개. 기존 링크 오류 213건 유지, 신규 링크/상태/줄 수 오류 없음. 공백 오류 없음 | 후보·목록 일치. 전체 문서 검사는 기존 오류 때문에 실패 |
| 2026-12-01 | 중앙 갱신·전체 검토 반영 후 문서 검사 및 경로/범위 대조 | PLAN·목록 각 46개·active 0개 유지. 신규 오류 없음, 기존 링크 오류 213건 유지. SpriteFramePlayer의 현재 개별 Update를 읽어 전환 대상에 포함 | 설계 문서 검증. 코드 변경·Unity 검증 아님 |
| 2026-12-01 | 갱신 분류 보완 후 `node scripts/validate-agent-docs.mjs` 및 접근 경로 대조 | PLAN·목록 각 46개·active 0개, 기존 오류 213건 유지·신규 오류 없음. TECH-025의 분류와 PLAN의 담당 관리자·산출물·검증 기준 연결 | 문서 검증. 구현 미실행 |
| 2026-12-01 | 종류별 단일 수명 경계 단순화 및 후속 접근 경로 검사 | PLAN·목록 각 46개·active 0개. 기존 링크 오류 213건 외 신규 오류 없음. TECH-026을 PLAN 관리·구현·아키텍처·3~6단계에서 참조하고, 독립 보간/애니메이션 관리자 산출물을 제거 | 문서 검증. 코드·씬 변경 및 Unity 테스트 없음 |
| 2026-12-01 | 최종 Unity 6000.3.27f1 Editor 검사 | Edit Mode 33/33, Play Mode 8/8 통과. 종료 목록·명령 차단 보완 후 재검사 포함 | [기능·회귀 결과](evidence/PLAN-046/run-001/review.md#기능-검증) |
| 2026-12-01 | 실제 파일·실패 주입·ko/en 화면·직접 Play 반복 | 저장/복구·실패 보존, 720p/1080p, Domain Reload 켬/끔 확인 | [화면·복원·환경 증거](evidence/PLAN-046/README.md) |
| 2026-12-01 | 기본 비용·할당 관찰·보존 | 소수 이동 개체 관찰만 수행. 할당 API의 0 반환 한계는 별도 Profiler 카운터로 보완. 기존 폰트 해시·Editor 설정 복원 | [최적화 관찰과 한계](evidence/PLAN-046/run-001/review.md#최적화-관찰) |
| 2026-12-01 | 완료 문서·저장소 검사 | PLAN/목록 46개·active 0개, 기존 링크 오류 213건만 유지. 신규 상태/경로/줄 수 오류·공백 오류·신규 에셋 meta 누락 없음 | [문서 출력](evidence/PLAN-046/run-001/document-validation.txt) |

## 관련 결정과 상태 전환

- 2026-12-01: `active` → `completed`. 승인 범위의 구현·필수 검증 완료. 빌드·고부하·OS 종료 연결은 원래 제외 범위로 남긴다.

- 2026-12-01: `proposed` → `active`. 사용자 “PLAN을 승인할게”의 명시적 실행 승인. 기존 코드·에셋 변경을 보존하고 현재 명세 범위만 실행한다. 빌드·고부하 검증은 포함하지 않는다.
- TECH-024의 권고안을 이번 후보의 배열 격자·A*·기본 갱신 정책으로 구체화했다. 실제 구현·성능 검증은 아직 없다.
- 2026-12-01 후속 검토 반영: TECH-025의 중앙 갱신과 A* 간격/예산·재탐색 집중 완화·상태 전이·장애물 안전성·시간 독립·복원 검증을 추가했다. 소규모 요청 처리까지 이번 범위로 확대하고 고급 최적화·고부하 검증은 계속 제외한다. `proposed`를 유지한다.
- 2026-12-01 이전 분류안: 기능별 독립 등록 관리자·다중 그룹을 검토했다. 이후 상태 관리 복잡성 검토와 사용자 요청으로 아래 TECH-026 기준에 대체되었다. 현재 구현 지시로 사용하지 않는다.
- 2026-12-01 현재 결정: [TECH-026](../decisions/TECH-026-entity-lifecycle-and-update-ownership.md)에 따라 종류별 단일 수명 책임·개체 상태 원본·View 표시로 단순화했다. 독립 보간/애니메이션 관리자와 등록 목록은 제외한다. 현재 필요한 기반만 구현 예정으로 두고 시설 생산·작업 판단·본편 확장은 위 2-4절의 필수 지침과 접근 경로로 남긴다. `proposed` 유지, 구현 미실행.
- 2026-12-01: 신규 → `proposed`. 사용자 요청에 따라 검토 결과를 포함한 계획을 작성했다. 실행 승인 전이며 active로 전환하지 않았다.
