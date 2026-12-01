---
id: PLAN-048
type: development
status: proposed
title: 프로토타입 5단계 자율 작업과 첫 건설
updated: 2026-12-02
---

# PLAN-048 프로토타입 5단계 자율 작업과 첫 건설

## 목표

첫 배양으로 태어난 민트색 개체가 작업표에 따라 채취·운반·건설·가공을 수행한다. 플레이어가 바닥과 가공대를 예약하고 건설 부품의 목표 재고를 설정하면, 지면 자재 공급 → 가공대 완공 → 부품 생산 → 소형 창고와 배양시설 완공으로 이어진다. 창고의 생체 원료로 자기 유지 보충까지 수행하며, 도중에 저장하고 불러와도 물품·작업·예약·진척이 보존된다.

이번 결과는 **5단계 운영·건설 루프**다. 완공한 배양시설에서 종을 고르고 반복 배양하는 기능은 6단계에서 연결한다.

## 범위와 요청 근거

- 2026-12-02 사용자 요청: 다음 5단계 개발을 위한 PLAN 작성. 현재는 후보 문서 작성만 승인됐으며 구현 착수 승인은 아니다.
- 포함: 민트 작업 가능 목록과 개체별 작업 역량, 작업표·자율 선택·강제 지시, 자연 채취·실물 이동·공급 예약, 바닥·가공대·소형 창고·배양시설의 배치와 건설, 가공대 직접 작업·부품 목표 재고, 창고 허용 자원·목표량·실제 용량, 유지 보충, 해당 UI·저장·복원·검증.
- 제외: 주머니 개체와 시설 반복 배양·비교 UI(6), 벽·문·지붕·방 판정·연구(7), 전투·구조·치료·수리·파괴(8), 재활용·후속 생산시설과 연구 장비(9), 타이틀/이어하기·메인 복귀/정상 종료 제품 연결(10), 정식 아트 전체 교체·최종 밸런스(11). 완공 시설의 철거·이동도 이번에 추가하지 않는다.
- 이전 Thing/Worker/Job·건설·물류 구현을 실행 기반으로 재사용하지 않는다. PLAN-045~047의 새 프로토타입 정의·세션·공간·이동·저장·표현 경계를 확장한다. 기존 그림/모션은 규격과 참조를 확인한 뒤 재사용할 수 있다.

## 기준 문서와 선행 조건

