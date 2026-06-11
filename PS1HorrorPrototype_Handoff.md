# PS1 Horror Prototype Handoff

## 프로젝트 개요

Unity 6.3 LTS 프로젝트에서 외부 에셋 없이 Primitive 기반의 짧은 1인칭 PS1 스타일 심리 공포 놀이터 프로토타입을 제작 중이다.

핵심 콘셉트는 밤/새벽 느낌의 작은 놀이터에서 플레이어가 미끄럼틀을 반복해서 탈 때마다 환경이 조금씩 이상해지는 구조다. 공포는 귀신 사진, 고퀄리티 괴물, 점프스케어가 아니라 낮은 해상도, 안개, 반복 행동, 공간 변화, 불편한 소리로 만든다.

## 현재 주요 파일

- 씬: `Assets/PS1HorrorPrototype/Scenes/PS1HorrorPrototype.unity`
- 빌더: `Assets/PS1HorrorPrototype/Scripts/Editor/PS1HorrorPrototypeBuilder.cs`
- 렌더: `Assets/PS1HorrorPrototype/Scripts/Rendering/RetroRenderController.cs`
- 셰이더:
  - `Assets/PS1HorrorPrototype/Shaders/PS1VertexJitterUnlit.shader`
  - `Assets/PS1HorrorPrototype/Shaders/LowResComposite.shader`
- 주요 시스템:
  - `FirstPersonController`
  - `SlideController`
  - `SlideEntryTrigger`
  - `HorrorStageManager`
  - `LightingStageController`
  - `AmbientAudioManager`
  - `EnvironmentShiftManager`
  - `RetroRenderController`
  - `InteractionPrompt`

## 구현된 것

- 1인칭 이동/시점 회전
  - WASD 이동
  - 마우스 좌우/상하 회전
  - E 상호작용 시스템은 남아 있지만, 현재 미끄럼틀에는 사용하지 않음

- 미끄럼틀 진입/슬라이딩
  - 미끄럼틀 상단 입구로 방향키를 눌러 걸어 들어가면 `SlideEntryTrigger`가 자동으로 슬라이딩을 시작함
  - `SlideController`는 플레이어 카메라가 원통 내부 중심선을 따라 내려가도록 이동시킴
  - 슬라이딩 종료 후 `Slide Exit Stand Point`로 플레이어를 세우고 다음 공포 단계로 진행함

- 공포 단계 시스템
  - `HorrorStageManager`에서 8단계 관리
  - 미끄럼틀을 탈 때마다 다음 단계로 진행
  - 단계 이벤트는 조명, 안개, 오디오, 환경 이동, 통로 활성화 등 별도 컴포넌트로 분리

- PS1 렌더링 구조
  - 낮은 해상도 RenderTexture 사용
  - Point filtering
  - 픽셀ated 화면
  - vertex snapping/jitter용 Unlit 셰이더
  - 제한된 컬러 팔레트
  - 약한 dithering/scanline
  - 밝은 푸른 안개와 낮은 draw distance 기반 분위기

- 놀이터 구조
  - 초록 경사로
  - 초록 플랫폼
  - 베이지 목재 기둥/난간
  - 붉은 튜브형 미끄럼틀
  - 풀/흙/우드칩 바닥
  - 나무, 벤치, 그네, 가로등, 출구, 마지막 통로

## 최근 사용자 피드백과 반영 내용

### 2026-06-11 최신 반영

사용자 피드백:
- 경사로와 플랫폼 사이에 틈이 있어 떨어진다.
- 경사로와 플랫폼 사이의 나무막대가 길을 막는다.
- 미끄럼틀 목재 색과 땅 색이 너무 비슷하다.
- 미끄럼틀 입구가 반쯤 아래에 있어 잘 안 보인다.
- E를 눌러 타는 방식이 아니라 입구까지 걸어 들어가면 타지게 해야 한다.
- 미끄럼틀 내부를 구현해서 실제 원통 미끄럼틀 안을 슬라이딩하는 화면이 나와야 한다.
- 미끄럼틀이 공중에서 끊겨 보이며 땅까지 이어져야 한다.
- 입구에 네모난 칸/검은 화면이 보이면 안 되고, 바깥에서도 미끄럼틀 내부 곡면이 보여야 한다.
- 미끄럼틀 탑승시간을 늘려야 한다.
- 슬라이딩 이동이 끊겨 보이지 않고 자연스럽게 이어져야 한다.
- 페이즈 전환은 미끄럼틀 종료 시점이 아니라, 튜브 내부에서 바깥이 안 보일 때 일어나야 한다.
- 미끄럼틀을 더 길게 만들고 꺾는 각도를 더 키워, 페이즈 전환 순간에 내부에서 바깥 변화를 인식할 수 없어야 한다.
- 미끄럼틀에서 내릴 때 공중에 한 번 뜨고 착지하는 현상을 없애야 한다.
- 바깥에서 플레이어가 빨간 튜브 미끄럼틀을 통과하지 못하게 해야 한다.
- 페이즈 구조를 새로 시작: 시작 상태는 현재 그대로, 1페이즈는 기존 5페이즈 정도의 어두운 배경/안개, 2페이즈는 거의 캄캄한 실루엣 배경과 손전등 줍기.
- 2페이즈 손전등은 바닥에 떨어져 있고, 다가가면 픽업 UI가 뜨며 Close로 닫을 수 있어야 한다. UI 문구는 나중에 직접 수정 가능해야 한다.
- 손전등 빛은 미끄럼틀 내부에도 적용돼야 한다.

