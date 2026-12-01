# PLAN-046 구현·검증 기록

검수일: 2026-12-01. [실행 PLAN](../../../PLAN-046-prototype-world-and-spatial-foundation.md)의 3단계 범위다. 첫 배양·생산·작업 배정·전투와 전체 프로토타입 완성을 뜻하지 않는다.

## 실행과 편집 진입

- 검수: [WorldFoundation.unity](../../../../../UnityProject/Assets/Scenes/Diagnostics/World/WorldFoundation.unity)를 열고 Play. 생명체 2개·시설 1개를 검수용으로 생성한다. 왼쪽 진단 패널에서 좌표 이동, 시설 생성, 장애물 변경, 선택 제거, 반경 조회, 새 판을 실행한다.
- 제품 기반: [PrototypeLaboratory.unity](../../../../../UnityProject/Assets/Scenes/Gameplay/Laboratory/PrototypeLaboratory.unity). 직접 Play 시 같은 초기화를 사용하지만 완성 시설·배양 생명체를 미리 생성하지 않는다.
- [PrototypeBootstrap.unity](../../../../../UnityProject/Assets/Scenes/Gameplay/Bootstrap/PrototypeBootstrap.unity)는 준비까지만 진행한다. `developmentEntry`를 명시적으로 켜거나 개발 진입 API를 호출할 때 연구소로 이동한다. 전체 시작 흐름과 Player의 씬 등록은 10단계 범위다.
- 맵 원본: [ForestPlainMap.asset](../../../../../UnityProject/Assets/SO/World/ForestPlainMap.asset). 250×250칸, 중앙 빈터, 초기 자연물 416개. `clearing`과 `placements`를 편집한다. 자연물 3종의 통행 차단·Sprite는 같은 SO/World 폴더의 개별 정의에서 편집한다.
- 민트 생명체의 검수 이동 속도는 초당 2칸이다. 대각선 구간은 실제 길이 √2를 사용한다. 지형·자연물 통행과 이 속도는 검수 초기값이며 확정 밸런스가 아니다.
- 바닥 62,500개 GameObject를 만들지 않는다. 한 Tilemap과 종류별 View로 표시한다. 임시 바닥·나무·돌·바이오매스 Sprite 5개와 HUD는 교체 대상이며 정식 아트 결과가 아니다.

## 기능 검증

- 최종 Edit Mode: 33/33 통과. 신규 월드 검사 27개와 PLAN-045 검사 6개. 원본은 `editmode-lifecycle-final.json`, 변환한 JUnit 형식 요약은 `editmode.xml`이다.
- Play Mode: 신규 5개와 PLAN-045 회귀 3개. 초기 씬 참조 누락을 수정한 뒤 통과했고, 마지막 세션 종료 보완 후에도 8/8 통과했으며 결과는 `playmode-lifecycle-final.json`이다. XML은 Pipeline 결과를 변환한 것이며 Unity Test Runner의 원본 XML이라고 주장하지 않는다.
- 범위/최근접 조회는 전체 조회와 대조했다. 시설의 다중 버킷 중복 제거·경계 교차, 동일 거리 ID 순서, 같은 버킷 안/밖 이동과 제거를 확인했다.
- A*는 별도 Dijkstra 구현과 대조했다. 8방향 10/14 비용, 모서리 통과 금지, 도달 불가, 최신 요청 교체, 통행 버전 변경, 오래된 결과, 도착 상태를 확인했다.
- 같은 5초 이동을 0.1/0.25/1초로 나누어 위치·도착 상태가 같음을 확인했다. 진행 중인 대각 구간의 현재/도착/양옆 셀은 차단을 거절하고, 미래 경로 변경은 안전한 구간 완료 후 재탐색한다.
- `CreatureManager`가 생명체 수명·상태·활성 목록을 소유한다. 시설은 등록/제거/상태 연결까지만 제공한다. 독립 보간/애니메이션 등록 관리자를 만들지 않았다.
- `WorldUpdateDriver.Update` 하나가 논리 갱신·탐색·저장 경계·표현을 호출한다. `SpriteFramePlayer`의 개별 Update는 제거했으며 기존 Authoring 씬은 씬 소유 호출로 재생한다. 정적인 자연물·시설을 월드 프레임 목록으로 순회하지 않는다.
- View 숨김은 논리 제거가 아니다. 종료된 세션은 개체·공간 등록·활성 목록·요청을 비우고 명령/탐색 진입도 닫는다. 이전 세션 참조로 새 변경을 보낼 수 없음을 검사했다.
- `domain-cycles.jsonl`: 실제 Play 상태에서 DisableDomainReload/None 각각 2회 확인. Driver 1개, 생명체 2개, View 2개. 새 판 전환 시 이전 세션 폐기·요청 0을 확인했다. 자동 Test Runner의 설정 처리와 별도로 직접 진입을 검사했다.
- 준비 실패를 주입한 뒤 재시도 버튼으로 복구했다. 제품 직접 진입과 Bootstrap의 명시적 개발 진입이 같은 초기화를 사용하는지 확인했다.

