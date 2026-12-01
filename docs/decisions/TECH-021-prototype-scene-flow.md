# TECH-021 첫 프로토타입의 씬 구성과 로딩 화면

- 결정일: 2026-12-01. 사용자가 새 게임의 씬 구성과 로딩 화면의 사용 시점을 지정했다.
- 적용 범위: 첫 프로토타입 설계. [3단계](../todo/pre-production/development-order/03-world-and-session.md)에서 부트·연구소 기반을 마련하고 [10단계](../todo/pre-production/development-order/10-session-and-content.md)에서 전체 경로를 연결·검증한다.
- 기준 기획: [시작과 결과 화면](../game-design/experience/wireframes/session/README.md). 씬별 책임과 전환 절차는 [씬 흐름 지침](../agents/scene-flow.md#씬별-책임)에 둔다.

## 결정과 이유

[기존 세 씬 구성](TECH-013-app-scenes-and-loading-screen.md)에서 새 게임 준비를 독립된 시작 선택 씬으로 분리한다. 시나리오·맵·조수는 한 판의 시작 조건을 차례로 고르는 과정이므로 한 씬에서 선택 상태를 이어간다. 조수 선택을 확정한 뒤 연구소에 새 게임 요청을 전달한다. 이어하기는 저장된 판을 사용하므로 타이틀에서 연구소로 바로 이동한다.

로딩은 모든 Unity 씬 전환에 공통으로 표시하는 화면이다. 별도 로딩 씬을 두면 목적지로 가기 위해 한 번 더 씬을 바꾸게 된다. 같은 선택 씬 안에서 이전·다음으로 이동할 때는 해당 단계의 UI만 교체한다.
