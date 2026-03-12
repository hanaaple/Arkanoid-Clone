# 알카노이드 클론

![alt text](Images/Thumbnail.png)

## 개요
- Unity 6000.3.6f1
- 물리 직접 구현 (CCD 충돌 처리)

## 실행 방법
- Title Scene이 있지만, 무시하고 InGame Scene으로 실행해도 됩니다.

## 조작 방법
- Baus 조작 - Left/Right Arrow
- Laser Fire - Space Bar
- Fire Catched Ball - Space Bar

## 아이템 및 효과
### Laser
![alt text](<Images/Laser Item.png>)

![alt text](<Images/Laser Item Baus.png>)

- 획득 후 버튼을 누르면 바우스가 레이저를 2발씩 발사. (실제 적용은 1개 투사체 판정)
- Baus의 색상이 어두워진다. (어셋이 없어 색상으로 변경) 

### Enlarge
![alt text](<Images/Enlarge Item.png>)

![alt text](<Images/Enlarge Item Baus.png>)

- 바우스의 길이가 1.5배로 늘어난다.

### Catch
![alt text](<Images/Catch Item.png>)

- 에너지 볼이 바우스에 튕겨 나가지 않고 달라붙는 상태가 된다.
- Space Bar를 누름으로써 에너지 볼을 발사할 수 있다.

### Player
![alt text](image.png)

- 바우스 1개 추가.

### Disruption
![alt text](<Images/Disruption Item.png>)

![alt text](<Images/Disruption Item Effect.png>)

- 에너지 볼이 3개로 늘어나며 3개의 공 중에서 2개를 손실해도 죽진 않는다. 
- 또한 에너지 볼이 2개 이상 있는 상태에선 아이템이 나오지 않는다.

### Slow
![alt text](<Images/Slow Item.png>)

- 에너지 볼의 속도가 현저하게 느려진다.
<br/><br/>

# 주요 구현 포인트
## Overlap 시스템 구현 (Core System)
### Overlap Manager
- 등록된 Sensor에 대해 매 `FixedUpdate()` Overlap을 검사하여 `IOverlapListener`를 보유하면 Event를 Dispatch하는 Manager
- CCD(연속 충돌 검사)는 하지 않으며 Overlap 검사만을 진행한다.

### Sensor Component
- Collider 혹은 자체적인 Shape로 타 Collider를 Cast를 통해 감지하는 Component
- 활성화 시 자동으로 Overlap Manager에 등록된다.

### Movement Component
- GameObject의 움직임을 담당하는 Component
- 터널링과 같은 문제를 해결하기 위해 Sweeping 기반 CCD를 진행한다.
- 충돌 발생 시 대상이 ICollisionSurface를 상속하면 반사가 이뤄진다.
- 충돌 시 `OnCollision` Event를 발생시킨다.

## InGame 시스템 구현
InGame은 실제 플레이가 이루어지는 핵심 로직 영역으로,
게임 상태 관리, 스테이지 진행, 오브젝트 상호작용을 중심으로 구성되어 있습니다.

### GameManager
InGame의 전반적인 흐름과 상태 전환을 책임지는 진입점 역할을 합니다.

#### 주요 역할

- UI 업데이트 (점수, 라이프, 하이스코어)
- 게임 상태 전환 처리
- InGameContext 이벤트 구독 및 반영

### StageManager
InGameContext의 상태를 실제 Scene 오브젝트로 반영하는 역할을 수행합니다.

#### 주요 역할
- `InGameContext`의 상태에 따라 실제 스테이지 (Scene)에 상태를 Update합니다.
- 스테이지 오브젝트 관리

### InGameContext (게임 상태 컨텍스트)

`InGameContext`는 게임의 현재 상태와 수치 정보를 단일 객체로 관리하는 클래스입니다.

#### 관리 항목
- 게임 상태 (`InGameState`)
- 점수 / 라이프
- 공(Ball) 개수 (Visible / Activated)
- 공 속도 (기본 속도 포함)
- 아이템 스폰 수
- 남은 벽돌 수
- 현재 스테이지

#### 특징
- **이벤트 기반 구조**
  - 점수, 라이프, 볼 속도, 상태 변경 시 이벤트 발생
- Manager / Object / UI가 **직접 참조 없이 상태 변화에 반응**
- 각 Object는 Bind된 InGameContext를 통해 Manager와 직접적인 접근 없이 게임 로직이 구현됩니다.