## 저장·실패 경계

- 스키마 1, 판 UUID별 최신 파일, UTF-8 JSON DTO, 콘텐츠 서명·본문 체크섬·길이·순번·시각을 사용한다. 실제 파일을 왕복하며 ID, 위치, 체력, 내구도, 지형 변경, 자연물, 시계, 정지, 목적지, 다음 ID를 복원한다.
- 현재 시작 입력은 고정 수림 맵 선택뿐이며 맵 ID로 표현한다. 아직 없는 조수 선택/탄생/작업/난수 필드는 미리 추가하지 않았다. 해당 단계에서 스키마와 복원 검사를 확장한다.
- 캐시·Transform·경로 노드는 저장하지 않는다. 이동 중 저장은 확정 셀과 목적지를 캡처하고 복원 후 새 경로를 요청한다. 전체 후보를 검증한 뒤 세션을 게시한다.
- 쓰기/검증/교체 실패, 부분 pending 파일, 손상, 중복 ID, 없는 정의, 잘못된 점유·수치·참조, 필수 필드 누락, 스키마·서명 불일치를 검사했다. 현재 파일·백업·실행 중 세션을 보존한다.
- 백업 읽기만으로는 복구하지 않는다. 시각과 진행 후퇴 안내 후 확인해야 교체한다. 복구 취소·실패·확인과 백업 시각 변경을 검사했고, 실제 복구 버튼도 클릭했다. 호환되지 않는 최신 파일은 백업 복구 API로도 덮어쓰지 못한다.
- 299/300초 경계, 정지/로딩 제외, 성공 후 간격 초기화, 실패 시 누적 시간 유지와 5초 재시도 간격, 수동 저장, 저장 성공을 요구하는 전환 API, 이전 세션의 늦은 완료를 확인했다.
- `result.json` 또는 `result.pending.json`이 있으면 최신·백업 재개와 진행 저장을 거절한다. 종료 기록 작성과 OS 종료 연결 자체는 아직 구현 범위가 아니다.
- Editor는 `UnityProject/Temp/PLAN-046-Saves/`에 저장한다. 자동 검사에는 고유 Tests/PlayTests 하위 루트, 수동 검수에는 새 UUID의 Interactive 판을 사용했다. 사용자 제품 저장 루트를 청소하거나 테스트에 사용하지 않았다.

## 최적화 관찰

- 채택: 8×8 배열 Uniform Grid, 일반 요청 접수 0.2초, A* 프레임 예산 256, 동시 검색 2개, 순환 32회, 우선 요청 4개 후 일반 요청 승격. 경로 역추적도 예산에 포함한다.
- 매 0.2초 모든 개체의 경로를 다시 계산하지 않는다. 목적지·통행 버전이 유효하면 경로를 재사용하고, 같은 도달 불가 요청도 반복 탐색하지 않는다.
- `spatial-observations.json`: 자연물 416·생명체 2·시설 1, 120개 논리 Tick. 이동 요청 1개, 최대 Tick 탐색 작업 34회. 일반 요청은 12번째 1/60초 Tick(0.2초)에 접수됐다. 반경 조회는 후보 13개에서 5개를 반환했다.
- 이 관찰의 논리 Tick CPU 시간은 평균 약 0.00028ms, 최대 약 0.0199ms였다. Editor의 짧은 동기 측정이며 렌더링·저장 IO·출시 프레임 시간이나 대량 개체 성능을 나타내지 않는다. 원시 값과 CPU 환경을 함께 보존했다.
- `GC.GetAllocatedBytesForCurrentThread`는 8192바이트 양성 대조군도 0을 반환했다. 따라서 논리 Tick 기록의 allocatedBytes=0을 무할당 증거로 사용하지 않는다.
- `allocation-observations.json`: 유효한 Unity `GC Allocated In Frame` 카운터로 실제 Play 프레임 30개를 별도 관찰했다. 약 18.9KB~128.7KB, 평균 24.3KB였다. Editor·HUD·진단·도구 비용이 포함되어 월드 로직만의 할당으로 귀속할 수 없다.
- 통행 변경은 현재 전체 경로 버전을 무효화한다. 지형 표시 색 갱신은 TerrainVersion 변경 때만 전체 셀을 확인한다. 많은 지형 변경·다수 이동 개체에서 국소 갱신 필요성은 후속 프로파일링 대상이다.
- 파일 저장은 현재 동기 IO이며 검증용 후보를 만든다. 대규모 저장 지연·전원 차단 전체 내구성·Player 성능은 미검증이다. HPA*/Flow Field/Jobs/Burst를 앞당겨 도입하지 않았다.

