# 기술 결정 MAP

개발 중 선택한 구조·도구·구현 방법과 그 이유를 기록한다.
작업 상태와 검증 결과의 원본은 [PLAN](../plans/README.md)이다.

2026-11-17 기획 재수립 이후 기존 TECH 기록은 구현 이력으로 보존한다. 기록의 deprecated 기획 참조는 당시 근거이며, 새 게임 규칙은 [새 기획 MAP](../game-design/README.md)에서 확인한다.

## 기록할 때

- 여러 기능에 영향을 주거나 나중에 변경 비용이 큰 기술 선택을 기록한다.
- 예: 상태 저장 형식, 컴포넌트 구성 방식, 시간 진행 방식, 패키지·도구 선택.
- 사소한 변수명·메서드 분할·일회성 수정은 PLAN에 필요한 만큼만 남긴다.
- 승인 기획 안의 개발 위임은 에이전트가 결정하고 근거를 기록할 수 있다.
- 새 게임 규칙·콘텐츠 범위 변경은 사용자 승인 후 [기획 지침](../agents/game-design.md)에 따라 해당 주제 문서에 반영하고 MAP의 문서 목록을 갱신한다.
- 기술 결정으로 기획의 미정 항목을 확정하거나 승인된 기획을 덮어쓰지 않는다.

## 작성 방법

1. [_template.md](_template.md)를 복사해 `TECH-NNN-주제.md`로 작성한다.
2. 관련 active PLAN, 기준 기획, 결정 내용·이유·비교한 대안·영향·검증 방법을 적는다.
3. 실제 적용 코드·설정과 검증 결과 PLAN을 연결한다. 제안과 적용 사실을 구분한다.
4. 결정을 바꾸면 새 결정에서 이전 문서를 연결하고 이전 문서에도 대체 관계를 남긴다.
5. PLAN의 다섯 상태를 기술 결정의 진행 상태로 복제하지 않는다.

기술 결정은 `TECH-` ID를 사용하고, 게임 기획의 기존 `D-` ID와 PLAN의 `PLAN-` ID를 재사용하지 않는다.
게임 규칙·수치와 전체 기획 설명은 기준 문서에 링크하여 중복을 줄인다.

## 결정 목록