반영 내용:
- `PS1HorrorPrototypeBuilder.cs`
  - `Green Upper Platform`을 뒤쪽으로 확장해서 경사로와 플랫폼 사이의 틈을 제거함.
  - `Back Platform Rail`을 생성하지 않도록 제거해서 경사로-플랫폼 진입부를 막던 가로 나무막대를 없앰.
  - 목재 기본색을 더 진한 갈색 계열로 낮춰 우드칩/땅과 구분되도록 조정함.
  - 기존 캡 달린 실린더식 튜브와 검은 입구 면을 버리고, `CreateTubeBetween`으로 속 빈 원통 메시를 직접 생성하도록 변경함.
  - `Red Slide Entrance Darkness`, `Red Tube Dark Opening` 같은 검은 사각형/검은 캡 오브젝트는 더 이상 생성하지 않음.
  - `Red Tube Mouth Rim`은 입구 테두리로 유지하고, 본체는 `Red Tube Continuous Body` 단일 연속 메시로 생성해 꺾이는 지점의 틈을 제거함.
  - `CreateTubeAlongPath`를 추가해 튜브 경로 포인트의 링 정점을 공유하도록 만들었고, 이전처럼 직선 튜브 세그먼트들이 따로 만나며 구멍이 생기지 않게 함.
  - `tubeBendE`, `tubeBendF`, `tubeBendG`까지 추가해 튜브를 9포인트 S자/스위치백 경로로 확장함.
  - 중간 경로가 오른쪽으로 크게 말렸다가 왼쪽으로 되돌아오도록 해, 페이즈 전환 지점에서 입구/출구 방향 시야가 열리지 않게 조정함.
  - `CreateSmoothPath`를 추가해 연속 튜브 메시 자체도 촘촘한 곡선 포인트로 생성되게 함.
  - `Slide Camera Path 0 Tube Entry`부터 `Slide Camera Path 8 Exit`까지 카메라 중심 경로를 새로 배치함.
  - `Slide Exit Stand Point`를 추가해서 슬라이딩 종료 후 플레이어가 출구 바닥에 서도록 함.
  - `Slide Exit Stand Point`의 y를 `0.06`으로 낮춰 플레이어 발 위치가 출구 바닥에 바로 붙도록 조정함.
  - `CreateTubeBetween`, `CreateTubeAlongPath`에서 생성한 튜브 메시 오브젝트에 `MeshCollider`를 추가해 바깥에서 빨간 튜브를 통과하지 못하게 함.
  - 빌더에서 `SlideController`의 `slideDuration`을 `4.8`, `stageAdvanceProgress`를 `0.48`, `pathSamplesPerSegment`를 `22`로 설정함.
  - `HorrorStageManager` stage를 3개로 재구성함: `0 - 평범한 밤의 놀이터`, `1 - 짙어진 어둠과 안개`, `2 - 손전등`.
  - `BuildFlashlightPickup()` 추가: 2페이즈에서만 켜지는 `Dropped Flashlight Pickup` 오브젝트를 생성함.
  - `BuildFlashlightModal()` 추가: 검은 전체 화면 패널, body/item/close 텍스트, Close 버튼을 생성함. 문구는 `FlashlightPickupModal` 컴포넌트의 `bodyText`, `itemName`, `closeText`에서 수정 가능.
  - 플레이어 카메라에 `FlashlightController`와 Spot Light를 추가하고, 초기 상태는 꺼짐으로 저장함.
  - `ConfigureLighting()`, `ConfigureFog()`, `ConfigureAudio()`, `ConfigureActivation()`을 새 3페이즈 기준으로 정리함.
  - `CreateUnlitMaterial("MAT_PS1_FlashlightGlow")`를 추가해 어둠 속에서도 바닥 손전등 렌즈가 작은 파란 점처럼 보이게 함.