## 화면·조작 검수

- [720p 개요](world-overview.png), [1080p 이동 상태](selection-and-path.png), [복원](save-restored.png), [실제 쓰기 실패](save-failure.png), [영문 HUD](world-en-1080p.png), [진단 조회 범위](diagnostic-query.png).
- [한국어 복구 확인](recovery-ko-720p.png), [영어 복구 확인](recovery-en-1080p.png). 시각은 선택 언어로 표시하며 문구와 버튼이 패널 안에 들어가는지 직접 확인했다.
- 실제 마우스 선택, 일시정지, 저장, 진단 이동, 반경 조회, 복구 버튼을 클릭했다. UI 클릭 시 선택 유지, 시설 우회 후 도착, 정지 중 선택·카메라 조작을 확인했다. 휠 입력 단위 차이로 너무 작았던 확대 폭을 단계식으로 보완했다.
- Localization CSV 32개 키의 한국어/영어·인수·검토 스탬프를 검토하고 공식 프로젝트 Import 경로로 생성했다. 기존 테이블과 새 테이블의 일치 검사가 통과했다.
- Unity UI 스킬의 uGUI/visual-design 지침과 설치 패키지의 UICanvas, CanvasScaler, UIBasicLayout, EventSystem, InputModules, GraphicRaycaster, TMP 문서를 읽었다. 프로젝트의 Unity 6000.3·uGUI/TMP를 유지했고 패키지 업그레이드를 하지 않았다.

## 수정 이력·보존·한계

- 최초 Play 검사 실패는 생성된 씬의 신규 프리팹/맵 참조 누락이었다. Editor에서 참조를 다시 연결하고 누락 값만 채우도록 생성 도구를 수정했다. 첫 실패 결과와 이후 통과 기록을 함께 보존했다.
- 개발 중 PointerEventData API 사용 오류 1건을 수정했다. 코드 컴파일과 임시 script eval의 Newtonsoft 중복 어셈블리 오류는 구분했다. 최종 코드 컴파일 오류는 없다. 최종 Console의 오류 1건은 초기화 실패 테스트에서 LogAssert로 확인한 의도적 map=null 예외다. 원본 로그는 지우지 않았다.
- 초기화 실패 테스트의 예상 예외, 손상 fixture의 경고, 시작 전부터 있던 PLAN-045 오류는 로그에서 지우지 않았다. `unity.log`의 과거 실패를 최종 실패로 혼동하지 않는다.
- 기존 변경은 시작 전 ZIP·해시 목록으로 보존했다. TMP가 Play 검수 중 확장한 동적 폰트는 시작 시점 파일로만 복원하고 해시를 확인했다. 원래 사용자 변경까지 되돌리는 Git reset은 사용하지 않았다.
- `environment-restore.json`: 시작 씬, Play 중지, Run In Background=false, DisableDomainReload, 캡처 크기 선택을 복원한다. Android 빌드 타깃·패키지는 바꾸지 않는다.
- 문서 전체 검사는 과거 PLAN-001~043의 기존 링크 오류 213건 때문에 전체 통과가 아니다. 이번 경로·상태·줄 수·공백 검사와 구분한다.
- 빌드·고부하 테스트·실제 OS 종료 저장은 실행하지 않았다. [TECH-026](../../../../decisions/TECH-026-entity-lifecycle-and-update-ownership.md)의 본편 적용 지침과 후속 접근 경로는 유지한다.