| 결정 | 적용 내용 | 관련 작업 |
| --- | --- | --- |
| [TECH-001](TECH-001-thing-foundation.md) | 최소 SO 분류·Thing/컴포넌트·식별·단일 자원 소속 | [PLAN-003](../plans/PLAN-003-thing-foundation.md) |
| [TECH-002](TECH-002-repository-layout.md) | 루트 단일 저장소·생성 파일 제외·Unity 바이너리 LFS 범위 | [PLAN-005](../plans/PLAN-005-repository-setup.md) |
| [TECH-003](TECH-003-map-and-placement.md) | Map 단일 공간 상태·회전·공통 배치 명령·검증용 화면 | [PLAN-004](../plans/PLAN-004-map-and-commands.md) |
| [TECH-004](TECH-004-session-and-persistence.md) | 한 판 단계·공통 갱신·JSON 단일 슬롯·검증 후 복원·실패 보존 | [PLAN-007](../plans/PLAN-007-gameflow-and-persistence.md) |
| [TECH-005](TECH-005-initial-laboratory-and-jobs.md) | 실제 시작·건설/수집 Job·운반 예약·전량 입고 회차·플레이 저장 v2 | [PLAN-008](../plans/PLAN-008-initial-construction-and-logistics.md) |
| [TECH-006](TECH-006-production-and-manager-boundaries.md) | Manager 책임·명명 정비와 가공·배양 확장 | [PLAN-009](../plans/PLAN-009-processing-cultivation-and-workers.md) |
| [TECH-007](TECH-007-invasion-time-and-save-boundaries.md) | 외부 활동·보고 분리·목표 시각 분할과 저장 v4/종료 이관 | [PLAN-010](../plans/PLAN-010-invasion-activity-and-reports.md) |
| [TECH-008](TECH-008-run-ending-presentation.md) | 일시적 멸망 연출 시계·화면 요청 식별·결과 조회·종료 복원과 재시작 | [PLAN-011](../plans/PLAN-011-destruction-results-and-restart.md) |
| [TECH-009](TECH-009-csv-data-catalog.md) | CSV·Registry·Data와 초기 로딩 | [PLAN-012](../plans/PLAN-012-csv-so-data-and-game-data-store.md) |
| [TECH-010](TECH-010-responsive-ui-and-mobile-input.md) | uGUI·EnhancedTouch·안전 영역·입력 취소와 실제 Android 진입 | [PLAN-013](../plans/PLAN-013-responsive-ui-and-mobile-input.md) |
| [TECH-011](TECH-011-mobile-ui-state-and-assets.md) | 시설 상태 공통 조회·UI 탐색 수명·독립 설정·임시 에셋 참조 | [PLAN-014](../plans/PLAN-014-mobile-ui-ux-and-facility-status.md) |
| [TECH-012](TECH-012-topic-json-catalog.md) | 주제별 JSON·타입 DTO·정확한 수치 해시와 빌드 없는 씬 검사 | [PLAN-015](../plans/PLAN-015-topic-json-definition-data.md) |
| [TECH-013](TECH-013-app-scenes-and-loading-screen.md) | 공통 초기화·씬 전환 싱글톤·코루틴 LoadingScreen·앱 UI 수명 | [PLAN-016](../plans/PLAN-016-bootstrap-title-and-scene-flow.md) |
| [TECH-014](TECH-014-production-storage-and-shared-ui-contracts.md) | 생산 공통 판정·파일 교체·명시적 상태·공용 UI 계약 | [PLAN-017](../plans/PLAN-017-production-storage-status-and-shared-ui.md) |
| [TECH-015](TECH-015-localization-and-csv-text.md) | Unity Localization·CSV 원본·앱 언어 수명·번역 검토 | [PLAN-018](../plans/PLAN-018-localization-and-csv-text-management.md) |
| [TECH-016](TECH-016-popup-lifetime-and-presentation.md) | 공용 Popup·요청 소유 범위·표시/입력·확인 인계 | [PLAN-019](../plans/PLAN-019-shared-popup-system.md) |
| [TECH-017](TECH-017-laboratory-world-rendering.md) | 연구소 월드 카메라·Tilemap·SpriteRenderer와 uGUI 투영 | [PLAN-027](../plans/PLAN-027-laboratory-tilemap-and-sprite-rendering.md) |
| [TECH-018](TECH-018-creature-movement-interpolation.md) | 읽기 전용 이동 관찰·화면 소유 보간·표시와 입력 게시·세션 수명 | [PLAN-028](../plans/PLAN-028-creature-movement-interpolation.md) |
| [TECH-019](TECH-019-facility-art-and-committed-events.md) | 시설별 프레임·실제 생산/이전 성공 관찰·화면 소유 반응 | [PLAN-029](../plans/PLAN-029-laboratory-processing-cultivation-storage-art.md) |
| [TECH-020](TECH-020-balance-so-runtime-state.md) | 프로토타입의 종류별 밸런스 SO와 개체별 런타임 상태, 본편의 SO 적용 방향 | [사전준비 1단계](../todo/pre-production/development-order/01-data-and-state.md) |
| [TECH-021](TECH-021-prototype-scene-flow.md) | 첫 프로토타입의 네 씬, 시작 선택 세 단계, 모든 씬 전환의 공용 로딩 | [사전준비 10단계](../todo/pre-production/development-order/10-session-and-content.md) |
| [TECH-022](TECH-022-prototype-state-and-persistence-contracts.md) | 프로토타입·본편 공통 상태 소유·정의/실행 ID·생성/복원·파일 저장/결과 보존 계약. 본편 적용 확대 근거는 해당 문서 | [PLAN-044](../plans/PLAN-044-prototype-data-state-and-save-contracts.md) |
| [TECH-023](TECH-023-prototype-prefab-authoring.md) | 대표 정의·개별 상태·프레임 재생·말풍선 기준점과 독립 검수 씬 | [PLAN-045](../plans/PLAN-045-prototype-prefab-authoring.md) |
| [TECH-024](TECH-024-map-spatial-query-direction.md) | Spatial Hash 적용 요청·배열 격자 대안·조회와 경로 탐색의 책임 및 최적화 권고안. 아직 미구현 | [사전준비 3단계](../todo/pre-production/development-order/03-world-and-session.md) |
| [TECH-025](TECH-025-central-world-update.md) | 중앙 갱신·A* 간격/예산. 기능별 독립 등록 분류는 TECH-026으로 대체 | [PLAN-046](../plans/PLAN-046-prototype-world-and-spatial-foundation.md) |
| [TECH-026](TECH-026-entity-lifecycle-and-update-ownership.md) | 종류별 관리자의 단일 수명 경계·개체 상태 원본·View 표시·단계별 구현/후속 참조 기준 | [PLAN-046](../plans/PLAN-046-prototype-world-and-spatial-foundation.md) |
| [TECH-027](TECH-027-first-cultivation-and-individual-stats.md) | 첫 배양 회차·개체별 능력치·인간/생명체 공통 계산과 저장 경계 | [PLAN-047](../plans/PLAN-047-prototype-first-cultivation.md) |