- 순서: [5단계](../todo/pre-production/development-order/05-work-and-construction.md), [4단계 완료 PLAN-047](PLAN-047-prototype-first-cultivation.md), [3단계 PLAN-046](PLAN-046-prototype-world-and-spatial-foundation.md), [2단계 PLAN-045](PLAN-045-prototype-prefab-authoring.md).
- 규칙: [작업](../game-design/systems/work.md), [물류](../game-design/systems/logistics.md), [건설](../game-design/systems/construction.md), [생산](../game-design/systems/production.md), [자원](../game-design/systems/resources.md), [생명체](../game-design/systems/creatures.md), [유지](../game-design/systems/maintenance-and-loss.md), [실외 기본 기능](../game-design/systems/rooms.md#시설-효과와-추가-논의), [UI](../game-design/experience/interface.md), [프로토타입 범위](../agents/pre-production/direction/scope.md).
- 공통 계약: [TECH-022 상태·ID·저장](../decisions/TECH-022-prototype-state-and-persistence-contracts.md#적용-범위), [저장 정책](../game-design/experience/wireframes/session/README.md#저장과-재개), [TECH-024 공간](../decisions/TECH-024-map-spatial-query-direction.md), [TECH-026 종류별 수명·갱신](../decisions/TECH-026-entity-lifecycle-and-update-ownership.md), [TECH-027 생성값·트레잇](../decisions/TECH-027-first-cultivation-and-individual-stats.md).
- 작업 기준: [작업 절차](../agents/workflow.md), [PLAN 관리](AGETNS.md), [기획 해석](../agents/game-design.md), [구현](../agents/implementation.md), [아키텍처](../agents/architecture.md), [객체 설계](../agents/object-design.md), [추상화](../agents/abstraction.md), [프로젝트 구조](../agents/project-structure.md), [스크립트 구조](../agents/script-structure.md), [명명](../agents/naming.md).
- 실행 시 함께 적용: [씬 흐름](../agents/scene-flow.md), [Unity 에셋](../agents/unity-assets.md), [Localization](../agents/localization.md), [아트](../agents/art-assets.md), [하네스](../agents/harness.md), [검증](../agents/verification.md), [Unity 도구](../agents/unity-tools.md).

### 확인한 현재 구현

- PLAN-047은 completed이고 active PLAN은 0개다. 첫 조수 배양·민트 탄생·기본 능력치/트레잇·실물 원료·저장 스키마 2가 구현됐다. 과거 검증 수치를 이번 기능의 검증으로 승계하지 않는다.
- `CreatureRuntimeState`에는 능력치·체력·이동만 있고 일반 작업표·작업 역량·유지 상태는 없다. `FacilityRuntimeState`에는 정의·내구도만 있다.
- `PrototypeItemState`의 보관처는 지면과 휴대용 도구뿐이다. 개체 짐·건설 현장·시설 입력/출력·창고를 이번 단계에서 확장해야 한다.
- `ForestTree.asset`·`StoneDeposit.asset`에는 아직 채취 자원/수량이 연결되지 않았다. 보이는 자연물을 그대로 생산 가능한 대상으로 간주하지 않는다.
- `WorldUpdateManager`는 A* → 인간 → 생명체 → 시계 → 저장 경계/표현을 조율한다. 시설의 실제 수요·가동 처리와 작업 판단 순서를 추가하되 종류별 소유를 유지한다.

## 승인 대상으로 구분한 게임 규칙 제안

아래는 원본 기획에서 미정인 사항을 5단계 구현에 필요한 만큼 좁힌 **제안**이다. PLAN 작성만으로 확정하지 않는다. 사용자 승인 시 채택/수정 내용을 담당 기획에 먼저 기록한다. 기존 확정 규칙은 이 표로 변경하지 않는다.

실제 플레이에서는 자재가 모자라도 예약할 수 있고, 민트가 필요한 만큼 모으고 나른다. 부품이 없으면 가공대의 목표를 올려 생산하고, 지을 위치가 마음에 들지 않으면 미완성 예약을 취소한다. 아래 규칙은 이 흐름에서 첫 창고 부재·원료 중복 배정·전량 취소 손실·유지 부족 때문에 복구가 막히는 일을 방지하기 위한 제안이다.

| 항목 | 이번 제안과 플레이 결과 | 승인 후 규칙 원본 |
| --- | --- | --- |
| 작업표 | 열 순서 건설·가공·채취·운반, 중요도 1~4(1이 가장 높음), 민트 기본값 1·2·3·4. 중요도 4인 작업도 가능한 일로 남는다. 작업 비활성화 토글은 추가하지 않는다. | work.md, interface.md |
| 작업 인원·거리 동률 | 현장 건설/가공 작업자와 자연물 채취자는 대상당 1명. 자재는 여러 운반자가 분담 가능. 긴급도 → 개체 중요도 → 왼쪽 열 → 가까운 대상 순, 거리까지 같으면 먼저 생성된 일감 순으로 안정적으로 선택한다. 현장 자체의 별도 수동 중요도는 이번에 도입하지 않는다. | work.md, construction.md |
| 수요 기반 채취 | 건설·가공·창고 목표량의 미충족 수요에서 채취 일감을 만든다. 같은 원료의 기존 실물·운반/채취 배정분을 먼저 차감한다. 수요 없는 자연물을 자동으로 전부 캐지 않는다. 강제 채취는 지정 자연물에서 한 짐 분량을 채취해 지면에 놓는 한 건이다. | work.md, resources.md |
| 건설 소비·취소 | 재료 전량 도착 후 작업하고 **완공 시 한 번 소비**한다. 미완성 예약은 언제든 취소하며 도착한 미소비 물품은 현장 지면에 전량 남고 진척은 버린다. 집기 전 공급 예약은 해제, 운반 중 짐은 새 수요/허용 창고로 돌리고 갈 곳이 없으면 안전한 현재 칸에 내려놓는다. | construction.md, logistics.md |
| 예약 이동·바닥 의존 | 재료 도착/작업 시작 전만 예약 이동 가능. 기존 공급 배정은 정리하고 새 위치에서 다시 요청한다. 자동 추가된 미완성 바닥은 다른 시설 예약·명시적 바닥 주문이 참조하지 않을 때만 함께 취소한다. 이미 완공된 바닥은 남긴다. | construction.md |
| 공사와 통행 | 미완성 현장은 다른 시설 예약을 막지만 통행은 막지 않는다. 시설 완공부터 실제 점유/통행을 적용한다. 작업 위치는 점유 밖의 접근 가능한 칸이며 완공 영역에 개체/지면 물품이 있으면 밀어내거나 삭제하지 않고 완공 대기한다. 물품 반출과 개체 이탈 후 재검사한다. 현장 보관처의 건설 재료는 이 장애물 검사에서 제외한다. | construction.md |
| 가공 회차 | 한 가공대에 현재 회차 1개, 재료 전량 도착·작업자 도착·출력 공간 확보 후 입력을 한 번 소비한다. 작업자가 떠나면 회차/진척을 보존하고 다른 가능한 작업자가 이어간다. 목표 감소는 미시작 요청을 취소하지만 이미 시작한 한 회차는 마친다. 별도 진행 회차 폐기/환불 버튼은 만들지 않는다. | production.md |
| 부품 목표 재고 | 시설별 목표를 설정하되 같은 생산물은 연구소 전체의 **사용 가능한 완성 실물 + 확정된 미완료 회차 산출 예정량**과 비교한다. 여러 가공대 목표는 합이 아닌 최댓값을 공유 목표로 삼는다. 건설 등에 배정/투입한 물품은 사용 가능 재고에서 제외하며 미시작 회차도 산출 예약을 가져 중복 주문을 막는다. 목표 기본값 0, 마지막 한 회차의 초과 생산 허용. | production.md, logistics.md |
| 창고와 공급 | 자원별 허용/목표량과 전체 실제 용량을 구분한다. 신규 창고는 모두 허용·목표량 0, 플레이어가 필요한 비축량을 설정한다. 시설 주문 공급이 단순 비축 정리보다 우선한다. 창고 간 자동 균등화는 하지 않고, 시설은 지면·창고·시설의 자유 물품에서 직접 조달한다. 허용 해제/목표 감소가 이미 있는 물품을 삭제하지 않는다. | logistics.md |
| 유지 보충 | 탄생 시 유지량 최대, 활동 시간에 따라 감소. 보충 기준에 닿으면 안전한 작업 구간 종료 후 창고의 미배정 생체 원료를 예약해 스스로 보충한다. 빈 창고에는 소량의 보충 수요를 만들고, 창고/원료가 없으면 기다리며 일을 모두 멈추지 않고 공급 복구 작업을 계속한다. 0에서는 작업 속도만 낮추며 이동·운반량·체력·작업 권한은 유지한다. | maintenance-and-loss.md, logistics.md |
| 중단 경계 | 일반 작업표 변경/보충은 채취·건설·가공 최대 게임 시간 1초 구간 또는 현재 운반 배달 완료 뒤 재선택. 강제 지시/취소는 즉시 적용하고 기존 짐은 현재 칸에 내려놓는다. 접근 불가 강제 작업은 이유를 표시하고 종료하여 평소 작업으로 돌아간다. | work.md |

### 조절 가능한 개발 초기값 제안

최종 밸런스가 아니다. 승인된 규칙 안에서 SO로 조정하고 실제 검수값을 기록한다. 수치 때문에 콘텐츠/손실 규칙이 달라지면 원본 기획과 함께 다시 검토한다.

| 대상 | 초기값 |
| --- | --- |
| 민트 작업 역량 | 채취·건설·가공 각각 0.8~1.2 작업량/초를 독립 균등 실수 추첨, 운반량 4~6개를 독립 균등 정수 추첨. 가능한 작업과 성능은 별개다. |
| 채취 | 목재·석재·생체 원료 1개당 작업량 1. 나무 20개·돌 20개, 기존 초반 생체 원료 총량 50/첫 배양 비용 10 유지. 나무 고갈 후 게임 시간 300초 뒤 재생, 돌과 생체 원료 재생 없음. |
| 바닥 | 1칸당 목재 또는 석재 1개·작업량 2. 같은 기본 바닥의 재료 선택이며 능력 보너스 없음. |
| 가공대 | 2×1칸·목재 6+석재 2·작업량 10, 바닥 비용 별도. 입력은 현재 회차만, 출력 보관량 부품 10개. |
| 부품 가공 | 선택 레시피 목재 2 또는 석재 2 → 부품 1, 회차 작업량 2. 실외 가공 속도 ×0.75. 레시피 변경은 현재 회차 종료 후 적용. |
| 소형 창고 | 2×2칸·부품 4·작업량 8, 바닥 별도. 실외 총 100개 수용, 예약된 입고도 용량을 차지한다. 실내 효과는 7단계에서 결정. |
| 배양시설 | 기존 프리팹과 논리 점유를 대조한 2×2칸·부품 6·작업량 12, 바닥 별도. 이번에는 완공/선택까지, 배양 기능은 6단계. |
| 유지 | 최대 100, 게임 시간 초당 0.1 감소, 30 이하에서 보충 시도. 생체 원료 1개로 50 회복(최대 초과는 버림), 창고에서 1초 보충 후 소비. 유지량 0일 때 채취·건설·가공 속도 ×0.5, 보충 후 정상화. |

시작 목재 20·석재 10에서 세 시설 바닥 10칸을 목재로 깔고 가공대 몸체 6목재+2석재를 쓰면 목재 4·석재 8이 남는다. 창고/배양시설 부품 10개에는 재료 20개가 필요하므로 추가 채취 8개가 필요하다. **첫 가공대는 시작 자재만으로 건설 가능하고 다음 시설에는 자연 채취가 실제로 필요하다.** 건설 배치가 첫 채취/출입을 가로막지 않는 위치로 제품 흐름을 검수한다.

## 구현 설계

### 개체별 능력과 작업 선택

- 종별 SO는 수행 가능한 작업 목록과 해당 작업의 생성 범위를 편집한다. 개체에는 한 번 확정한 작업 역량·기본 작업표·유지 상태를 둔다. 기본 체력/속도/트레잇의 TECH-027 경계를 유지하고 별도 특화 플래그·건축가 하위 타입을 만들지 않는다.
- 작업 역량은 탄생 난수열에서 항목별 독립 추첨하고 저장값으로 복원한다. 없는 작업의 성능을 채우거나 로드 때 재추첨하지 않는다. 기존 빠른 발은 이동 속도에만 적용하며 새 작업 트레잇은 이번에 추가하지 않는다.
- 인간의 공통 체력/이동 계산은 재사용한다. 주인공을 작업자로 등록하지 않고 조수의 첫 배양 처리도 유지한다. 인간의 일반 자율 작업/연구 성능 확장은 각 후속 단계에서 한다.
- 자율 선택은 실행 가능한 일만 대상으로 한다. 운영 수요와 단순 창고 비축 긴급도를 구분하고 실제 작업 가능 목록·재료·접근·작업 자리/운반 몫을 검사한 뒤 원자적으로 배정한다. 대기 중 가공 작업자가 직접 조달할 수 없는 재료를 무한히 기다리며 유일한 채취자를 붙잡지 않게 작업자 배정을 풀고 채취 등 다른 일을 고른다. 시설 회차는 남는다.
- 운반 우선이면 가공 주문의 재료를 내려놓은 시점에 그 운반 한 건을 끝내고 작업표로 돌아간다. 가공 우선이면 도착분을 사용하고 **다른 개체가 맡지 않은 부족분만** 직접 조달한다. 직접 조달도 같은 공급 예약 계약을 사용한다.
- 강제 작업은 가능한 종류·구체 대상·필요 수량을 공통 명령에서 검사한 뒤 수락한다. 잘못된 명령으로 기존 작업을 먼저 취소하지 않는다. 건설은 현장 1건, 가공은 현재/다음 1회차, 운반은 목적지 수요의 한 짐으로 종료하고 기본 작업표로 복귀한다.

### 실물·예약·채취

- 물품의 유일한 원본은 `PrototypeItemManager`의 기록이다. 지면/휴대용 도구/개체 짐/현장/시설 입력·출력/창고 중 보관처 하나만 갖는다. 개체·창고 패널의 재고는 조회 결과이며 별도 가변 수량을 갖지 않는다.
- 출고 원천의 실물 예약과 수요처 입고 예약을 연결한다. `미배정 부족 = 필요량 - 도착한 미소비량 - 유효한 미도착 배정량`. 집기 전 맡은 몫과 집은 짐을 중복 계산하지 않는다. 출고 수량·입고 필요량·운반 한도·보관 용량을 동시에 검사한다.
- 집기/분할/내려놓기/소비는 단일 명령 경계에서 ID·물품·예약을 함께 확정한다. 실패 시 일부 물품이나 ID만 확정하지 않는다. 이미 끝난 명령/완공을 다시 호출해도 자원이 늘거나 다시 소비되지 않는다.
- 채취 완료 시 자연물 잔량을 줄이고 실제 지면 물품을 만든다. 자연물의 점유·접근 칸과 소진을 함께 갱신한다. 채취 배정분은 미래 실물이며 운반 가능한 재고로 세지 않는다. 원료 부족·이미 채취 중·운반 대기를 구분한다.
- 자유 물품과 특정 현장/회차에 도착한 배정 물품을 구분한다. 진행 중인 다른 주문의 재료를 직접 조달 원천으로 빼앗지 않는다. 취소로 용도가 풀린 미소비 재료만 자유 물품으로 전환한다.
- 나무 재생은 원본 자연물의 잔량/재생 예정 시각을 유지하고 공간 변경 경로로 처리한다. 예정 시각이 된 소수 대상만 검사하며 시설/현장/개체/물품이 차지하면 재생을 기다린다. 모든 자연물의 개별 Update나 전체 매 프레임 순회를 추가하지 않는다. 버섯/추출기 등 새 콘텐츠는 이번에 만들지 않는다.
- 대상 삭제·취소·접근 불가·세션 종료 시 담당 작업과 공급 배정을 함께 정리한다. 일반 운반의 경로 차단도 무기한 물품 예약으로 남기지 않고 재시도 한계 후 짐을 안전하게 내려놓고 미배정 수요로 돌린다. 다른 운반자의 유효한 몫은 해제하지 않는다.

### 건설·시설·유지

- 바닥 단일/드래그 예약, 시설 선택/배치 미리보기, 실제 footprint의 겹침/맵 경계/자연물 검사, 부족한 바닥의 자동 동반 예약을 공통 명령으로 제공한다. 가능 위치는 원래 색 반투명, 불가 위치는 빨강이며 자재 부족은 배치 불가로 취급하지 않는다. 격자선은 표시하지 않는다.
- 재료는 지면 묶음에서도 직접 가져온다. 바닥 완공 후 시설 작업을 허용한다. 같은 바닥의 중복 예약·중복 비용을 막고 총비용/부족분을 보여준다. 재료 선택은 바닥·레시피의 명시 설정이며 공급자가 임의로 대체하지 않는다.
- 현장의 전량 도착·진척·완공 여부는 현장에 남는다. 완공은 비용 소비 → 현장 종료/점유 전환 → 시설 등록을 하나의 변경으로 확정한다. 늦은 A* 결과로 완공 시설 안에 들어가지 못하게 통행 버전을 갱신한다.
- 완공을 막는 지면 물품은 창고가 없어도 인접한 안전 지면으로 옮기는 현장 정리 운반 일감을 제공한다. 영역 안 개체는 자기 종류별 이동 경로로 빠져나오게 요청하고 안전한 칸이 없으면 이유를 표시한다. 물품 반출 수요 자체가 없어 완공 대기가 영구화되지 않게 한다.
- 가공대는 민트가 실제 작업하는 시간에만 진행한다. 시설 관리자가 작업 기여를 받아 회차를 갱신하며, 별도의 자동 가공 Tick에서 같은 진척을 다시 더하지 않는다. 출력 공간을 회차 시작 시 예약해 완성품을 삭제하지 않는다. 출력이 차면 다음 회차를 대기한다.
- 창고는 같은 종류 여러 개를 지원한다. 허용 자원·목표량과 총용량을 따로 검사하며 직접 공급과 자기 보충도 동일한 출고 예약을 사용한다. 목표량 감소·허용 변경·공급 취소로 운반 목적지가 사라져도 물품을 보존한다.
- 유지 보충의 원료 예약은 도착 전까지 다른 주문에서 중복 사용할 수 없고, 실제 보충 완료 시 소비한다. 실패/중단은 원료를 소비하지 않는다. 원료가 없는 보충을 매 판단마다 재선택해 채취/운반을 막지 않도록 조건 변화/재시도 시각을 사용한다.
- 5단계에는 방 판정이 없으므로 시설은 실외 기본 성능을 사용한다. 바닥만으로 실내로 표시하지 않는다. 가공대 실외 감속을 연결하고 창고 실내 효과/배양시설 가동은 해당 후속 단계로 넘긴다.

### 상태 소유·종류별 중앙 갱신과 최적화

| 담당·형태 | 상태 원본/수명과 갱신 책임 |
| --- | --- |
| `PrototypeSession` / 일반 class | 판 수명. 종류별 관리자·작업 기록·예약·물품·공간을 생성/연결하고 교체 시 정리. 새 싱글톤/static 등록부 없음. |
| `CreatureManager` / 일반 class | 생명체 수명과 상태 전이 단일 담당. 개체는 확정 능력/작업표/유지/현재 작업 ID를 가진다. 이동·작업 중인 내부 활성 목록과 다음 판단 시각은 이 소유자만 관리. |
| `CharacterManager` / 기존 일반 class | 인간 수명·기존 첫 배양. 생명체 작업표를 위해 인간을 다른 관리자에 중복 등록하지 않음. |
| `FacilityManager` / 기존 일반 class | 완공 시설 수명·설정·가공 회차/진척/소비 사실·출력 자리. 실제 물품 수량은 물품 기록에서 조회. |
| `ConstructionManager` / 일반 class | 미완성 건설 현장·바닥 주문/의존·작업 진척의 세션 수명. 생명체나 완공 시설의 별도 등록/Update 소유자가 아님. |
| `WorkManager` / 일반 class | TECH-022의 세션 작업 기록(작업 ID·단계·대상·강제 여부·배정)의 원본, 일감 후보 색인과 선택/전이 명령. 생명체 수명/독립 활성 등록부를 갖지 않고 종류별 소유자가 호출. |
| `SupplyReservationManager` / 일반 class | 출고·입고 배정 기록의 원본과 원자적 변경. 개체/시설의 복제 상태나 독립 Update 없음. |
| 기존 물품·공간/자연물 경로 | 실물 수량/단일 보관처와 논리 위치/점유의 각 원본. 자연물 예정 시각은 공간 상태에서 파생한 목록으로 처리. |
| `MovementProcessor`·작업 계산 보조 코드 | 전달받은 값/상태를 처리. 자체 수명·등록 목록·Unity Update 없음. |
| Presentation | 공통 명령 전달/상태 조회·보간·Sprite 재생. 게임 진척/작업표/재고의 원본이 아님. |

- Unity Update 진입은 기존 한 곳을 유지한다. 한 논리 프레임에서 **수요 변경 반영 → A* 예산 처리 → 인간/생명체의 판단·이동·작업 기여 → 현장/시설의 완료 확정 → 시계/저장 경계 → 종류별 표현** 순서를 명시한다. 생명체가 선택한 새 경로 요청은 다음 예산 처리에서 진행할 수 있다. 새 수요/완료에서 파생되는 다음 일은 다음 판단으로 넘겨 한 프레임 무한 연쇄를 막는다.
- 작업 선택/재평가는 **게임 시간 0.5초 주기** 초기값과 개체별 분산된 다음 판단 시각을 사용한다. 생성·완료·수요/우선도 변경은 재평가를 예약한다. 강제 명령 수락·취소·물품 내려놓기는 즉시 확정하고 무거운 탐색은 큐로 보낸다. 일시정지 중 명령은 변경 경계만 처리하고 시간/이동은 진행하지 않는다.
- 일감 검색은 작업 종류·미배정 수요의 색인과 기존 고정 버킷 공간 인덱스로 좁힌다. 작업 판단 개체 수/후보 평가 수에 프레임 예산(초기 8개체/64후보)을 두고 미처리 커서를 다음 프레임으로 넘긴다. 앞 후보가 막혔다고 뒤 후보를 영원히 누락하지 않는다. 전체 생명체×전체 시설/자원을 매 프레임 비교하지 않는다.
- **A*를 모든 개체에서 매 프레임 새로 계산하지 않는다.** PLAN-046의 요청 통합·기존 접수 간격 0.2초·프레임 탐색 예산·경로 재사용을 유지한다. 일감 후보마다 동기 A*를 돌리지 않고 저렴한 조건/거리로 후보를 좁힌 뒤 요청한다. `계산 중`과 `도달 불가`를 분리한다.
- 경로 실패 대상은 통행/수요 버전 변화 또는 게임 시간 2초 재시도 시각 전까지 제외한다. 동일 일반 작업이 연속 3회 실패하면 배정을 정리하고 다음 후보를 고른다(강제 작업의 확정된 도달 불가는 제안한 즉시 종료 규칙 적용). 결과의 세션 세대·개체 ID·작업/목표·통행 버전을 검사하여 취소/교체 뒤 낡은 경로를 적용하지 않는다.
- 이동/실제 작업량은 매 논리 프레임의 dt로 진행한다. 0.5초 판단 주기가 이동을 0.5초마다 순간 이동시키거나 작업량을 프레임 수에 종속시키지 않는다. 유지량은 경과 게임 시간으로 계산하고 UI는 변경 통지로 갱신한다.
- 종류별 관리자는 자기 종류만 갱신한다. 생명체 상태는 개체+참조된 작업 기록, 시설 회차는 시설, 현장 진척은 현장이 원본이다. 매프레임 갱신 대상이 아닌 창고/정지 시설은 변경 시 처리한다. 범용 `IUpdatable` 등록부·Job별 독립 MonoBehaviour·별도 이동/애니메이션 등록 관리자는 만들지 않는다.
- 최소 공통화 근거는 건설/가공/창고/보충이 같은 실물 이동·공급 부족 계산을 사용하는 점이다. 수량/예약 명령과 이동 계산만 공유하고 소비·중단 규칙은 담당 기능에 남긴다. 일반 구체 class와 값 전달로 시작하며 범용 작업 그래프·행동 트리·DOTS/Jobs/Burst는 도입하지 않는다.
- 캐시/활성 목록/색인/검색 큐는 저장 원본이 아니며 상태 전이와 함께 갱신하거나 복원 시 재구축한다. 이는 비용을 제한하는 설계이며 대량 개체 성능 향상을 측정한 결과로 표현하지 않는다.

### UI·표현과 저장·복원

- 하단 건설 메뉴에서 바닥·가공대·소형 창고·배양시설만 선택한다. 현장 비용/도착/배정/부족·진척·접근 불가·완공 대기, 예약 이동 가능 여부와 취소 결과를 표시한다.
- 하단 운용 방침과 주인공 선택은 동일한 작업표를 연다. 민트 선택에는 가능한 작업/개체별 역량·현재 작업/선택 이유·짐·유지 상태와 강제 지시/취소를 제공한다. 건설·운용 UI 입력이 월드 선택/이동으로 중복 전달되지 않게 한다.
- 가공대에는 레시피·목표/사용 가능 재고/예정 생산량·현재 회차·원료 부족/운반 대기/작업자 대기/반출 대기를 표시한다. 창고에는 허용/목표/실제/입고 예약과 총용량을 구분한다. 배양시설은 완공됐음을 보여주되 미구현 배양 버튼을 동작하는 것처럼 노출하지 않는다.
- 재료 부족과 운반 대기를 함께 수치로 표시한다(예: 추가 채취 2, 운반 대기 4). 움직임·운반 자원 표시와 민트의 기존 작업 모션으로 채취/건설/가공을 구분한다. 모든 시설 옆 상태/행동 표시에는 공통 표시 컴포넌트를 사용하고 시설별 데이터를 전달한다.
- 제품 문구는 주제 CSV ko/en과 기존 Localization 가져오기 절차로 관리한다. 런타임 저장에는 번역문 대신 ID/키/값을 둔다. 임시 그림이 필요하면 `Temp_` 표식과 교체 경로를 기록한다.
- 저장 추가: 작업 역량/작업표/유지량·판단/보충 재시도 시각, 작업 기록과 개체 연결, 물품 보관처·공급/채취 배정, 현장·바닥·의존/재료/진척, 시설 설정·입출력 관계·현재 회차/소비/산출 예약, 자연 잔량/재생 시각. 판단 시각은 경과 게임 시간 기준으로 보존하며 오프라인 진행 없음.
- 저장은 논리 변경 완료 경계에서 값 복사본을 캡처한다. 집기/배달·가공 입력 소비·출력 생성·완공 비용/시설 등록·유지 소비 사이의 부분 상태는 저장하지 않는다. 회차 진척을 개체 작업 진척에 중복 저장하지 않는다.
- 복원 후보에서 ID·정의/가능 작업·확정 역량·단일 물품 소속·공급/출력/창고 용량·중복 작업자·자연 잔량·소비 단계·현장/바닥 관계를 검증한 후 게시한다. 모순은 거부하고 물품/예약을 몰래 삭제하거나 새로 배정해 고치지 않는다. 유효한 작업/예약 ID·담당·순서를 유지한 채 인덱스와 실제 경로만 재구축한다.
- 스키마 2에 가짜 작업 능력치를 채우지 않고 **스키마 3**으로 올린다. 작업/시설/레시피/수치 정의를 콘텐츠 서명에 포함한다. 기존 저장은 원본 보존 후 비호환 안내하며 자동 변환/재추첨하지 않는다. 새 판의 첫 배양부터 작업 능력치를 생성한다.
- 수동 저장과 실제 플레이 300초 자동 저장·실패 시 현재 판/정상 파일 보존·확인 후 백업 복구를 유지한다. 10단계의 타이틀/종료 제품 흐름을 끌어오지 않는다. 검수는 `UnityProject/Temp/PLAN-048-Saves/<RunId>/current.json` 등 별도 루트를 주입한다.

## 결과물 저장 위치

기준 루트는 `C:/Dev/Unity/Doom_Inc/`다. 아래 신규 구현/에셋/증거는 모두 **예정**이며 지금 생성하지 않는다. 세미콜론 뒤 파일은 명시한 같은 디렉터리 기준이다. 구현 중 실제 분할/경로가 바뀌면 이 표를 갱신한다. 새 폴더는 현행 Foundation/Presentation/Editor/Tests 어셈블리에 연결하며 이름만으로 asmdef를 늘리지 않는다.

| 산출물 | 기준 루트 아래 디렉터리·파일명 | 처리 |
| --- | --- | --- |
| PLAN·색인·단계 | `docs/plans/PLAN-048-prototype-autonomous-work-and-construction.md`, `docs/plans/README.md`, `docs/todo/pre-production/development-order/05-work-and-construction.md` | 이번 작성/갱신 |
| 승인 규칙 원본 | `docs/game-design/systems/work.md`, `logistics.md`, `construction.md`, `production.md`, `creatures.md`, `resources.md`, `maintenance-and-loss.md`; `docs/game-design/experience/interface.md` | 승인 후 해당 제안 반영 예정 |
| 기술 결정과 접근 경로 | `docs/decisions/TECH-028-autonomous-work-and-material-ownership.md`, `docs/decisions/README.md`; `docs/plans/AGETNS.md`, `docs/agents/architecture.md` | 승인 후 실제 결정/필수 탐색 링크 추가 예정 |
| 작업·건설·제조 정의 | `UnityProject/Assets/Scripts/Data/Definitions/Work/WorkKind.cs`, `WorkStatValues.cs`, `WorkStatGenerationRange.cs`; `UnityProject/Assets/Scripts/Data/Definitions/Construction/ConstructionDefinition.cs`; `UnityProject/Assets/Scripts/Data/Definitions/Production/ProcessingRecipeDefinition.cs` | 신규 예정 |
| 기존 정의 확장 | `UnityProject/Assets/Scripts/Data/Definitions/Creature/CreatureBalanceDefinition.cs`; `UnityProject/Assets/Scripts/Data/Definitions/Facility/FacilityBalanceDefinition.cs`; `UnityProject/Assets/Scripts/Data/Definitions/World/NaturalObjectDefinition.cs` | 변경 예정 |
| 개체 상태/작업 기록 | `UnityProject/Assets/Scripts/Gameplay/Work/WorkManager.cs`, `WorkRecord.cs`, `WorkPriorityState.cs`, `WorkCommands.cs`; `UnityProject/Assets/Scripts/Gameplay/Creature/MaintenanceState.cs`, `CreatureRuntimeState.cs`, `CreatureStatFactory.cs`, `CreatureManager.cs` | 신규/변경 예정 |
| 실물·공급 | `UnityProject/Assets/Scripts/Gameplay/Resource/PrototypeItemState.cs`, `PrototypeItemManager.cs`; `UnityProject/Assets/Scripts/Gameplay/Logistics/SupplyReservationManager.cs`, `SupplyReservationState.cs`, `SupplyCommands.cs` | 신규/변경 예정 |
| 자연 채취·재생 | `UnityProject/Assets/Scripts/Gameplay/World/NaturalObjectState.cs`; `UnityProject/Assets/Scripts/Gameplay/Resource/GatheringProcessor.cs`, `NaturalRegrowthProcessor.cs` | 변경/보조 처리 신규 예정 |
| 현장·시설 | `UnityProject/Assets/Scripts/Gameplay/Construction/ConstructionManager.cs`, `ConstructionSiteState.cs`, `ConstructionCommands.cs`; `UnityProject/Assets/Scripts/Gameplay/Facility/FacilityRuntimeState.cs`, `FacilityManager.cs`; `UnityProject/Assets/Scripts/Gameplay/Production/ProcessingCycleState.cs`, `ProcessingCommands.cs`; `UnityProject/Assets/Scripts/Gameplay/Logistics/StorageSettingsState.cs` | 신규/변경 예정 |
| 세션 조율 | `UnityProject/Assets/Scripts/GameFlow/Session/Prototype/PrototypeSession.cs`, `PrototypeSessionFactory.cs`, `PrototypeDefinitionCatalog.cs`, `WorldUpdateManager.cs` | 기존 변경 예정 |
| 저장 | `UnityProject/Assets/Scripts/Persistence/Snapshots/Prototype/WorkAndConstructionSnapshot.cs`, `PrototypeSessionSnapshot.cs`; `UnityProject/Assets/Scripts/Persistence/Restoration/Prototype/PrototypeSessionRestorer.cs`; `UnityProject/Assets/Scripts/Persistence/Serialization/Prototype/PrototypeSaveCodec.cs`, `PrototypeContentSignature.cs` | 신규/변경 예정 |
| 배치/현장 표현 | `UnityProject/Assets/Scripts/Presentation/Construction/ConstructionPlacementView.cs`, `ConstructionSiteView.cs`; `UnityProject/Assets/Scripts/Presentation/Resource/PrototypeItemView.cs`; `UnityProject/Assets/Scripts/Presentation/World/PrototypeLaboratoryEntry.cs` | 신규/변경 예정 |
| UI | `UnityProject/Assets/Scripts/Presentation/UI/Work/WorkPolicyView.cs`, `CreatureWorkView.cs`; `UnityProject/Assets/Scripts/Presentation/UI/Construction/ConstructionMenuView.cs`; `UnityProject/Assets/Scripts/Presentation/UI/Facility/FacilityOperationsView.cs`, `FacilityInteractionView.cs`; `UnityProject/Assets/Scripts/Presentation/UI/World/WorldHudView.cs` | 신규/변경 예정 |
| 정의 에셋 | `UnityProject/Assets/SO/Construction/BasicFloor.asset`, `ConstructionWorkbench.asset`, `SmallStorage.asset`, `CultivationFacility.asset`; `UnityProject/Assets/SO/Production/WoodConstructionParts.asset`, `StoneConstructionParts.asset`; `UnityProject/Assets/SO/Resource/ConstructionParts.asset` | 신규 예정 |
| 시설/기존 SO | `UnityProject/Assets/SO/Facility/ConstructionWorkbenchBalance.asset`, `SmallStorageBalance.asset`, `CultivationFacilityBalance.asset`; `UnityProject/Assets/SO/Creature/MintCreatureBalance.asset`; `UnityProject/Assets/SO/World/ForestTree.asset`, `StoneDeposit.asset` | 신규/변경 예정 |
| 프리팹·그림 | `UnityProject/Assets/Prefabs/Facility/Temp_ConstructionWorkbench.prefab`, `Temp_SmallStorage.prefab`, `CultivationFacility.prefab`; `UnityProject/Assets/Sprites/Facility/Temp_ConstructionWorkbench.png`, `Temp_SmallStorage.png`; `UnityProject/Assets/Sprites/World/Temp_BasicFloor.png`; `UnityProject/Assets/SO/World/Tiles/Temp_BasicFloorTile.asset` | 기존 배양시설 재사용, 대체물이 필요한 파일만 신규 예정 |
| 씬·준비 도구 | `UnityProject/Assets/Scenes/Gameplay/Laboratory/PrototypeLaboratory.unity`; `UnityProject/Assets/Scenes/Diagnostics/Work/AutonomousConstruction.unity`; `UnityProject/Assets/Scripts/Editor/Work/AutonomousConstructionSetup.cs` | 제품 변경/검수 구성 신규 예정 |
| 번역 원본 | `UnityProject/Assets/CSV/Localization/PrototypeWorld.csv` | 기존 ko/en 확장 예정 |
| 테스트 | `UnityProject/Assets/Scripts/Tests/EditMode/Foundation/Work/WorkSelectionTests.cs`, `WorkReservationTests.cs`, `ConstructionFlowTests.cs`, `ProcessingAndMaintenanceTests.cs`, `WorkSaveTests.cs`; `UnityProject/Assets/Scripts/Tests/PlayMode/Work/AutonomousConstructionFlowTests.cs` | 신규 예정 |
| 검증 증거 | `docs/plans/evidence/PLAN-048/README.md`; `docs/plans/evidence/PLAN-048/run-001/review.md`, `editmode.json`, `playmode.json`, `console.json`, `work-policy-ko.png`, `construction-en.png`, `first-chain.png`, `restore.png`, `environment-restoration.md` | 최초 실행 예정. 재실행은 run-002부터 증가, 기존 증거 보존 |
| Sprite 요청 | `UnityProject/Assets/Sprites/Require/PLAN-048/README.md` | 필요한 새 그림 확인 후 요청 발행 예정. 기존 요청과 중복 발행하지 않음 |

Sprite 최종 제작·수령은 독립 요청 절차로 관리한다. 요청 발행 시 요청 ID별 최초 r001 수령 PNG와 최종 교체 위치를 README에 지정한다. 이번 PLAN 작성으로 요청 폴더·빈 코드·에셋·증거 파일을 미리 만들지 않는다.

## 작업 목록

- [x] 5단계 기획·선행 코드·능력/상태 소유·최적화 요구를 검토하고 후보 범위/제안/파일 위치를 작성한다.
- [ ] 사용자 승인 후 제안 채택/수정 기록과 active 최대 1개를 확인하고 기획·기술 결정 접근 경로를 연결한다.
- [ ] 작업 가능 목록·독립 생성 역량·작업표·유지 상태를 생성/조회/저장 경계에 추가한다.
- [ ] 실물 보관처/원자적 이전·출고/입고/채취 배정과 자율 작업 선택·강제 지시/취소를 구현한다.
- [ ] 시작 지면 자재 → 바닥 → 가공대 완공의 한 경로를 먼저 연결하고 소유/중단을 검증한다.
- [ ] 자연물 자원·소진/나무 재생, 직접 가공·목표 재고·출력 대기·소형 창고·배양시설 건설을 연결한다.
- [ ] 창고 공급과 유지 보충·부족 후 복구를 연결한다.
- [ ] 같은 명령/상태 조회에 건설·작업표·시설/개체 상세·대기 이유·번역·표현을 연결한다.
- [ ] 스키마/콘텐츠 서명·후보 복원 검증·파일 실패 보존과 단계별 실제 저장 왕복을 완료한다.
- [ ] 아래 기능·최적화 구조·수명·UI 검증을 수행하고 실제 결과/한계를 남긴다.
- [ ] PLAN·5단계·기술 결정 링크와 6단계 경계·남은 아트 요청 상태를 갱신한다.

## 완료 기준과 검증 방법

빌드·고부하·실기기 검증은 명시적 요청이 없어 기본 범위/필수 완료 조건에서 제외한다. 아래는 Editor와 소수 개체의 기능 검증이며 대량 개체 처리량을 보장하지 않는다.

| 기준 | 관찰할 결과 | 검증·증거 |
| --- | --- | --- |
| 제품 전체 경로 | 새 판 → 기존 첫 배양 → 민트 1마리 → 바닥/가공대 → 부품 → 창고/배양시설 완공. 반복 수동 운반 지시 없이 진행하며 첫 창고가 선행 조건이 아님 | 실제 Gameplay Play Mode, 단계별 상태/화면 |
| 작업 역량 | 항목별 독립 추첨·저장값 복원·가능 행동/성능 분리. 낮은 역량도 작업 가능. 역량 차이가 같은 작업 시간/한 짐에 반영 | 통제 난수·소수 상태 Edit Mode, SO 불변 |
| 운반/가공 선택 | 같은 주문에서 운반 우선은 내려놓고 재선택, 가공 우선은 도착분+미배정 부족만 사용. 이미 다른 개체가 맡은 몫은 가져가지 않음 | 2~3마리 검수 fixture; 별도 제품 배양 경로 추가 없음 |
| 공급 경쟁/용량 | 같은 원료·주문에 두 개체 동시 선택, 분할 배달, 집기 전/후 예약·창고 입고·자기 보충 경쟁에서도 수량 보존/초과 배정 없음 | 원천/보관처/예약 합계와 명령 결과 검사 |
| 자연 채취 | 수요만큼 채취·소진·지면 생성, 나무만 정해진 게임 시간 뒤 재생; 점유 중 대기/복원 후 시각 유지. 돌/생체 원료는 재생 안 함 | 적은 자연물로 제어한 시간 진행 |
| 배치/건설 | 겹침/경계/자연물 차단, 자재 부족 예약 허용, 바닥 중복 방지·선행 완공, 작업자 없이 자동 진척 없음. 중단·취소·이동·공유 바닥·완공 칸 점유 대기에서 보존 | Edit/Play Mode 공통 명령·실제 미리보기 |
| 가공/창고 | 실제 작업자 없으면 정지·교대 재개, 목표 감소/다중 가공대 중복 요청 방지, 출력 포화, 레시피 전환, 창고 허용/목표 변경·용량·직접 공급 | 회차 소비/출력 1회, 재고/산출 예약 검사 |
| 유지 부족 복구 | 창고 없음/원료 없음에서도 감속 채취·운반으로 복구 가능, 창고 보충 후 정상화. 예약/소비 중단과 같은 원료 경쟁 보존 | 단축 시계 fixture, 제품 화면 상태 확인 |
| 강제/중단/경로 실패 | 기존 짐을 내려놓고 새 지시, 재지시·취소·잘못된 대상·도달 불가에서 유효 작업/원료 보존. 대상 취소 후 늦은 경로가 적용되지 않음 | 공통 명령·장애물 변경·예약 전후 검사 |
| 갱신/탐색 구조 | 종류별 단일 수명, 작업 판단 0.5초·A* 접수 0.2초와 기존 탐색 예산 유지. 예산 대기는 도달 불가 아님. 정지/다른 dt 분할에서 시간·수량 보존 | 소수 개체 호출 카운터/큐 전이·관련 PLAN-046 회귀. 고부하 성능 측정 제외 |
| 파일 왕복 | 집기 전/후·분할 배달·바닥/시설 공사·가공 소비 직후/중간/완료·강제 지시·보충·나무 재생 대기에서 저장→새 후보 세션 복원. 동일 ID/역량/진척/원료·예약 유지 | 격리 루트 실제 JSON 왕복, 첫 배양 회귀 |
| 거부/실패 | 초과 예약·중복 작업자·물품 중복 소속·소비 모순·없는 정의/작업·구스키마/서명 불일치 거부. 파일 쓰기 실패 시 기존 정상 파일·현재 판 보존 | Edit Mode 실패 주입·기존 저장 실패 회귀 |
| 수명/UI/에셋 | 반복 Play·세션 교체/복원 후 잔여 작업/예약/경로/View 없음. Domain Reload on/off. ko/en 1280×720·1920×1080에서 건설/운용/시설/개체 표시와 입력 확인 | Editor compile·Play Mode·화면/Console 및 환경 복원 기록 |

development 완료는 위 기능/필수 검증 충족 기준이다. 정식 아트 미수령은 별도 요청으로 남길 수 있지만 물품·공급·입력·저장 등의 미완성을 아트 대기로 대체하지 않는다.

## 후속 연결과 적용 범위

- 6단계는 [반복 배양](../todo/pre-production/development-order/06-repeat-cultivation.md)에서 시설 회차/코스트 자리·민트/주머니·비교 UI를 연결한다. 이번 작업 가능 목록·독립 생성 역량·공급 예약을 확장하며 주머니의 건설/가공 능력을 임의로 추가하지 않는다.
- 7단계는 [방과 연구](../todo/pre-production/development-order/07-rooms-and-research.md)에서 방 판정·실내 효과와 조수 연구/직접 조달을 연결한다. 바닥 완공과 실내 판정을 분리한다.
- 전투/구조·재활용·후속 시설은 [개발 순서 MAP](../todo/pre-production/development-order/README.md)의 해당 단계에서 중단·소비·손실 규칙을 결정하고 저장에 추가한다. 빈 상태/관리자를 만들지 않는다.
- 작업/실물/예약/종류별 소유의 기술 계약은 **프로토타입과 본편 모두**의 기준으로 기록한다. 5단계 초기 수치·민트 한 종·시설 세 종류 제한을 본편 콘텐츠 제한으로 적용하지 않는다. 승인 후 TECH-028을 PLAN 관리/아키텍처 → 기술 결정 MAP에서 찾도록 연결한다.

## 현재 상황과 다음 행동

- 현재: proposed. 선행 PLAN-047 completed, active 0개. 이번에는 이 PLAN·목록·5단계 링크만 작성한다.
- 다음: 사용자가 제안 규칙을 검토해 이 PLAN을 승인하면 채택 내용을 원본에 반영한 뒤 유일한 active로 전환하고 작업 목록 순서대로 실행한다.
- 미실행: 코드·씬·SO·번역·아트 요청·Unity 테스트·빌드. 기존 작업 파일은 보존한다.

## 검증 결과

| 날짜 | 대상·방법 | 실제 결과 | 판정 |
| --- | --- | --- | --- |
| 2026-12-02 | 작성 전 `node scripts/validate-agent-docs.mjs` | PLAN 47개·목록 47개·active 0개. 기존 PLAN-001~043의 끊어진 링크 213건 | 상태 정상, 기존 링크 오류 별도 |
| 2026-12-02 | 작성 후 `node scripts/validate-agent-docs.mjs`와 변경 문서 정적 검사 | PLAN 48개·목록 48개·active 0개. 기존 오류 213건 동일, 추가 오류 0건. 후보 상태/5단계 링크 일치 | 새 문서 정상; 전체 검사 종료 코드 1은 기존 링크 오류 때문 |
| 2026-12-02 | Unity 구현/런타임 검증 | 후보 PLAN 작성이므로 실행하지 않음 | 미실행 |

## 관련 결정과 상태 전환

- TECH-022·026·027을 기준으로 후속 상태/능력/수명 계약을 확장한다. TECH-028은 승인 후 실제 설계 기록으로 작성 예정이다.
- 2026-12-02: 새 PLAN을 proposed로 작성. 사용자의 5단계 PLAN 작성 요청에 따른 것이며 과거 PLAN-047 실행 승인을 승계하지 않는다.