- `SlideController.cs`
  - `IInteractable` 구현과 E 프롬프트 기반 시작 방식을 제거함.
  - `TryStartSlide(GameObject interactor)` / `CanStartSlide(GameObject interactor)` 기반으로 외부 트리거가 슬라이드를 시작하게 변경함.
  - `slideExitPoint` 필드를 추가해 슬라이딩 종료 후 플레이어 위치를 명시적으로 출구 지점에 맞춤.
  - 슬라이딩 중 플레이어 몸 위치가 아니라 카메라 위치가 원통 내부 경로를 따라가도록 카메라 오프셋을 계산해 이동함.
  - 경로 이동을 직선 구간 보간에서 Catmull-Rom 기반 샘플 경로/누적 거리 보간으로 변경해 꺾이는 부분의 이동과 시선 전환을 부드럽게 함.
  - 페이즈 전환을 슬라이드 종료 후가 아니라 `stageAdvanceProgress` 시점에 한 번만 발생하도록 변경함.
  - 슬라이딩 종료 후 `FirstPersonController.ResetVerticalVelocity()`를 호출해 이전 낙하 속도 때문에 출구에서 한 번 뜨거나 떨어지는 느낌을 줄임.

- `SlideEntryTrigger.cs`
  - 새 파일 추가.
  - 입구 트리거에 플레이어가 들어오거나 머무르면 `SlideController.TryStartSlide()`를 호출함.

- `FirstPersonController.cs`
  - `SetViewDirection(Vector3 worldDirection)` 추가.
  - 자동 슬라이딩 중 카메라 pitch와 플레이어 yaw가 경로 방향을 따라가도록 함.
  - `ResetVerticalVelocity()` 추가.

- `FlashlightController.cs`
  - 새 파일 추가.
  - 카메라에 붙어 손전등 Spot Light를 제어하고, PS1 셰이더 전역값 `_PS1FlashlightPosition`, `_PS1FlashlightDirection`, `_PS1FlashlightParams`, `_PS1FlashlightColor`를 매 프레임 갱신함.

- `FlashlightPickup.cs`
  - 새 파일 추가.
  - 2페이즈에서 바닥 손전등에 가까이 가면 자동으로 줍고, 플레이어 손전등을 켜며 모달을 표시함.

- `FlashlightPickupModal.cs`
  - 새 파일 추가.
  - 손전등 안내 UI를 표시하고 Close 버튼/ESC/Enter/E로 닫을 수 있게 함.

- `FogStageController.cs`
  - `sceneDarkness` 값을 추가하고 `_PS1SceneDarkness` 전역 셰이더 값을 페이즈별로 설정함.

- `PS1VertexJitterUnlit.shader`
  - `_PS1SceneDarkness`로 전체 장면을 어둡게 만들고, 손전등 원뿔 안에서는 원래 색을 되살리는 전역 손전등 계산을 추가함.

- `PS1VertexJitterUnlit.shader`
  - `Cull Off`를 추가해 튜브 내부에서도 붉은 원통 표면이 보이게 함.

- 현재 씬과 프리팹
  - `Tools/PS1 Horror Prototype/Build Prototype Scene` 메뉴를 실행해 `Assets/PS1HorrorPrototype/Scenes/PS1HorrorPrototype.unity`와 `PF_Playground_Slide.prefab`에 최신 구조를 반영함.
  - 최종 확인용 스크린샷: `Assets/PS1HorrorPrototype/Screenshots/slide_tube_grounded_final.png`

사용자 피드백:
- 처음 화면이 너무 어둡다.
- 색감 때문에 오브젝트 판별이 어렵다.
- 경사로 경사도를 더 높여야 한다.
- 경사로를 올라갈 때 나무/오브젝트가 앞을 막고 있다.
- 미끄럼틀 목재 기둥이 공중에 떠 보인다.
- 참고 이미지처럼 밝은 푸른 안개, 베이지 목재, 초록 경사로, 붉은 튜브가 분명하게 보여야 한다.

반영 내용:
- `PS1HorrorPrototypeBuilder.cs`
  - 첫 단계 색감 전반을 밝게 조정
  - 풀, 흙, 우드칩, 목재, 초록 플라스틱, 붉은 튜브 재질 색상 상향
  - 안개 색을 밝은 하늘색 계열로 조정
  - 초기 fog density 감소
  - ambient light 증가
  - camera far clip 증가
  - 경사로 각도를 `-38도`로 조정
  - 플레이어 `CharacterController.slopeLimit`을 `72`로 조정
  - 플랫폼 기둥과 경사로 지지대를 땅에 박히도록 높이 수정
  - 경사로/플랫폼/튜브 높이 재정렬
  - 그네는 미끄럼틀에서 떨어진 위치 유지

