# PS1 Horror Prototype

Unity primitive만으로 만든 짧은 1인칭 심리 공포 프로토타입 베이스입니다. 목표는 고퀄리티 괴물/사진 점프스케어가 아니라, 낮은 해상도, 짙은 안개, 제한된 시야, 반복되는 미끄럼틀 행동, 미묘하게 변하는 공간으로 불편함을 만드는 것입니다.

## 빠른 시작

1. Unity에서 프로젝트를 엽니다.
2. 메뉴에서 `Tools > PS1 Horror Prototype > Build Prototype Scene`을 실행합니다.
3. 생성된 씬은 `Assets/PS1HorrorPrototype/Scenes/PS1HorrorPrototype.unity`에 저장됩니다.
4. Play를 누르고 WASD/마우스로 이동, 미끄럼틀을 바라본 뒤 `E`로 탑니다.

## 씬 구성 계획

- `Player`: CharacterController 기반 1인칭 플레이어
- `PS1 Camera`: 낮은 해상도 RenderTexture 출력, 카메라 노이즈
- `Prototype Environment`: 미끄럼틀, 벤치, 나무, 가로등, 출구, 그네, 통로
- `Stage System`: 공포 단계와 단계 이벤트 컴포넌트
- `Audio`: 절차적으로 만든 임시 바람, 저음, 웃음, 발소리, 금속 미끄럼 소리
- `Prototype UI`: 상호작용 프롬프트와 암전 엔딩

## 생성되는 프리팹

- `PF_Player_FirstPerson.prefab`
- `PF_Playground_Slide.prefab`
- `PF_Bench.prefab`
- `PF_Swing.prefab`
- `PF_DarkPassage.prefab`
- `PF_ExitGate.prefab`

프리팹은 임시 primitive 기반입니다. 나중에 모델을 교체할 때는 루트 오브젝트와 컴포넌트 참조만 유지하면 코드 수정 없이 바꿀 수 있습니다.

## 핵심 스크립트

- `FirstPersonController`: WASD 이동과 마우스 시점 회전
- `InteractionPrompt`: 카메라 Raycast로 `IInteractable` 대상 감지, `E` 입력 처리
- `SlideController`: 미끄럼틀 자동 이동과 단계 증가 호출
- `HorrorStageManager`: 현재 공포 단계와 이벤트 목록 관리
- `LightingStageController`: 단계별 조명, 꺼짐, 깜빡임
- `AmbientAudioManager`: 단계별 바람/저음/웃음/발소리
- `EnvironmentShiftManager`: 벤치, 나무, 출구 같은 오브젝트의 미묘한 위치 변화
- `RetroRenderController`: 저해상도 RenderTexture와 pixelated 출력
- `RetroMaterialController`: 단계가 올라갈수록 vertex snapping과 색 제한 강화
- `FogStageController`: 안개와 낮은 draw distance
- `PassageStageController`: 마지막 통로 생성과 미끄럼틀 아래 어둠 강화
- `EndingTunnelController`: 통로 진입 후 발소리와 암전 엔딩

## 단계 구조

`HorrorStageManager`의 `stages` 리스트에서 단계 추가/삭제가 가능합니다. 각 단계는 실행할 이벤트 컴포넌트 목록만 가집니다. 실제 연출 수치는 각 이벤트 컴포넌트의 리스트에서 바꿉니다.

1. 평범한 밤의 놀이터
2. 가로등 깜빡임, 바람 소리 증가
3. 멀리서 아이 웃음, 그네가 혼자 움직임
4. 벤치와 나무 위치가 미묘하게 바뀜
5. 출구가 안개/어둠으로 가려짐
6. 미끄럼틀 소리 왜곡
7. 미끄럼틀 아래 어두운 입구 생성
8. 지하 통로 진입, 뒤쪽 발소리, 암전 엔딩

## PS1 스타일 구현 방식

- 카메라는 `320x180` RenderTexture에 렌더링합니다.
- RenderTexture는 `FilterMode.Point`로 확대됩니다.
- `Low Res Composite` 셰이더가 약한 dithering, 색 단계 제한, 아주 약한 scanline을 적용합니다.
- `PS1 Vertex Jitter Unlit` 셰이더가 월드 좌표 vertex snapping을 적용합니다.
- 모든 임시 환경물은 큐브 중심의 낮은 폴리곤 primitive로 구성됩니다.
- 조명은 어둡고 거칠게 유지하며 그림자는 기본적으로 쓰지 않습니다.
- `FogStageController`가 단계별 fog density와 camera far clip을 줄여 낮은 draw distance를 만듭니다.

## 수정 팁

- 단계 연출을 추가하려면 `HorrorStageEventBase`를 상속한 컴포넌트를 새로 만들고, `HorrorStageManager`의 해당 단계 `events`에 넣습니다.
- 특정 오브젝트 이름 검색에 의존하지 않습니다. Inspector 참조를 연결하는 방식입니다.
- 실제 모델로 교체할 때는 프리팹 루트와 collider/renderer/audio 참조만 유지하세요.
- 텍스처를 추가할 경우 `Assets/PS1HorrorPrototype/Textures` 폴더에 넣으면 자동으로 point filtering이 적용됩니다.
- 공포 이미지는 사용하지 않았고, 멀리 있는 검은 실루엣도 primitive 박스로만 처리했습니다.
