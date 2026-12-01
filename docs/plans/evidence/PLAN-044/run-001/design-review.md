# PLAN-044 설계 검토 run-001

- 검토일: 2026-12-01.
- 대상: [TECH-022](../../../../decisions/TECH-022-prototype-state-and-persistence-contracts.md), [저장 정책](../../../../game-design/experience/wireframes/session/README.md#프로토타입-저장과-재개).
- 방법: 확정 기획과 계약을 대조하고 상태 전이를 문서상 추적했다. 아래 수량·ID는 검토용 예이며 밸런스 확정값이 아니다.
- 한계: 제품 구현·게임 실행·파일 저장·강제 종료 실험은 수행하지 않았다. 아래 결과는 설계상 기대 상태와 누락 검토이며 런타임 테스트 통과가 아니다.

## 대표 개체의 상태 추적

| 시점 | 공유 정의 | A | B | 물품 원본 |
| --- | --- | --- | --- | --- |
| 초기 | 같은 민트색 정의 K, 읽기 전용 | ID 1, 탄생값 a, 트레잇 tA, 물품 11 보관 | ID 2, 탄생값 b, 트레잇 tB, 물품 12 보관 | 11: 3개/개체1, 12: 5개/개체2 |
| A가 내려놓음 | K 불변 | ID·탄생값 유지, 빈손 | 모든 상태 유지 | 11만 지면 좌표 P로 보관처 이동, 총량 8 유지 |
| 저장 캡처 | K의 ID·콘텐츠 서명만 기록 | ID 1/a/tA | ID 2/b/tB | 물품 11/12와 각각의 보관처·수량 기록 |
| 복원 | 두 개체가 다시 같은 K 참조 | 1/a/tA, 빈손 | 2/b/tB, 물품12 | 11은 P, 12는 개체2. 새 개체·물품 생성 명령 미호출 |

확인 결과: 객체 소유·보관처·탄생값의 원본이 명시되어 있다. 실제 동일 SO 참조와 독립 상태의 검증은 2·3단계, 실제 운반은 5단계에서 수행한다.

## 시나리오 대조

| ID | 상황·기획 근거 | 문서상 기대 결과·검토 결과 | 실제 검증 시점 |
| --- | --- | --- | --- |
| S01 | 같은 SO의 A만 짐 내려놓기 / TECH-020 | 위 전후 표와 일치. 수량과 SO를 이중 원본으로 두지 않음 | 2·3·5 |
| S02 | 새 판·복원에서 중복 개체 / 3단계 | 실행 ID·다음 번호 검사, 후보 세션 게시 후 표현 연결. View 생성이 논리 개체를 추가하지 않음 | 3 |
| S03 | 없는 정의·중복 ID·끊어진 관계 | 전체 후보 복원 거절, 현재 세션·원본 보존. 개체 삭제나 기본 정의 치환 없음 | 3 |
| S04 | 배양 완료 직전/직후 / 생산·생명체 | 비용 소비·코스트 전환·ID·탄생값·완료가 확정된 경계만 저장. 완료 처리 재실행 없음 | 4·6 |
| S05 | 필요량 10, 도착 2, 개체 A의 미도착 몫 5 / 물류 | 다음 개체의 추가 배정은 최대 3. A가 집기 전 대피하면 8, 집은 뒤 대피하면 3 유지 | 5·6·8 |
| S06 | 시작 전 시설 고장 / 생산·물류 | 자리와 요청 해제, 회차 예약·미소비 도착분 보존. 운반물은 소유 보존 후 원본 규칙으로 재배분 | 6·8 |
| S07 | 진행 중 시설 고장과 부분/완전 수리 | 진행도·소비 사실 보존. 부분 수리는 중단 유지, 완전 수리 후 같은 회차 재개 | 6·8 |
| S08 | 상한 대기 A/B와 첫 회차 취소 / 생산 | 대기 시작 시각·예약 순번 보존. 복원 시 목록 순회 순서로 우선순위를 바꾸지 않음 | 6 |
| S09 | 연구 전환·완료/첫 중계기 / 연구 | 항목별 진척·완료와 최초 적용 사실 복원. 완료 이벤트 재발행 없이 효과 재계산 | 7·9 |
| S10 | 환자 이송 중 저장 / 유지·손실 | 환자 하나·구조자 하나의 관계, 병원 순서·남은 사망 시간 유지. 입실/복원으로 타이머 초기화 없음 | 8 |
| S11 | 쓰기 중 실패·강제 종료 | 완료 전 성공 처리 금지. 각 파일 교체 경계에서 최신 또는 직전 정상본을 찾을 수 있어야 함. 아직 플랫폼 실험 전 | 3 파일 IO·10 사용자 흐름 |
| S12 | 최신본 손상, 백업 정상 | 백업 시각과 돌아갈 진행을 설명하고 확인 후 복구. 정상 백업에 손상본을 덮어쓰지 않음 | 3·10 |
| S13 | 버전/콘텐츠 서명 불일치 | 원본 보존, 지원 불가 안내. 기존 모바일 저장·새 밸런스에 임의 변환 없음 | 3·10 |
| S14 | 완료/패배 기록 후 오래된 active 백업 존재 | 결과 기록이 우선하여 재실행·복구에서도 재개 금지. 종료 기록 실패는 결과 화면 유지 | 8·9 기반, 10 통합 |
| S15 | 결과 기록 임시 쓰기 중 프로세스 중단 | 미확정 종료 흔적이 있는 판은 active로 추정하지 않음. 정상 여부 확인·복구 안내, 다른 판은 영향 없음 | 3 IO 경계·10 결과 통합 |
| S16 | 판 A 쓰기가 늦게 끝난 뒤 판 B 시작 | 판 ID·세대·요청 순서로 A 결과가 B를 수정하지 못함. 파일 루트·세션도 분리 | 3·10 |
| S17 | 5분 자동 저장·수동 저장·종료 요청 겹침 | 한 판의 쓰기 직렬화. 성공 전 타이머 갱신/종료 성공 처리 금지, 저장 대상은 판 ID로 고정 | 3 기반·10 통합 |

기획 근거: [물류](../../../../game-design/systems/logistics.md), [생산](../../../../game-design/systems/production.md), [생명체](../../../../game-design/systems/creatures.md), [작업](../../../../game-design/systems/work.md), [연구](../../../../game-design/systems/research.md), [유지와 손실](../../../../game-design/systems/maintenance-and-loss.md).

## 후속 구현의 최소 범위와 경로 제안

경로 기준은 `C:/Dev/Unity/Doom_Inc/UnityProject/Assets/`다. 모두 미생성 제안이며 후속 PLAN에서 기존 코드와 이름·어셈블리 충돌을 확인한 후 확정한다. 기존 구현 재사용을 전제하지 않는다.

| 묶음 | 예정 파일 예 | 필요한 확인 |
| --- | --- | --- |
| 식별·원본 | `Scripts/Core/Identity/DefinitionId.cs`, `Scripts/Core/Identity/EntityId.cs`, `Scripts/Data/Definitions/Creature/CreatureBalanceDefinition.cs` | 중복 키·ID 안정성·정의와 실행 ID 구분 |
| 개체·세션 | `Scripts/Gameplay/Creature/CreatureRuntimeState.cs`, `Scripts/GameFlow/Session/LaboratorySessionState.cs` | 공유 SO와 개별 상태, 세션 종료 후 참조 격리 |
| 값 기록·복원 | `Scripts/Persistence/Snapshots/PrototypeSessionSnapshot.cs`, `Scripts/Persistence/Restoration/PrototypeSessionRestorer.cs` | 생성과 복원 분리, 검증 후 게시 |
| 파일 경계 | `Scripts/Persistence/Serialization/PrototypeSaveCodec.cs`, `Scripts/Persistence/Storage/PrototypeSaveStore.cs` | 임시/최신/백업/결과, 실패 주입·호환 검사 |
| Edit Mode 검증 | `Scripts/Tests/EditMode/Persistence/PrototypeStateOwnershipTests.cs`, `Scripts/Tests/EditMode/Persistence/PrototypeSaveStoreTests.cs` | S01~03·S11~16의 최소 모델 검증. 미래 게임플레이 대역으로 전체 구현 완료를 주장하지 않음 |
| 프리팹·SO (2단계) | `Prefabs/Creature/MintCreature.prefab`, `SO/Creature/MintCreatureBalance.asset` | 에셋 이름·기존 아트 재사용은 해당 PLAN에서 확정. 시설 샘플도 2단계에서 지정 |

1. 2단계에서는 생명체·시설 각 하나의 프리팹 편집과 개별 상태 연결을 검증한다. 현재 계약만으로 실제 편집 가능하다고 판정하지 않는다.
2. 3단계에서는 최소 맵·개체·위치·저장 모델과 저장소를 실제 연결한다. 새 코드의 어셈블리/진입점 격리와 기존 코드 공존 방식을 해당 PLAN에 명시한다.
3. 운반·연구·구조는 각 단계에서 원본 상태와 실제 명령 검증을 추가한다. 아래 미정을 먼저 결정한다.

## 후속 기획 결정과 검증 한계

- 능력치 전체 목록·분포·트레잇 효과: 4·6단계. 저장 계약은 생성값 보존을 보장하는 방향이며 실제 필드 목록을 대신하지 않는다.
- 건설 취소·철거·파괴의 자재 반환과 일반 제조 소비 시점: 5단계 또는 해당 기능 도입 전.
- 회복 완료와 사망 제한시간 동시 충족, 기본 회복 원료 고갈: 8단계. 이번 작업은 기존 상태·타이머를 보존하며 판정 우선순위를 만들지 않는다.
- 파일 교체·flush·저장 위치의 실제 동작, serializer 선택, 프리팹 연결: 후속 구현 환경에서 검증한다.
- 정식 아트·Unity 실행·빌드·성능·고부하 테스트는 수행하지 않았다.

## 문서 검사

명령: 저장소 루트에서 `node scripts/validate-agent-docs.mjs`.
원본 로그: [agent-docs-validation.txt](agent-docs-validation.txt). 기존 213건의 과거 PLAN 링크 오류와 새 문서 오류를 구분하여 PLAN에 결과를 기록한다.