- `RetroRenderController.cs`
  - `Retro Display Camera` 런타임 생성 추가
  - 기존 원본 카메라가 RenderTexture로만 렌더링되어 Game View에 `No cameras rendering`이 뜨는 문제를 방지
  - dithering, scanline, color steps를 더 밝게 보이도록 완화

- 셰이더
  - `PS1VertexJitterUnlit.shader`
  - `LowResComposite.shader`
  - 색 양자화가 색을 계속 어둡게 깎던 `floor` 방식을 반올림 기반으로 변경
  - PS1 느낌은 유지하되 전체 화면이 과도하게 검어지지 않게 수정

- 씬 직접 수정
  - `PassageStageController` 단계 데이터에서 1-6단계의 경사로 어두운 덮어쓰기 제거
  - 7-8단계에서만 미끄럼틀 아래/입구가 어두워지도록 수정

## 현재 확인된 상태

- 스크립트 문법 검증은 통과했다.
- 2026-06-11 기준 최신 검증:
  - `SlideController.cs`, `SlideEntryTrigger.cs`, `FirstPersonController.cs`, `PS1HorrorPrototypeBuilder.cs` diagnostics 오류 0개
  - Unity Console error 0개
  - Scene validate 결과 문제 0개, missing script 0개, broken prefab 0개
  - `Red Slide Entrance Darkness`와 `Red Tube Dark Opening`은 씬/프리팹에서 제거된 것을 확인함
  - `Red Tube Continuous Body`, `Red Tube Mouth Rim`, `Slide Camera Path 0...8`, `Slide Exit Stand Point`가 씬/프리팹에 생성된 것을 확인함
  - `Slide Exit Stand Point`가 `{x: 1.18, y: 0.06, z: 4.02}`로 반영된 것을 확인함
  - `Red Tube Continuous Body`, `Red Tube Mouth Rim`에 `MeshCollider`가 생성된 것을 확인함
  - 레이캐스트 검증 결과 `Red Tube Continuous Body / MeshCollider`에 물리 판정이 잡히는 것을 확인함
  - `slideDuration: 4.8`, `stageAdvanceProgress: 0.48`, `pathSamplesPerSegment: 22`가 씬/프리팹에 반영된 것을 확인함
  - `HorrorStageManager.StageCount == 3` 확인.
  - Stage 2 적용 시 `Dropped Flashlight Pickup`이 활성화되고, 픽업 후 `FlashlightController`가 켜지며 모달 패널이 활성화되는 것을 확인함.
  - `FlashlightPickupModal`의 `bodyText`, `itemName`, `closeText`가 씬에 serialized 되어 있어 Inspector에서 수정 가능함.
  - `sceneDarkness` 값은 0페이즈 `0`, 1페이즈 `0.46`, 2페이즈 `0.985`로 반영됨.
  - Phase 2 확인용 스크린샷: `Assets/PS1HorrorPrototype/Screenshots/phase2_dark_silhouette_check-1.png`, `Assets/PS1HorrorPrototype/Screenshots/phase2_flashlight_check-1.png`
  - Scene View/positioned screenshot으로 새 튜브가 속 빈 연속 원통 메시로 보이고 꺾이는 지점의 눈에 띄는 틈이 사라진 것을 확인함
  - 확인용 스크린샷: `Assets/PS1HorrorPrototype/Screenshots/slide_tube_continuous_check.png`, `Assets/PS1HorrorPrototype/Screenshots/slide_tube_continuous_side_check.png`
  - 긴 튜브 확인용 스크린샷: `Assets/PS1HorrorPrototype/Screenshots/slide_tube_longer_check.png`, `Assets/PS1HorrorPrototype/Screenshots/slide_tube_longer_side_check.png`
  - 스위치백 튜브 확인용 스크린샷: `Assets/PS1HorrorPrototype/Screenshots/slide_tube_switchback_front_check.png`, `Assets/PS1HorrorPrototype/Screenshots/slide_tube_switchback_side_check.png`, `Assets/PS1HorrorPrototype/Screenshots/slide_tube_switchback_inside_phase_check.png`
- 이전 Unity Play Mode 확인:
  - `Retro Display Camera`가 런타임에 생성됨
  - `No cameras rendering` 문제는 사라짐
  - `Horror stage 1/8` 로그가 정상 출력됨
