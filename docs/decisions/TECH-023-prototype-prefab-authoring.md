# TECH-023 대표 프리팹과 편집·동작 검수 기반

- 결정일: 2026-12-01.
- 근거: 사용자가 승인한 [PLAN-045](../plans/PLAN-045-prototype-prefab-authoring.md)의 기술 구현 위임.
- 기준: [2단계](../todo/pre-production/development-order/02-prefab-authoring.md), [TECH-020](TECH-020-balance-so-runtime-state.md), [TECH-022](TECH-022-prototype-state-and-persistence-contracts.md), [아트 방향](../game-design/experience/art-direction.md).
- 적용: 민트색 생명체·배양시설의 새 C#·SO·프리팹·Diagnostics 씬. 저장·게임 세션·실제 생산은 미구현이다.
- 대체: 기존 결정의 폐기 없음. 과거 게임 코드와 별도로 `DoomInc.Prototype` namespace에 구현한다.
- 후속 변경 예정: [TECH-026](TECH-026-entity-lifecycle-and-update-ownership.md)·[PLAN-046](../plans/PLAN-046-prototype-world-and-spatial-foundation.md)에서 개별 SpriteFramePlayer.Update를 종류별 수명 경계와 View의 명시적 표시 호출로 전환한다. TECH-025의 독립적인 기능별 등록 분류는 대체되었다. 현재는 후보 설계이며 PLAN-045의 당시 적용·검증 기록은 보존한다.

## 소유와 연결

| 책임 | 형태·소유·수명 | 연결과 정리 |
| --- | --- | --- |
| 종류별 밸런스 | Creature/FacilityBalanceDefinition SO, 에셋 | 개발용 ID·체력/내구도·코스트. 읽기 전용 API, 실행 상태 없음 |
| 개별 상태 | Creature/FacilityRuntimeState 일반 C# | 생성자가 정의를 검증하고 전달받는다. 각 인스턴스가 현재 체력/내구도 소유. 현재는 검수 씬이 생성·소유 |
| 프리팹 표현 | PrototypeCreature/FacilityView MonoBehaviour | 정의·표현 참조를 Inspector에서 편집. Bind로 받은 상태만 표시 연결하며 해제 시 참조 제거 |
| 동작 자료 | SpriteAnimationSet SO | 실제 전달된 Sprite와 프레임 시간. 밸런스와 분리, 클래스는 Data에 배치 |
| 프레임 재생 | SpriteFramePlayer MonoBehaviour | 개체별 시각 시간·프레임·정지 상태. 생산/탄생/저장 호출 없음 |
| 검수 | PrefabAuthoringPreview MonoBehaviour | 장면의 두 생명체·두 시설 상태와 임시 말풍선 인스턴스 소유. 비활성화 시 말풍선 파괴·상태 연결 해제 |

현재 상태 생성은 검수 준비이며 실제 탄생/복원 명령이 아니다. 판·개체 ID 발급과 저장은 3단계 이후에 TECH-022에 맞춰 추가한다. 기존 게임 클래스·로더·저장 기반을 호출하지 않는다.

## 편집과 공통화

- 두 대상에서 동일한 Sprite 프레임 선택·주기·정지/재개만 공통화했다. 행동·생산 규칙은 합치지 않는다. 별도 인터페이스·상속 계층·DI·싱글톤·변경 가능한 static 게임 상태를 만들지 않았다.
- Animator/Clip 대신 현재 필요한 Idle·Work 두 배열과 프레임 시간으로 시작했다. 전이·방향 이동이 필요해질 때 확장 여부를 판단한다.
- 민트 Idle_Down 4×250ms·Work_Down 6×120ms, 시설 Idle 4×250ms·Working 8×150ms를 기존 승인 아트에서 연결했다. 원본 이미지·메타는 변경하지 않았다.
- 말풍선은 개체의 `SpeechBubbleAnchor` 자식에 연결한다. 개체별 위치는 기준점, 공용 배경/텍스트 배치는 별도 `Temp_SpeechBubble.prefab`에서 편집한다. 현재 문구 `...`는 검수용이며 제품 대사·Localization 연결이 아니다.
- `Create Missing Sample Assets`는 없는 에셋만 생성하고 기존 편집값·GUID를 덮어쓰지 않는다. 기존 경로의 타입이나 필수 참조가 잘못되면 오류로 알린다.
- 에셋은 Unity Editor API로 생성하고 `.meta`도 Unity가 생성했다. Editor 어셈블리에 기본 UI 프리팹 생성용 `Unity.ugui` 참조 하나를 추가했으며 기존 어셈블리 이름·역할은 유지했다.
- 검수 UI는 개발용 IMGUI다. 정지·Idle·Work·정지/재개·표시 비율·UI 숨김과 H 복구를 제공한다. 제품 프리팹은 검수 코드·씬에 의존하지 않는다.

## 화면 검수와 한계

PPU 32와 원본 슬라이싱을 유지한다. Visual의 개발용 scale 0.5에서 전체 크기 A=1.0, B=0.75를 비교했다. 이는 최종 규격 승인이 아니다. 사람 기준은 높이 1.75 월드 단위의 임시 도형이고 배경 격자는 검수용이다. 수림 평지·자연광·림월드 기준 시점의 정식 아트 적합성을 완료로 처리하지 않는다.

현재 Pipeline 캡처의 출력 크기는 Game View 렌더 크기를 바꾸지 않는다. 따라서 실제 Game View를 1280×720 또는 1920×1080으로 설정하고 ScreenCapture로 원본 크기를 기록했다. 설치된 Editor에서 확인한 Game View 내부 API는 Editor 도구 한 곳에 격리했고, 임시 해상도와 원래 선택 복원 정보를 SessionState로 유지한다. 제품 코드에 이 의존성을 넣지 않는다.

실행 결과·실패 이력·환경 복원·사용자 확인 대기는 [PLAN-045 증거](../plans/evidence/PLAN-045/README.md)에 있다. 코드 컴파일과 Edit 6개, Play 3개씩 Domain Reload 두 조건을 통과했다. 실제 파일 IO·전체 게임·빌드·고부하·정식 시각 승인은 이 결과에 포함되지 않는다.
