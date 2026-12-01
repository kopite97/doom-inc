---
id: PLAN-047
type: development
status: completed
title: 프로토타입 4단계 조수의 첫 배양
updated: 2026-12-02
---

# PLAN-047 조수의 첫 배양

2026-12-02 사용자가 “PLAN을 승인할게 작업 시작해줘”라고 승인했다. 아래 4단계 제안과 초기 검수값을 실행 기준으로 채택하며 최종 밸런스 확정과 구분한다. 4단계 구현과 Editor 검증을 완료했다.

## 목표

완성된 시설과 배양 생명체가 없는 수림 평지에서 주인공·조수 둘로 시작한다. 시작 대화 후 플레이어가 조수를 선택해 첫 배양을 지시하면, 조수가 근처의 생체 원료 한 마리분을 채취해 휴대용 도구로 민트색 개체 한 마리를 탄생시킨다.
태어난 개체는 자기 능력치·트레잇·ID를 가지며, 작업 도중과 탄생 전후에 저장·복원해도 원료 소비·생성 결과·첫 튜토리얼 진행이 보존된다. 이 결과는 4단계 완료이며 전체 프로토타입 완료나 5단계 자율 작업 완료를 뜻하지 않는다.

## 범위와 요청 근거

- 2026-12-02 사용자 요청: 다음 개발 순서와 조수·생명체 공통 능력치 검토를 근거로 **현재 4단계에 해당하는 항목만** PLAN으로 작성한다. 후보 작성 요청이며 실행·활성화 승인은 아니다.
- 포함: 주인공·조수 시작 배치, 첫 배양에 필요한 초기 원료와 지면 자재 상태, 조수 선택·지시·이동·채취·휴대용 배양, 첫 민트색 개체 생성과 보유 코스트 반영.
- 포함: 체력·이동 능력의 공통 데이터와 계산, 개체별 생성값, 탄생 시 독립 추첨, 최소 트레잇의 부여·효과·표시·저장, 조수의 채취·휴대용 배양 수행 수치.
- 포함: 첫 대화·최소 튜토리얼·설정·진행/대기 표시·탄생 알림, 이번 상태의 실제 파일 저장·복원, 기존 중앙 갱신·이동·선택 기반과의 연결·회귀 검증.
- 제외: 일반 생명체의 일감 탐색·작업표·운반·예약 배분·건설·가공·유지 보충, 시설 배양·반복 배양·주머니 개체·개체 비교 화면, 연구·연구 전문성 효과, 전투·대피·회복·비상 배양·승패.
- 제외: 조수 후보 세 슬롯과 다시 굴리기, 전체 타이틀/시작 선택/결과 연결, 정상 종료의 플랫폼 연결, 일반 말풍선·전체 서사 콘텐츠, 유니크 개체의 확률·외형 구현. 유니크는 트레잇과 별개의 미정 콘텐츠로 남긴다.
- 제외: 후속 작업 역량의 빈 필드·빈 Manager·범용 스탯/버프 프레임워크 선구현, 정식 아트 제작, 패키지 설치·업그레이드, 빌드·고부하 테스트.
- 새 프로토타입의 PLAN-045·046 기반을 확장한다. 그보다 이전 Thing·Worker/Job·생산·대화·저장 구현을 자동 재사용하지 않는다. 기존 아트와 설치된 패키지는 별도로 확인한다.

## 기준 문서와 선행 조건