- 중간 캡처에서 중앙 경사로가 검게 보이는 문제를 확인했고, 원인은 `PassageStageController`가 경사로 재질을 1단계부터 어둡게 덮어쓰는 것이었다.
- 이후 Builder와 씬 데이터를 수정해서 1-6단계는 흰색 곱셈값, 7-8단계만 어둡게 되도록 바꿨다.

주의:
- Play Mode 중 MCP가 `is_changing=true` 상태로 오래 남는 경우가 있어, 자동 슬라이딩 루틴의 전체 실시간 플레이 검증은 사용자 직접 플레이 확인이 가장 정확하다.
- 코드상 흐름은 입구 트리거 진입 -> `TryStartSlide()` -> 카메라가 원통 내부 경로를 따라 이동 -> `Slide Exit Stand Point` 이동 -> `HorrorStageManager.AdvanceStage()` 호출 순서다.
- Unity Editor가 외부 변경 감지/리로드를 요구하면 리로드해야 한다.

## 아직 남은 일

1. Unity Editor에서 Play Mode 직접 재확인
   - 첫 화면이 밝은지 확인
   - 초록 경사로가 검게 죽지 않는지 확인
   - `No cameras rendering` 문구가 없는지 확인

2. 경사로/플랫폼/입구 동선 플레이 테스트
   - 시작 지점에서 경사로까지 이동
   - 경사로를 실제로 올라갈 수 있는지 확인
   - 난간/지지대/나무/덤불/콜라이더가 길을 막지 않는지 확인
   - 플랫폼과 경사로 사이에 틈이 없는지 확인
   - 입구로 걸어 들어갈 때 E 없이 자동 슬라이딩이 시작되는지 확인

3. 미끄럼틀 원통 내부/출구 플레이 테스트
   - 바깥에서 입구를 볼 때 검은 사각형이나 검은 막이 보이지 않고 붉은 내부 곡면이 보이는지 확인
   - 슬라이딩 중 카메라가 실제 원통 내부를 지나가는 느낌인지 확인
   - 원통 내부가 너무 밝거나 너무 어두우면 붉은 재질/조명/셰이더를 추가 조정
   - 출구가 공중에 떠 보이지 않고 땅까지 이어져 보이는지 확인
   - 출구로 나온 뒤 다음 공포 페이즈로 넘어가는지 확인

4. 색감 추가 튜닝
   - 사용자가 준 3번째 참고 이미지처럼 밝은 푸른 안개, 밝은 흙, 분명한 베이지 목재, 선명한 초록/빨강을 기준으로 조정
   - 필요하면 dithering을 더 줄이거나 color steps를 더 올릴 것
   - 첫 단계는 공포보다 시야 확보와 구조 파악이 우선

5. 미끄럼틀 구조 디테일 개선
   - 경사로 시작부가 땅과 자연스럽게 닿는지 확인
   - 플랫폼과 경사로 연결부에 턱이 있으면 완화
   - 튜브 외형이 더 자연스럽게 이어지도록 세그먼트 연결부/림 디테일 추가 가능
   - 현재 `CreateTubeBetween`은 단순 직선 세그먼트들을 이어붙이는 구조라, 더 부드러운 곡선이 필요하면 하나의 연속 튜브 메시로 개선 가능

6. Stage별 연출 재검토
   - 1단계: 밝고 구조가 잘 보이는 기본 놀이터
   - 2-4단계: 조명 깜빡임, 그네 움직임, 소리
   - 5단계: 출구가 안개 속으로 사라짐
   - 6단계: 미끄럼틀 소리 왜곡
   - 7단계: 미끄럼틀 아래 어두운 입구 생성
   - 8단계: 통로 진입, 뒤쪽 발소리, 암전

7. MCP/Unity 상태 복구
   - Unity MCP가 응답하지 않으면 에디터 리로드 또는 MCP 터미널 재시작 필요
   - 이후 `Tools/PS1 Horror Prototype/Build Prototype Scene` 메뉴 실행으로 빌더 기준 씬 재생성 가능

## 새 채팅에서 이어갈 때 첫 요청 추천

다음처럼 말하면 바로 이어가기 쉽다:

`PS1HorrorPrototype_Handoff.md를 읽고 이어서 Unity 씬을 플레이 검증해줘. 특히 경사로-플랫폼 동선, E 없이 입구로 걸어 들어가면 자동 슬라이딩 되는지, 원통 미끄럼틀 내부 화면이 자연스러운지, 출구가 땅까지 이어져 보이는지, 출구 후 다음 공포 페이즈로 넘어가는지 확인하고 고쳐줘.`
