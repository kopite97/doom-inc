# PLAN-047 Sprite 요청

출처: [PLAN-047](../../../../../docs/plans/PLAN-047-prototype-first-cultivation.md). 절차와 임포트: [아트 지침](../../../../../docs/agents/art-assets.md).

상태: 정식 아트 요청 / 미수령 / 미적용 / 사용자 시각 확인 대기. 현재 기능은 아래 Temp_ 대체물로 검증한다. 정식 제작은 사용자 담당이며 이 요청은 제작 실행 승인이 아니다.

## 공통 명세

2026-12-02 확인한 [Art 디자인 MAP](../../../../../../Art/docs/agetns/design/README.md), [스프라이트 규격](../../../../../../Art/docs/agetns/design/sprite-specs.md), [캐릭터 기본](../../../../../../Art/docs/agetns/creation/characters/basics.md), [Art 구조](../../../../../../Art/docs/agetns/project-structure.md)를 적용한다. Art 방향 문서의 구 기획 지하 연구소는 이번 야외 첫 시작에 적용하지 않는다. 이번 배경·역할은 [초기 흐름](../../../../../docs/game-design/experience/early-game.md)과 [캐릭터](../../../../../docs/game-design/experience/characters.md)가 기준이다.

- 초기 교체 규격: RGBA 투명 PNG, 32×48, Single, 1프레임, 정면, 중심 피벗 (0.5, 0.5). PPU/Point/압축 등 임포트는 위 Unity 원본 지침을 따른다.
- 현재 이동은 코드의 작은 상하 움직임, 작업은 도구 색 변화다. 이번 요청은 정적 이미지 교체다. 방향별 시트·애니메이션 추가는 별도 명세가 필요하다.
- 두 인간은 색뿐 아니라 복장·실루엣으로 구분한다. 주인공은 어두운 자주색 외투와 통제적인 인상, 조수는 밝은 연구복과 실무 도구를 든 인상이다. 인간을 민트 개체와 혼동하지 않도록 한다.
- 초상은 첫 대화 좌측 조수·우측 주인공에 쓰며 해당 캐릭터와 같은 인물로 보여야 한다. 고해상도 초상 변경은 별도 규격 협의 후 리비전으로 기록한다.
- 도구는 손옆에 붙는 작은 유리 배양병, 지면 자재는 묶음의 실루엣이다. 자재별 색은 현재 View가 구분한다. 글자·UI 문구는 그림에 넣지 않는다.
- 각 요청 최초 예정 리비전 r001. 수정 시 해당 요청만 r002 등으로 증가하고 수령/적용/승인 이력을 보존한다.

## 요청과 경로

아래 모든 수령·최종 경로는 예정이다. 기존 Temp_ 파일은 `Assets/Sprites/<종류>/Temp_<파일명>`에 실제 존재한다.

| 요청 ID | asset_id / 파일 | 종류 | 실제 사용처 |
| --- | --- | --- | --- |
| PLAN-047-SPR-001 | Protagonist / Protagonist.png | Character | Temp_Protagonist.prefab의 Body |
| PLAN-047-SPR-002 | Assistant / Assistant.png | Character | Temp_Assistant.prefab의 Body |
| PLAN-047-SPR-003 | ProtagonistPortrait / ProtagonistPortrait.png | Character | FirstMeeting/FirstCultivationGuide SO의 rightPortrait |
| PLAN-047-SPR-004 | AssistantPortrait / AssistantPortrait.png | Character | FirstMeeting/FirstCultivationGuide SO의 leftPortrait |
| PLAN-047-SPR-005 | PortableCultivator / PortableCultivator.png | Character | Temp_Assistant.prefab의 PortableTool |
| PLAN-047-SPR-006 | GroundBundle / GroundBundle.png | Resource | Temp_GroundBundle.prefab의 body |

각 행의 대응 경로 규칙(예정):

- Unity 수령: `Assets/Sprites/Require/PLAN-047/<요청 ID>/r001/<파일>`.
- Unity 최종: `Assets/Sprites/<종류>/<파일>`; 같은 경로의 `Temp_` 파일 참조를 교체한다.
- Art 편집 원본: `C:/Dev/Unity/Art/assets/<characters 또는 resources>/<asset_id>/source/<asset_id>.aseprite`.
- Art 리비전 원본: 같은 에셋의 `revisions/r001/source/<asset_id>.aseprite`.
- Art 출력/제출: 같은 에셋의 `revisions/r001/export/<파일>`와 `revisions/r001/README.md`.
- Art PLAN/실제 리비전/수령본: 아직 없음. 제작·수령 시 각 요청별로 실제 링크를 추가한다.
- 비교·게임 화면·기술 결과·사용자 승인: `docs/plans/evidence/PLAN-047/art/<요청 ID>/r001/README.md` 예정. 현재 임시 화면은 [기능 증거](../../../../../docs/plans/evidence/PLAN-047/README.md)에서 찾는다.

Temp_GuideHighlight는 안내용 색 면의 임시 코드 표현이며 이번 정식 캐릭터 제작 요청에 포함하지 않는다. 정식 강조 UI는 후속 시각 통합에서 결정한다.

## 이력

- 2026-12-02: 첫 배양 기능에 필요한 6개 정적 교체 요청 발행. 수령 0, 정식 적용 0. Temp_ 기술 검증과 정식 사용자 시각 확인을 구분한다.
