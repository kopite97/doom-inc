---
id: PLAN-044
type: development
status: completed
title: 프로토타입 1단계 데이터·상태·저장 계약 설계
updated: 2026-12-01
---

# PLAN-044 프로토타입 1단계 데이터·상태·저장 계약 설계

## 목표

프리팹·종류별 SO·개체별 런타임 객체·세션·저장 기록의 책임을 정하고, 대표 프리팹 제작과 최초 저장·복원 구현에 사용할 최소 계약을 마련한다.
이번 PLAN은 1단계의 설계 작업 단위다. 문서 검토 완료를 실제 두 개체의 상태 독립성·저장·복원 검증 완료나 1단계 전체 확인 기준 충족으로 기록하지 않는다.

## 범위

- 포함: 데이터 분류와 단일 원본, 상태 소유·수명, 정의 ID·개체 ID, 새 생성과 복원 순서, 최초 저장 대상과 후속 확장 경계, 저장 정책 논의, 대표 정상·실패 시나리오와 후속 구현 범위.
- 제외: 제품 C# 코드·씬·프리팹·SO 에셋 생성, 실제 파일 저장 구현, 게임플레이 구현, 기존 코드 재사용·삭제·이관, 과거 저장 호환 구현, 패키지 설치, 클라우드·네트워크, 정식 아트 제작, 빌드·고부하 테스트.
- 작업 요청·위임 근거: 2026-12-01 사용자가 첫 단계 진행 의사를 밝혀 후보를 작성했다. 설계 문서가 결과물이고 구현은 후속이라는 설명을 확인한 뒤 “좋아 PLAN을 승인할게.”라고 승인하여 이 설계 범위를 실행한다.
- 새 구현의 밸런스 원본은 종류별 SO, 개별 실행 상태는 일반 C# 객체, 연구 등 한 판의 변화는 세션이라는 기존 결정을 유지한다. 모든 시스템의 최종 스키마나 범용 프레임워크를 먼저 설계하지 않는다.
- Sprite 요청은 없다. 요청 폴더나 Unity 에셋을 만들지 않는다.

## 기준 문서와 선행 조건