- [개발 순서 MAP](../todo/pre-production/development-order/README.md) → [4단계 첫 배양](../todo/pre-production/development-order/04-first-cultivation.md). 선행 [PLAN-046](PLAN-046-prototype-world-and-spatial-foundation.md)은 completed이며 맵·이동·최소 세션 저장 기반을 제공한다.
- [기획 MAP](../game-design/README.md)·[초반 흐름](../game-design/experience/early-game.md)·[주인공과 조수](../game-design/experience/characters.md)·[생명체](../game-design/systems/creatures.md)·[자원](../game-design/systems/resources.md)·[인터페이스](../game-design/experience/interface.md)·[저장 정책](../game-design/experience/wireframes/session/README.md#저장과-재개).
- [TECH-020](../decisions/TECH-020-balance-so-runtime-state.md)·[TECH-022 공통 상태/저장 계약](../decisions/TECH-022-prototype-state-and-persistence-contracts.md#적용-범위)·[TECH-023 프리팹](../decisions/TECH-023-prototype-prefab-authoring.md)·[TECH-024 공간](../decisions/TECH-024-map-spatial-query-direction.md)·[TECH-026 종류별 수명/갱신](../decisions/TECH-026-entity-lifecycle-and-update-ownership.md).
- [작업 절차](../agents/workflow.md)·[PLAN 지침](AGETNS.md)·[기획 지침](../agents/game-design.md)·[구현](../agents/implementation.md)·[아키텍처](../agents/architecture.md)·[객체 설계](../agents/object-design.md)·[추상화](../agents/abstraction.md).
- [프로젝트 구조](../agents/project-structure.md)·[스크립트 구조](../agents/script-structure.md)·[명명](../agents/naming.md)·[Unity 에셋](../agents/unity-assets.md)·[아트](../agents/art-assets.md)·[Localization](../agents/localization.md)·[씬 흐름](../agents/scene-flow.md)·[하네스](../agents/harness.md)·[검증](../agents/verification.md)·[Unity 도구](../agents/unity-tools.md).
- 실행 전 실제 Unity/패키지 상태와 Unity 스킬을 확인한다. 선행 PLAN의 테스트 통과를 새 기능의 검증으로 승계하지 않는다. 현재 다수 미커밋 변경은 보존하며 관련 파일만 수정한다.

## 검토 결과와 승인한 4단계 초기값

기획상 확정된 것은 개체별 능력 차이, 생명체 탄생 시 항목별 독립 추첨, 트레잇 부여 가능, SO와 개별 상태의 분리다. 전체 능력치 목록·범위·트레잇 종류와 효과는 아직 확정되지 않았다.
아래 4단계 초기값을 사용자 승인으로 채택했다. 캐릭터·생명체·초기 흐름 기획 원본과 [TECH-027](../decisions/TECH-027-first-cultivation-and-individual-stats.md)에 반영했다. 최종 밸런스 확정은 아니다.

| 검토 항목 | 승인한 4단계 초기값 | 후속 경계 |
| --- | --- | --- |
| 공통 능력치 | 주인공·조수·민트 개체에 최대 체력과 기본 이동 속도를 같은 값 구조로 제공. 현재 체력은 별도 개체 상태 | 전투 수치·유지 수치·장비는 이번에 추가하지 않음 |
| 조수의 수행 수치 | 채취량/초와 휴대용 배양 작업량/초. 작업 가능 여부와 수행 수치를 분리 | 연구 전문 계통과 연구 속도는 7단계, 후보별 무작위 특성은 10단계 |
| 첫 민트의 생성값 | 최대 체력 정수와 이동 속도를 SO 범위 안에서 서로 독립 추첨. 생성값은 개체 소유 | 건설·운반·가공 등의 역량은 해당 작업을 구현하는 5단계에서 도입하고 6단계에서 비교 |
| 최초 트레잇 | 민트 개체에 0개 또는 1개. 초기 트레잇 `빠른 발`: 이동 속도 +10%. 초기 부여 확률 25% | 작업 권한·보유 코스트를 바꾸지 않음. 연구/전투/작업 트레잇과 복수 트레잇 조합은 후속 |
| 조수 시작값 | 확정된 값이 담긴 시작 입력을 받으며, 이번 검수는 고정 조수 한 명 사용. 연구소 진입·복원 때 재추첨 금지 | 후보 세 슬롯 생성·재추첨·선택 UI는 10단계 |
| 보유 코스트 | 기존 민트 종별 코스트 1을 개발 초기값으로 유지. 주인공·조수는 배양 개체 보유 코스트 집계에서 제외 | 이번 승인으로 첫 프로토타입 인간의 집계 제외 채택 |

수치 초안: 민트 최대 체력 90~110(양 끝 포함 균등 정수), 이동 속도 1.8~2.2칸/초(균등 실수), 인간 기본 체력 100·이동 2칸/초. 조수 채취 1원료/초·휴대용 배양 1작업량/초, 첫 배양 원료 10·작업량 20, 중앙 초반 원료 총량 50으로 약 다섯 마리분을 보장한다. 초기 보유 상한은 5다.
시작 지면 자재의 검수값은 목재 20·석재 10이며 5단계의 건설 비용을 확정하지 않는다. 모든 수치는 SO에서 편집하고 플레이 테스트에서 조정할 개발 초기값이다. 중앙 원료의 채취량은 자연 재생하지 않는다.
이동 속도 트레잇은 `생성 이동 속도 × 1.1`로 계산하며 결과를 생성값에 다시 더해 저장하지 않는다. 체력은 이번 트레잇이 바꾸지 않으며, 아직 없는 효과 스택·시간제 버프·해제 시스템은 만들지 않는다.

## 구현 설계

### 공통 데이터·개체별 상태·수명

- `BaseStatValues` 값 구조와 `HealthState`·기존 `MovementState`를 조합한다. 같은 타입을 사용해도 각 개체는 서로 다른 상태 인스턴스를 갖는다. 전체 캐릭터를 하나의 거대한 상속 트리로 묶지 않는다.
- SO는 기본값/생성 범위·가능 행동·트레잇 정의·배양 비용/작업량의 편집 원본이다. 플레이 중 읽기 전용이다. 개체는 정의 ID, 실행 ID, 확정 능력치, 부여 트레잇 ID와 현재 체력의 단일 원본을 가진다. 유효 이동 속도는 계산 결과다.
- 기존 `CreatureRuntimeState`를 확장하고 이동은 SO의 공통 속도 대신 개체 유효 속도를 사용한다. 체력 검사는 개체의 확정 최대 체력을 기준으로 한다. 프리팹 미리보기·기존 테스트의 명시적 샘플 생성은 실제 탄생과 구분한다.
- 인간은 `CharacterRuntimeState`와 `CharacterManager`, 배양 생명체는 기존 `CreatureManager`가 각각 등록·제거·상태 전이를 책임진다. 인간의 첫 지시·주인공 이동과 배양 개체의 생성 계약이 달라 수명 담당자를 분리하되 체력·속도 계산과 이동 처리는 공유한다. 민트/주머니 등 종마다 Manager를 만들지 않는다.
- 현재 `CreatureManager`의 이동 계산은 인간도 사용하는 작은 `MovementProcessor`로 추출한다. 이 보조 객체는 자체 등록 목록·독립 Update·개체 수명을 갖지 않는다. 위치·점유의 원본은 계속 세션 공간 상태에 둔다.
- 주인공은 작업을 맡지 않는다. 중앙 터 주변의 접근 가능한 지점을 간헐적으로 골라 자율 이동하는 최소 행동만 연결하며 직접 이동·공격·운용 방침 UI는 이번에 추가하지 않는다. 조수는 작업 명령으로 이동한다.
- 새 세션·복원·제거는 담당 종류별 관리자 한 곳을 거친다. View는 ID에 연결하여 표시하며 비활성/재생성으로 탄생·채취·원료 소비를 재실행하지 않는다. 세션 종료 때 이전 요청·표현·구독을 함께 정리한다.

### 첫 배양의 명령과 자원

1. 공통 초기화 뒤 시작 입력으로 두 인간을 중앙 터에 배치한다. 시설·배양 생명체는 0개, 접근 가능한 초반 원료와 지면 자재 묶음은 존재해야 한다. 검수용 생명체/시설을 제품 시작에 섞지 않는다.
2. 시작 대화를 마친 뒤 조수 선택 패널에서 `첫 배양`을 지시한다. 세션·조수 ID·진행 단계·생존/작업 가능 상태·민트 정의·상한·원료 조건을 공통 명령에서 검사한다. 중복 클릭은 같은 회차를 추가 생성하거나 비용을 더 소비하지 않는다.
3. 휴대용 배양 회차 하나를 만들고 필요한 코스트 자리를 확보한다. 조수는 원료 후보를 공간 조회로 찾고 유효한 인접 작업 칸까지 A*로 이동한다. 거리 후보가 막혀 있으면 다른 후보를 한정적으로 검토한다. 대상 없음·경로 없음·원료 부족은 진행 표시와 구분되는 대기 이유로 노출한다.
4. 도착 후 게임 시간에 따라 채취한다. 자연물의 남은 양을 줄이는 처리와 채취 물품 생성/증가를 같은 변경으로 확정한다. 채취물은 조수의 휴대용 도구가 가진 회차에 귀속한다. 원천·지면·도구에서 같은 수량을 이중 보유하지 않는다.
5. 한 마리분을 모으면 도구에 투입하고 배양을 시작한다. **소비 시점은 배양 시작 시 한 번**이며 소비 완료 사실과 작업 진척을 저장한다. 시작 전에는 물품이 남고 시작 후에는 소비 사실만 남는다. 전체 일감·운반 예약·시설 공급망은 만들지 않는다.
6. 배양 완료 시 빈 출현 칸을 확인한 뒤 개체 ID·추첨값·트레잇·공간 등록·코스트 예약의 보유분 전환·회차 완료·첫 탄생 완료 사실을 한 논리 변경으로 확정한다. 공간을 확보하지 못하면 완료 대기로 남아 원료를 재소비하거나 결과를 반복 추첨하지 않는다.
7. 첫 탄생 알림과 튜토리얼 종료를 반영한다. 이후 같은 첫 배양 명령은 완료 상태를 반환한다. 탄생한 민트는 선택·상태 확인이 가능하되 자율 일감 수행은 5단계로 남긴다. 첫 탄생을 게임 클리어나 재개 불가 종료로 기록하지 않는다.

최소 물품 기록은 물품 ID·자원 정의 ID·수량·보관처(지면 또는 해당 조수의 도구 회차)를 소유한다. 자연 매장량·지면 묶음·채취물은 별도 실물로 구분한다. 조수/회차는 물품 ID만 참조하며 변경 가능한 수량 사본을 두지 않는다.
4단계에는 첫 배양 작업의 취소·다른 작업으로 교체하는 UI를 제공하지 않는 안이다. 일시정지·복원·경로 대기는 회차를 유지한다. 새 취소/환불 정책이나 일반 생산의 소비 시점을 이 안으로 확정하지 않는다. 습격 중단·비상 재건은 8단계에서 연결한다.

### 중앙 갱신·탐색·시간

- Unity `Update` 진입은 기존 `WorldUpdateDriver` 하나를 유지한다. `WorldUpdateManager`가 A* → 종류별 논리 갱신 → 첫 플레이 진행 → 저장 경계 → 종류별 표현을 조율한다. 인간·배양 개체·시설을 각각 담당 경로에서 갱신한다.
- 움직이는 인간/생명체의 이동과 진행 중인 채취/배양은 게임 경과 시간으로 계산한다. 프레임 수에 따라 작업 시간이 달라지지 않으며 정지 시 시간·원료·진척·월드 애니메이션이 진행되지 않는다.
- 일반 A* 요청의 0.2초 접수, 전체 256 작업/프레임·작업 공간 2개·양자 32와 긴급/일반 공정성은 PLAN-046의 현재 구현을 유지한다. 조수용 탐색 대기열이나 무제한 동기 탐색을 추가하지 않는다.
- 원료 후보 재탐색은 명령·대상 소진/변경·통행 변경 또는 대기 재시도(초기 0.5초) 때만 수행한다. 주인공 자율 목적지 판단은 초기 2초 간격으로 제한한다. 이동 중 매 프레임 목적지·A*를 다시 요청하지 않는다.
- 능력치 추첨은 탄생 확정 경계, 트레잇 효과 계산은 생성/복원/효과 변경 경계에서 수행한다. 정적인 SO·원료·지면 물품을 매 프레임 전수 조사하지 않는다. 필요한 내부 활성 목록은 담당 관리자만 관리한다.

### 대화·튜토리얼·표시

- 새 공용 `Dialogue` 처리로 첫 만남과 최소 튜토리얼을 함께 표현한다. 데이터에 대사 키·화자·일러스트 좌우 배치를 두고, 첫 장면은 주인공 오른쪽·조수 왼쪽과 하단 대사창을 따른다. 대화 콘텐츠를 처리 코드에 하드코딩하지 않는다.
- 튜토리얼을 꺼도 첫 만남 대화는 표시한다. 켜면 조수 선택과 첫 배양을 안내하고 대상/UI를 강조한다. 안내가 끝난 뒤에는 다른 대상 선택을 막지 않고, 배양 지시 수락 시 강조를 해제한다. 첫 탄생에서 튜토리얼이 끝난다.
- 튜토리얼 옵션은 이번 인게임 최소 설정으로 제공하고 앱 설정에 보존한다. 전체 설정/타이틀 연결은 10단계다. 옵션과 판별 대화 완료·튜토리얼 진행을 분리한다.
- 대화 중에는 시뮬레이션을 멈추되 UI 진행 입력은 받는다. 사용자 정지와 대화 정지 사유를 분리해 대화를 닫아도 원래 사용자 정지를 해제하지 않는다. 탄생 알림 자체는 자동 정지하지 않는다.
- 조수 패널은 현재 상태·채취량/필요량·배양 진척·대기 이유와 이번 유효 능력치를 표시한다. 민트 선택 시 확정 능력치·트레잇 효과·종별 코스트를 표시한다. 다중 개체 비교 UI는 만들지 않는다.
- 제품 문구는 주제 CSV의 ko/en과 Localization 가져오기 절차를 따른다. 저장에는 대화/단계 ID·알림 키와 값만 기록하며 번역된 문자열을 상태 원본으로 쓰지 않는다.
- 주인공·조수·휴대용 도구·인물 일러스트가 구분되는 최소 표현을 제공한다. 정식 제공본이 없으면 `Temp_` 대체물을 사용하고 실제 채취·투입·배양 상태를 읽을 수 있게 한다. 정식 아트 요청은 구현 착수 시 재사용 가능한 자료를 대조해 발행한다.

### 저장·복원과 실패

- 기존 수동·실제 플레이 300초 자동 저장·판별 파일 정책을 유지한다. 대화 정지 시간도 자동 저장 간격에서 제외한다. 메인 복귀·정상 종료 제품 연결은 10단계이며 이번 완료 조건으로 추가하지 않는다.
- 저장 원본: 두 인간과 민트의 ID/정의/확정 능력치/트레잇/체력/논리 위치/이동 의도, 자연물 잔량, 지면/도구 물품, 조수 작업과 회차 ID/단계/진척/소비 사실/확보 코스트/생성 개체 ID, 첫 대화와 튜토리얼 진행, 사용자 정지 상태.
- 시뮬레이션 난수는 세션 소유이며 알고리즘 버전과 내부 상태를 저장한다. 탄생 능력치·트레잇은 기록값을 복원하고 난수로 재생산하지 않는다. 실패한 생성에서 ID·난수만 진행되는 부분 확정을 막는다. 주인공 자율 이동·시각 효과가 탄생 추첨열을 바꾸지 않도록 난수 용도를 분리한다.
- 채취/소비/탄생 처리 도중에는 스냅샷을 잡지 않는다. 저장은 논리 변경 완료 경계의 값 복사본을 사용한다. View 연결 실패는 논리 탄생을 취소하거나 다시 만들지 않고 표현 연결을 재시도한다.
- 대화 중 저장은 현재 장면/대사 위치·정지 사유를 복원해 계속 읽을 수 있게 한다. 완료 대화·첫 탄생 알림은 복원으로 다시 발생시키지 않는다. 남아 있는 알림의 표시 복원과 새 탄생 이벤트 발생을 구분한다.
- 후보 세션에서 ID·정의·능력치 유효성·허용 트레잇·물품 단일 보관처·소비 단계·회차/조수/생성 개체 관계·코스트 보존을 검사한 뒤 게시한다. 복원에서는 이전에 소비한 물품이나 완료 회차를 다시 실행하지 않는다. 경로/공간 인덱스/활성 목록/유효 능력치는 재구축한다.
- 046의 저장 스키마 1에 가상 기본값을 채우지 않고 새 스키마로 올린다. 새 필드와 정의를 콘텐츠 서명에 포함하고 원본 파일을 보존한 채 비호환 저장을 거절한다. 코드/API 변화와 호환성·검수 저장 위치를 실행 기록에 남긴다.
- 파일 쓰기 실패 시 현재 진행·기존 정상 파일을 유지한다. 백업 복구는 시각과 되돌아갈 진행을 안내하고 확인받는 기존 정책을 유지한다. 부분 상태를 살리려고 실패한 개체/물품을 조용히 삭제하지 않는다.

## 결과물 저장 위치

아래 경로는 저장소 루트 `C:/Dev/Unity/Doom_Inc/` 기준이다. 아래는 실제 구현 위치다. 미생성 아트 수령/교체 경로는 요청 README에서 별도 예정으로 관리한다. Unity 에셋과 폴더의 `.meta`는 Editor에서 생성·보존한다.

| 산출물 | 기준 루트 아래 디렉터리·파일명 | 상태 |
| --- | --- | --- |
| PLAN·색인·단계 연결 | `docs/plans/PLAN-047-prototype-first-cultivation.md`, `docs/plans/README.md`, `docs/todo/pre-production/development-order/04-first-cultivation.md` | 이번 작성·갱신 |
| 승인 후 기획 기록 | `docs/game-design/experience/characters.md`, `docs/game-design/systems/creatures.md`, `docs/game-design/experience/early-game.md` | 승인한 초기값 반영 |
| 공통 구조 기술 결정 | `docs/decisions/TECH-027-first-cultivation-and-individual-stats.md`, `docs/decisions/README.md` | TECH-027 생성·색인/PLAN 지침 연결 완료 |
| 공통 능력/정의 | `UnityProject/Assets/Scripts/Data/Definitions/Creature/BaseStatValues.cs`, `StatGenerationRange.cs`, `TraitDefinition.cs` | 같은 디렉터리에 신규 |
| 종류·배양·자원 정의 | `UnityProject/Assets/Scripts/Data/Definitions/Character/CharacterBalanceDefinition.cs`, `UnityProject/Assets/Scripts/Data/Definitions/Production/PortableCultivationDefinition.cs`, `UnityProject/Assets/Scripts/Data/Definitions/Resource/PrototypeResourceDefinition.cs` | 신규 |
| 기존 정의 확장 | `UnityProject/Assets/Scripts/Data/Definitions/Creature/CreatureBalanceDefinition.cs`, `UnityProject/Assets/Scripts/Data/Definitions/World/NaturalObjectDefinition.cs` | 범위/트레잇·원료 정보 추가 |
| 능력 계산·탄생 | `UnityProject/Assets/Scripts/Gameplay/Creature/HealthState.cs`, `IndividualStatsState.cs`, `CreatureStatFactory.cs`, `CreatureRuntimeState.cs`, `CreatureManager.cs` | 같은 디렉터리에서 신규/변경 |
| 인간의 수명·첫 작업 | `UnityProject/Assets/Scripts/Gameplay/Character/CharacterRuntimeState.cs`, `CharacterManager.cs`, `AssistantWorkState.cs` | 같은 디렉터리에 신규 |
| 이동 공유 | `UnityProject/Assets/Scripts/Gameplay/Movement/MovementProcessor.cs` | 기존 이동 계산 추출; 별도 등록 관리자 아님 |
| 최소 자원·회차 | `UnityProject/Assets/Scripts/Gameplay/Resource/PrototypeItemState.cs`, `PrototypeItemManager.cs`; `UnityProject/Assets/Scripts/Gameplay/Production/PortableCultivationState.cs`, `PortableCultivationCommands.cs`; `UnityProject/Assets/Scripts/Gameplay/World/NaturalObjectState.cs` | 물품/회차 신규, 자연물 잔량 변경 |
| 시작·진행·난수 | `UnityProject/Assets/Scripts/GameFlow/Session/Prototype/PrototypeStartRequest.cs`, `PrototypeRandomState.cs`; `UnityProject/Assets/Scripts/GameFlow/Progression/FirstCultivationProgressState.cs` | 신규 |
| 세션 연결 | `UnityProject/Assets/Scripts/GameFlow/Session/Prototype/PrototypeSession.cs`, `PrototypeSessionFactory.cs`, `PrototypeDefinitionCatalog.cs`, `WorldUpdateManager.cs`, `PrototypeSaveManager.cs` | 같은 디렉터리의 기존 파일 변경 |
| 저장 | `UnityProject/Assets/Scripts/Persistence/Snapshots/Prototype/PrototypeSessionSnapshot.cs`, `FirstCultivationSnapshot.cs`; `UnityProject/Assets/Scripts/Persistence/Restoration/Prototype/PrototypeSessionRestorer.cs`; `UnityProject/Assets/Scripts/Persistence/Serialization/Prototype/PrototypeSaveCodec.cs`, `PrototypeContentSignature.cs` | 스냅샷 추가·기존 복원/형식/서명 변경 |
| 대화·최소 설정 | `UnityProject/Assets/Scripts/Data/Presentation/Dialogue/DialogueDefinition.cs`; `UnityProject/Assets/Scripts/GameFlow/Progression/Dialogue.cs`; `UnityProject/Assets/Scripts/Presentation/UI/Dialogue/DialogueView.cs`; `UnityProject/Assets/Scripts/Presentation/UI/World/FirstCultivationView.cs`, `PrototypeTutorialSettings.cs` | 신규 |
| 월드 표현·HUD 연결 | `UnityProject/Assets/Scripts/Presentation/Character/PrototypeCharacterView.cs`, `UnityProject/Assets/Scripts/Presentation/Resource/PrototypeItemView.cs`; `UnityProject/Assets/Scripts/Presentation/World/PrototypeLaboratoryEntry.cs`; `UnityProject/Assets/Scripts/Presentation/UI/World/WorldHudView.cs` | 표현 신규·기존 연결 변경 |
| SO 에셋 | `UnityProject/Assets/SO/Character/ProtagonistBalance.asset`, `AssistantBalance.asset`; `UnityProject/Assets/SO/Creature/MintCreatureBalance.asset`; `UnityProject/Assets/SO/Creature/Traits/Swift.asset`; `UnityProject/Assets/SO/Production/FirstPortableCultivation.asset` | 같은 디렉터리의 나열 파일 신규, 민트 변경 |
| 시작 자원·대화 에셋 | `UnityProject/Assets/SO/Resource/StarterBiomass.asset`, `Wood.asset`, `Stone.asset`; `UnityProject/Assets/SO/World/StarterBiomass.asset`, `ForestPlainMap.asset`; `UnityProject/Assets/SO/Presentation/Dialogue/FirstMeeting.asset`, `FirstCultivationGuide.asset` | 신규/기존 시작 정의 확장 |
| 프리팹·임시 그림 | `UnityProject/Assets/Prefabs/Character/Temp_Protagonist.prefab`, `Temp_Assistant.prefab`; `UnityProject/Assets/Prefabs/Resource/Temp_GroundBundle.prefab`; `UnityProject/Assets/Prefabs/UI/Cultivation/Temp_FirstCultivation.prefab`; `UnityProject/Assets/Sprites/Character/Temp_Protagonist.png`, `Temp_Assistant.png`, `Temp_ProtagonistPortrait.png`, `Temp_AssistantPortrait.png`, `Temp_PortableCultivator.png`; `UnityProject/Assets/Sprites/Resource/Temp_GroundBundle.png` | 필요한 대체물만 신규. 도구는 조수 프리팹의 자식 참조 |
| 민트 표현 | `UnityProject/Assets/Prefabs/Creature/MintCreature.prefab` | 재사용·정의/상태 연결 변경 |
| 제품·검수 씬 | `UnityProject/Assets/Scenes/Gameplay/Laboratory/PrototypeLaboratory.unity`; `UnityProject/Assets/Scenes/Diagnostics/Cultivation/FirstCultivation.unity` | 제품 씬 확장·검수 씬 신규 |
| 검수 준비 도구 | `UnityProject/Assets/Scripts/Editor/Cultivation/FirstCultivationSetup.cs`; `docs/plans/evidence/PLAN-047/Inspect047.cs` | Editor 준비 도구와 일회성 검수 스크립트. 별도 런타임 Preview는 만들지 않고 공통 명령/Play 테스트 사용 |
| 번역 원본 | `UnityProject/Assets/CSV/Localization/PrototypeWorld.csv` | 첫 지시/능력치/대화/알림 ko/en 40개 추가; 생성 테이블은 기존 가져오기 절차 사용 |
| 테스트 | `UnityProject/Assets/Scripts/Tests/EditMode/Foundation/Cultivation/FirstCultivationTests.cs`, `IndividualStatsTests.cs`, `FirstCultivationSaveTests.cs`, `FirstCultivationEdgeTests.cs`; `UnityProject/Assets/Scripts/Tests/PlayMode/Cultivation/FirstCultivationFlowTests.cs` | 같은 디렉터리의 나열 파일 신규 |
| 증거 | `docs/plans/evidence/PLAN-047/README.md`와 연결된 JSON·PNG·검수 스크립트 | 실제 CLI JSON을 보존. XML/editor.log 별도 복제 대신 원본 결과·Console JSON 사용 |
| Sprite 요청 | `UnityProject/Assets/Sprites/Require/PLAN-047/README.md` | 6개 정적 교체 요청 발행·미수령 |

런타임 저장은 기존 사용자 데이터 루트의 `PrototypeSaves/<RunId>/current.json`·`previous.json`·`pending.json`을 유지한다. 검증에서는 별도 테스트 루트를 주입하며 사용자 저장을 덮어쓰지 않는다. 앱 설정 저장과 판의 저장은 분리한다.
새 폴더의 어셈블리 소속은 기존 Foundation/Presentation/Editor/테스트 경계를 따른다. 이름만으로 asmdef를 늘리지 않으며 필요 시 해당 기능 폴더의 `.asmref`로 기존 어셈블리에 연결하고 실제 경로를 기록한다.

## 작업 목록

- [x] 4단계 기준·선행 구현·능력치/트레잇 검토와 결과물 경로를 후보 PLAN에 정리한다.
- [x] 사용자 승인 후 제안의 채택/수정과 기획·기술 결정 원본을 연결하고 active 최대 1개를 확인한다.
- [x] 종류별 정의와 공통 능력/체력·개체별 생성값·최소 트레잇을 구현한다.
- [x] 인간의 단일 수명 경로·공통 이동·주인공 최소 자율 이동·조수 선택을 연결한다.
- [x] 시작 원료/자재·최소 물품 소유·조수 채취·휴대용 배양 회차와 첫 탄생을 연결한다.
- [x] 같은 Dialogue 처리로 첫 만남·튜토리얼·옵션·정지 이유를 연결하고 진행/대기/탄생/능력치 UI를 제공한다.
- [x] 새로운 상태·난수·소비/탄생 사실의 스키마/서명·저장·복원을 확장한다.
- [x] 프리팹·씬·SO·번역·임시 표현을 연결하고 필요한 Sprite 요청을 기록한다.
- [x] 아래 기능/실패/복원/수명/화면 검증을 실행하고 실제 증거를 남긴다.
- [x] 기획·기술 결정 접근 경로, PLAN·4단계 상태와 남은 아트/후속 경계를 갱신한다.

## 완료 기준과 검증 방법

빌드·고부하 테스트·실기기 검증은 기본 범위와 완료 조건에서 제외한다. 실행 승인과 구분하며 이번 PLAN은 Editor 기능 검증을 기준으로 한다.

| 기준 | 검증할 관찰 결과 | 방법·증거 |
| --- | --- | --- |
| 실제 첫 플레이 | 시설/배양 개체 0·인간 2로 시작 → 대화 → 조수 선택/한 번 지시 → 실제 채취/배양 → 민트 정확히 1마리. 지면 자재 보존 | 제품 연구소/Diagnostics Play Mode, start/cultivating/birth 화면 |
| 상태 독립·SO 보존 | 같은 정의를 쓰는 검수용 두 개체 중 하나의 체력/상태를 바꿔도 다른 개체와 SO 불변. 인간에도 공통 계산 적용 | 소수 개체 Edit Mode, 초기/변경/복원 값 비교 |
| 독립 추첨·트레잇 | 주입 난수의 경계값으로 두 스탯 범위·항목별 추첨·트레잇 없음/있음 검증. 효과는 한 번 적용, 작업 권한/코스트 불변 | Edit Mode; 대량 통계/고부하 대신 통제한 소수 입력 |
| 개체 속도의 실제 반영 | 서로 다른 생성 속도/빠른 발 효과가 같은 거리 이동 시간에 반영. FPS에 따른 진행 차이 없음 | 동일 게임 시간의 서로 다른 dt 분할, 기존 이동 회귀 |
| 조수 작업 성능 | 채취/배양 성능 변화가 각 진척에만 적용. 지시/대기만으로 원료 차감 안 됨. 채취량·소비량·잔량 보존 | Edit Mode, 실제 진행 상태 조회 |
| 실패와 중복 | 지시 연타·완료 재호출·원료 부족·길 막힘·대상 소진·출현 칸 부재에서 중복 회차/소비/탄생/난수 변경 없음. 조건 회복 후 동일 회차 진행 | 공통 명령과 제한된 시간 진행 시나리오 |
| 대화·튜토리얼 | 튜토리얼 on/off 모두 첫 만남 표시, 대화 중 정지, 사용자 정지 보존, 안내 뒤 자유 선택, 지시 때 강조 해제, 탄생 알림은 정지 안 함 | Play Mode 입력·정지 전후 논리값/화면 |
| 단계별 파일 복원 | 대화 중·지시 전·이동·부분 채취·투입 전·소비 직후·배양 중·탄생 직전·탄생 후 저장/새 세션 복원. ID/원료/회차/능력치/트레잇/난수/튜토리얼 일치 | 별도 테스트 루트 실제 JSON 왕복; 사건·효과 재실행 없음 |
| 복원 거부·실패 보존 | 없는 정의/트레잇·잘못된 능력치·물품 중복 보관·단계/소비 모순·중복 생성 ID 거부. 쓰기 실패 시 기존 파일과 현재 판 보존. 구스키마 원본 보존 | Edit Mode 실패 주입, 기존 파일 저장 회귀 |
| 수명·이동 기반 | 등록/제거/세션 교체/반복 Play 후 기존 인간·개체·A*·View/이벤트가 남지 않음. A* 접수/예산·대기 판정 보존 | 관련 046 회귀와 Domain Reload on/off; 고부하 아님 |
| UI·번역·에셋 | 조수와 주인공/민트 구분, 휴대용 도구·진행·대기·능력치/트레잇 표시, ko/en 누락 없음, UI 클릭의 월드 오입력 없음 | CSV 검토/가져오기, 1280×720·1920×1080 Editor 화면 |

development 완료는 첫 배양의 전체 기능과 필수 검증을 충족한 경우다. 정식 아트 미수령은 별도 요청 상태로 남길 수 있으나, 구분 가능한 표현·입력·저장·실패 처리 등 기능 미완료를 아트 대기로 대신하지 않는다.

## 후속 연결 경로 — 이번 실행에서 제외

| 후속 단계 | 남기는 일과 접근 경로 |
| --- | --- |
| [5단계](../todo/pre-production/development-order/05-work-and-construction.md) | 일반 생명체의 가능한 작업 목록·채취/운반/건설/가공 역량 생성과 실제 적용, 자율 배정·물품 이동·예약·유지 보충. 이번 생성/복원 경계와 물품 단일 보관처를 확장 |
| [6단계](../todo/pre-production/development-order/06-repeat-cultivation.md) | 시설 배양·주머니 개체·반복 추첨·작업 능력과 트레잇 비교, 시설 회차/자리 예약·가동 불능. 첫 생성값을 덮어쓰지 않음 |
| [7단계](../todo/pre-production/development-order/07-rooms-and-research.md) | 조수 연구·전문 계통·연구 속도와 공급/진척 |
| [8단계](../todo/pre-production/development-order/08-defense-and-recovery.md) | 피해/체력 0·대피·회복·비상 배양, 작업 중단/회복 후 기존 진척 재개 |
| [10단계](../todo/pre-production/development-order/10-session-and-content.md) | 조수 후보 세 슬롯·재추첨/최종 선택, 확정 시작값 전달, 전체 설정·시작/종료·말풍선/콘텐츠 통합 |

프로토타입·본편의 후속 PLAN은 [PLAN 지침](AGETNS.md) → [TECH-022](../decisions/TECH-022-prototype-state-and-persistence-contracts.md)·[TECH-026](../decisions/TECH-026-entity-lifecycle-and-update-ownership.md)·[TECH-027](../decisions/TECH-027-first-cultivation-and-individual-stats.md) → 이 PLAN의 결과를 읽는다. 이번 공통 계산의 재사용이 본편 콘텐츠·저장 호환·전투/작업 전부의 선구현을 뜻하지 않는다.

## 현재 상황과 다음 행동

- 2026-12-02: 승인한 4단계 구현·필수 기능/화면 검증 완료.
- 실제 동작: 인간 2명·원료 50·목재 20·석재 10 시작 → 첫 대화 → 조수 선택/첫 배양 → 원료 10 채취/1회 소비 → 20 작업량 → 민트 1마리.
- 저장 스키마 2. 기존 스키마 1은 원본 보존 후 거절한다. Editor 검수 파일은 `UnityProject/Temp/PLAN-047-Saves/`에 격리한다.
- 다음 행동: 5단계 자율 작업·운반·건설의 후속 PLAN을 별도로 작성·승인한다. 자동 착수하지 않는다.
- Sprite: [6개 정적 교체 요청](../../UnityProject/Assets/Sprites/Require/PLAN-047/README.md), 미수령. 정식 사용자 시각 확인은 대기다.
- 상세 구현/검증/한계: [실행 증거](evidence/PLAN-047/README.md).

## 검증 결과

| 날짜 | 대상·방법 | 실제 결과 | 판정 |
| --- | --- | --- | --- |
| 2026-12-02 | 작성 전 `node scripts/validate-agent-docs.mjs` | PLAN 46개·색인 46개·active 0개. 기존 과거 PLAN의 끊어진 링크 오류가 남음 | 상태 규칙 정상, 전체 검사 실패 |
| 2026-12-02 | 작성 후 `node scripts/validate-agent-docs.mjs`, 변경 문서 범위/공백 검사 | PLAN 47개·색인 47개·active 0개. PLAN-047과 4단계 연결의 신규 오류 없음. 기존 과거 PLAN의 끊어진 링크 213개 유지 | 신규 문서/상태 정상, 전체 검사 실패 |
| 2026-12-02 | 컴파일·Edit Mode | 고유 68건 통과. 전체 66/66 후 추가 경계 6/6(기존 4+신규 2); 첫 배양 총 35건 | 통과 |
| 2026-12-02 | Play Mode·직접 실행·화면 | 11/11. 직접 Domain Reload off/on 첫 탄생, ko/en·두 해상도 확인 | 통과 |
| 2026-12-02 | 완료 문서·환경·에셋 | PLAN/색인 47개 일치·active 0개·신규 오류 0. 기존 링크 213건 유지. 설정/폰트 원본 일치·변경 에셋 meta 누락 0 | 범위 내 정상, 전체 문서 검사 실패 |

## 관련 결정과 상태 전환

- 2026-12-02: 사용자 요청에 따라 신규 `proposed` 작성. active 전환·실행 승인 없음.
- 2026-12-02: 후속 사용자 명시 승인에 따라 `proposed → active`. 유일한 active로 실행하며 빌드·고부하는 제외한다.
- TECH-020·022·026을 적용하고 [TECH-027](../decisions/TECH-027-first-cultivation-and-individual-stats.md)에 이번 채택 결과와 후속 접근 경로를 기록했다.
- 2026-12-02: 4단계 기능·저장/실패/수명·화면 검증을 충족해 `active → completed`. 정식 아트 미수령과 후속 5~10단계는 별도 범위로 유지한다.