- 개발 순서: [1. 데이터·상태·저장 경계](../todo/pre-production/development-order/01-data-and-state.md), [전체 MAP](../todo/pre-production/development-order/README.md).
- 범위와 기획: [프로토타입 범위](../agents/pre-production/direction/scope.md), [기획 MAP](../game-design/README.md), [생명체](../game-design/systems/creatures.md), [물류](../game-design/systems/logistics.md), [생산](../game-design/systems/production.md).
- 시작·종료 계약: [시작과 결과 화면](../game-design/experience/wireframes/session/README.md), [씬 흐름](../agents/scene-flow.md), [TECH-021](../decisions/TECH-021-prototype-scene-flow.md).
- 확정한 데이터 방향: [TECH-020](../decisions/TECH-020-balance-so-runtime-state.md), [프리팹 편집과 데이터 분리](../agents/implementation.md#프리팹-편집과-데이터-분리).
- 설계 지침: [데이터·저장 준비](../agents/pre-production/technology/data-and-persistence.md), [객체 설계](../agents/object-design.md), [아키텍처](../agents/architecture.md), [추상화](../agents/abstraction.md).
- 작업·기록 지침: [작업 절차](../agents/workflow.md), [PLAN 관리](AGETNS.md), [기획 지침](../agents/game-design.md), [프로젝트 구조](../agents/project-structure.md), [명명](../agents/naming.md), [검증](../agents/verification.md).
- 선행 구현 PLAN은 없다. PLAN-001~043은 과거 구현 이력이며 새 프로토타입의 구현·검증 증거로 승계하지 않는다.

## 결과물 저장 위치

아래 경로의 기준 루트는 `C:/Dev/Unity/Doom_Inc`다. 예정 산출물은 실행 시 실제 내용이 생길 때 생성한다.

| 산출물 | 기준 루트 아래 디렉터리·파일명 | 생성/변경/재사용·현재 상태 |
| --- | --- | --- |
| 작업 범위·진행·결정 대기·검증 결과 | `docs/plans/PLAN-044-prototype-data-state-and-save-contracts.md` | 생성·실행 기록 갱신 |
| PLAN 목록 | `docs/plans/README.md` | 상태 동기화 |
| 데이터 소유·식별·초기화·복원·저장 기술 계약 | `docs/decisions/TECH-022-prototype-state-and-persistence-contracts.md` | 생성. 선택 이유·대안·적용 예정 단계 포함 |
| 기술 결정 MAP | `docs/decisions/README.md` | TECH-022 연결 |
| 플레이어 관점의 저장·재개·실패 처리 정책 | `docs/game-design/experience/wireframes/session/README.md` | 사용자 결정 반영. 기술 형식·클래스는 TECH에 기록 |
| 저장 관련 미정 질문 색인 | `docs/game-design/management/open-questions.md` | 후속 저장 화면 질문과 원본 연결 |
| 준비 현황과 단계 연결 | `docs/todo/pre-production.md`, `docs/todo/pre-production/development-order/01-data-and-state.md`, `docs/todo/pre-production/development-order/README.md` | 계약·PLAN 연결. 구현 검증 상태는 별도로 유지 |
| 후속 결정 안내 | `docs/agents/implementation.md`, `docs/agents/pre-production/technology/data-and-persistence.md`, `docs/decisions/TECH-020-balance-so-runtime-state.md` | 미정 안내를 최신 원본 링크로 갱신. TECH-020 원문은 보존하고 후속 연결 추가 |
| 설계 검토 시나리오·근거·후속 검증 대응표 | `docs/plans/evidence/PLAN-044/run-001/design-review.md` | 생성. 실제 실행 결과가 아닌 문서상 검토임을 표시 |
| 문서 검사 로그 | `docs/plans/evidence/PLAN-044/run-001/agent-docs-validation.txt` | 생성. 설계 검토 후 검사와 완료 상태 전환 후 검사를 순서대로 기록 |
| 제품 코드·Unity 에셋·화면/영상 | 해당 없음 | 이번 설계 PLAN의 산출물이 아님 |

추가 검토 회차는 `run-002`부터 증가시키고 이전 증거를 덮어쓰지 않는다. 후속 구현은 구체 코드·에셋·테스트 경로를 별도 PLAN에 지정한다.

## 작업 목록

- [x] 후보 PLAN의 범위·예정 산출물 경로와 완료 기준 지정.
- [x] 확정 규칙·사용자 결정이 필요한 정책·기술 위임·후속 단계 항목을 분류한다.
- [x] 프리팹 구성, SO 설정, 개체 상태, 세션 상태, 저장 기록의 책임과 단일 원본을 표로 정리한다.
- [x] 상태별 소유자·수명·Unity 의존 범위·초기화·정리 책임을 정한다. 전역 공유나 추상화를 도입한다면 구체 근거와 단순한 대안을 비교한다.
- [x] 정의 ID와 개체 ID의 발급·참조·안정성, 중복 ID·없는 정의·끊어진 관계의 처리 계약을 정한다.
- [x] 새 생성과 복원을 구분한다. 탄생 시 결정된 능력치·트레잇을 복원할 때 다시 뽑지 않고, 정의 연결·객체 생성·관계 복구·진행 재개 순서를 정한다.
- [x] 3단계의 최초 저장 대상과 이후 운반·배양·연구·구조·종료 상태의 추가 시점을 구분한다. 실제 상태, 예약, 파생 집계와 재계산할 경로를 나누고 자원 중복 소유를 막는 조건을 적는다.
- [x] 저장 시점·슬롯·이전 저장 취급·오류 복구의 플레이어 정책을 논의하고, 확정된 정책 안에서 파일 형식·버전 검사·쓰기 실패 처리의 기술 방식을 선택한다.
- [x] 목표 달성·패배 후 타이틀로 돌아온 판은 재실행해도 이어하기에서 제외되는 기존 규칙과 저장 실패 처리의 연결을 검토한다.
- [x] 아래 대표 시나리오를 문서상으로 추적하고 각 상태의 근거·기대 결과·미정 사항·실제 검증 예정 단계를 기록한다.
- [x] TECH와 기획 원본, 준비 현황에 결과를 연결하고 후속 구현의 최소 범위·필수 검증·산출물 경로를 제안한다.
- [x] 문서 검사와 변경 범위 검토 결과를 기록한다. 기존 오류와 새 오류를 구분한다.

## 결정할 항목과 결정 시점

| 항목 | 이번 PLAN에서 다룰 내용 | 구분 |
| --- | --- | --- |
| SO·프리팹·런타임·세션 역할 | TECH-020을 구체적인 소유·접근·수명 계약으로 연결 | 기존 확정 방향 + 기술 위임 |
| 저장 시점과 슬롯 | 수동 + 플레이 5분 주기 + 메뉴 복귀·정상 종료. 판별 최신 저장 하나, 여러 판 중 선택 | 2026-12-01 사용자 선택으로 확정 |
| 저장 실패·손상·호환 실패 | 기존 파일·현재 진행 보존, 재시도, 확인 후 직전 정상 백업 복구, 호환 버전만 지원 | 2026-12-01 사용자 선택으로 확정 |
| 저장 형식과 ID | 명시적 JSON DTO, 정의 키·판 UUID·판 내 증가 ID, 후보 세션 검증 후 게시 | TECH-022의 기술 결정. 기존 JSON 코드는 재사용하지 않음 |
| 종료된 판 | 결과 기록 성공 후 타이틀 복귀. 실패 시 결과 화면 유지, 결과 기록은 백업보다 우선 | 기존 확정 규칙과 사용자 실패 정책 연결 |
| 능력치·트레잇 | 생성값 보존과 복원 계약만 준비 | 구체 항목·분포·효과는 4·6단계 착수 전 해당 범위에서 결정 |

정책을 임의의 기본값으로 확정하지 않는다. 결정에 의존하지 않는 소유·식별·상태 분류와 시나리오 검토는 계속 진행할 수 있다.

## 완료 기준과 검증 방법

| 기준 | 실행할 검증 | 필요한 증거 |
| --- | --- | --- |
| 값의 원본·소유자·수명·저장 여부가 명확함 | 대표 생명체 두 마리·시설·세션 상태의 책임표를 추적 | TECH-022와 설계 검토 기록 |
| 같은 SO의 두 개체가 독립 상태를 갖도록 계약됨 | A만 짐을 내렸을 때 B와 SO가 보존되고 복원 후 ID·능력치·트레잇·운반물이 이어지는 기대 상태를 표로 대조 | 문서상 전후 상태, 후속 실제 테스트 대응 |
| 생성·복원·실패 경계가 정의됨 | 새 탄생, 진행 중 배양, 운반 예약, 중복 ID·없는 정의·손상 기록을 단계별로 추적 | 초기화·복원 순서와 실패 시나리오 |
| 플레이어 저장 정책이 구현 가능할 만큼 정리됨 | 저장·종료·재개·실패·종료된 판 제외의 사용자 결정과 기술 계약을 대조 | 담당 기획 원본과 결정 근거 |
| 최초 구현과 후속 확장 범위가 구분됨 | 2단계 프리팹 연결, 3단계 최초 복원, 이후 기능별 상태 확장에 매핑 | 후속 구현·검증 대응표 |
| 문서와 상태가 일치하며 새 오류가 없음 | `node scripts/validate-agent-docs.mjs`, 변경 diff와 기존 오류 비교 | 검사 로그·변경 검토 기록 |

설계에 필요한 사용자 정책이 미정이거나 계약 간 충돌이 남으면 완료 처리하지 않는다. 게임 실행·저장 복원 테스트는 이번 PLAN에서 수행하지 않으며, 후속 구현의 실제 증거로 단계 확인 기준을 충족한다. 빌드·고부하 테스트도 기본 검증에서 제외한다.

## 현재 상황과 다음 행동

- 마지막으로 확인한 사실: 2026-12-01 PLAN-044를 유일한 active로 전환하고 사용자 저장 정책 세 항목의 답변을 받았다. TECH-022와 기획 원본·설계 검토 S01~S17을 작성했다.
- 현재는 설계 계약·사용자 저장 정책·17개 문서상 시나리오 대조와 신규 오류 검사를 마쳐 completed다. 1단계의 실제 상태 독립성·저장 복원 확인 기준 전체를 통과했다는 뜻은 아니다.
- 다음 행동: 2단계 대표 프리팹·편집 검증의 후속 PLAN을 준비한다. 실제 저장·복원은 3단계부터 확인한다. 다음 PLAN은 생성·활성화하지 않았다.
- 남은 사항: 이 설계 PLAN의 필수 미정은 없다. 능력치 상세·게임플레이 예외와 serializer·파일 IO의 실제 구현 검증은 [후속 범위](evidence/PLAN-044/run-001/design-review.md#후속-기획-결정과-검증-한계)에 연결했다.
- 기존 문서 검사 오류: 과거 PLAN의 끊어진 로컬 링크 213건. 이번 설계 범위와 분리해 기록하며 전체 검사 통과로 표현하지 않는다.
- 기존 사용자 변경: `UnityProject/Assets/Fonts/Mulmaru/MulmaruDynamic.asset`. 이번 문서 작업의 수정 대상이 아니다.

## 검증 결과

| 날짜 | 대상·환경·실행 방법 | 기대 결과·실제 결과 | 판정·증거 |
| --- | --- | --- | --- |
| 2026-12-01 | Windows PowerShell, 저장소 루트에서 후보 작성 전 `node scripts/validate-agent-docs.mjs` | PLAN 43개, active 0개, 로컬 링크 오류 213건 | active 최대 1개 충족. 전체 검사는 기존 오류로 실패. 작성 전 도구 출력 확인 |
| 2026-12-01 | 후보 작성 후 같은 검사 및 `git diff --check` | PLAN·목록 44개, active 0개, 기존 PLAN-001~043의 로컬 링크 오류 213건 유지. 신규 오류 없음. diff 공백 오류 없음 | 후보 문서·목록 일치. 전체 문서 검사는 기존 오류로 종료 코드 1. 도구 출력 확인 |
| 2026-12-01 | TECH-022·기획 원본과 S01~S17을 문서상 추적 | 상태 소유·재소비/재추첨 방지·예약·종료 기록 우선·복구 계약을 연결하고 실제 검증 단계를 분리함 | 설계 검토 완료. [근거·시나리오·한계](evidence/PLAN-044/run-001/design-review.md). 게임 테스트가 아님 |
| 2026-12-01 | 설계 산출물 작성 후 `node scripts/validate-agent-docs.mjs`, `git diff --check -- docs` | PLAN·목록 44개, active 1개(PLAN-044). 기존 과거 PLAN 링크 오류 213건만 존재하며 신규 오류·문서 diff 공백 오류 없음 | 범위 내 문서 검사 충족. 전체 검사 종료 코드 1 유지. [원본 로그](evidence/PLAN-044/run-001/agent-docs-validation.txt) |

설계 검토는 [run-001 기록](evidence/PLAN-044/run-001/design-review.md)에 있다. 런타임 검증은 미실행이며 문서 검토와 구분한다.

## 관련 결정과 상태 전환

- 기존 결정: [TECH-020](../decisions/TECH-020-balance-so-runtime-state.md), [TECH-021](../decisions/TECH-021-prototype-scene-flow.md).
- 새 결정: [TECH-022](../decisions/TECH-022-prototype-state-and-persistence-contracts.md). 설계 계약이며 제품 코드 미적용.
- 사용자 정책 결정: 2026-12-01 비동기 질문 세 항목에 모두 추천안을 선택했다. 저장 시점·다중 판/최신 저장·실패 보존/백업 확인/호환 지원 정책을 [기획 원본](../game-design/experience/wireframes/session/README.md#프로토타입-저장과-재개)에 반영했다.
- 2026-12-01: 신규 → proposed. 사용자의 첫 단계 진행 의사를 근거로 후보를 작성했다. PLAN 실행·활성화 승인은 별도로 기록할 예정이며 active로 전환하지 않았다.
- 2026-12-01: proposed → active. 사용자가 결과물 설명을 확인한 뒤 “좋아 PLAN을 승인할게.”라고 명시적으로 승인했다. 기존 active 0개를 확인하고 설계 범위를 실행한다.
- 2026-12-01: active → completed. 승인된 설계 산출물·사용자 정책·문서상 검토와 신규 오류 검사를 완료했다. 기존 213건의 과거 링크 오류, 런타임 미검증과 단계별 후속 범위를 보존했다. 다음 PLAN을 활성화하지 않는다.
