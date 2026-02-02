# Input System 에러 해결 가이드

## 🐛 발생한 에러

```
InvalidOperationException: You are trying to read Input using the UnityEngine.Input class, 
but you have switched active Input handling to Input System package in Player Settings.
```

## 💡 원인

Unity 프로젝트에서 **새로운 Input System**을 사용 중인데, 스크립트는 **구 Input System (Input Manager)**을 사용하고 있어서 충돌이 발생했습니다.

## ✅ 해결 방법 (3가지 중 선택)

### 방법 1: Input Handling을 "Both"로 변경 (추천 ⭐)

이 방법이 가장 간단하고 안전합니다!

1. **Edit > Project Settings** 메뉴 열기
2. **Player** 탭 선택
3. **Other Settings** 섹션 펼치기
4. **Active Input Handling** 찾기
5. **"Both"**로 변경
6. Unity 재시작

**장점:**
- 구 Input System과 새 Input System 둘 다 사용 가능
- 기존 코드 수정 없이 바로 작동
- 호환성 최고

**단점:**
- 약간의 성능 오버헤드 (거의 무시할 수준)

---

### 방법 2: Input Manager (Old)로 변경

구 Input System만 사용하는 방법입니다.

1. **Edit > Project Settings > Player**
2. **Active Input Handling**을 **"Input Manager (Old)"**로 변경
3. Unity 재시작

**장점:**
- 스크립트 수정 불필요
- 성능 최적

**단점:**
- 새 Input System 기능 사용 불가
- 미래 Unity 버전에서 deprecated 될 수 있음

---

### 방법 3: 새 Input System으로 코드 마이그레이션

새 Input System을 계속 사용하고 싶다면 이 방법을 선택하세요.

#### 필요한 작업:

1. **Input System 패키지 설치 확인**
   - Window > Package Manager
   - Input System 패키지 설치

2. **Input Actions 에셋 생성**
   - Project 창에서 우클릭
   - Create > Input Actions
   - 이름: "PlayerInput"

3. **새 Input System용 스크립트 사용**
   - 아래의 새 스크립트들로 교체

---

## 🔧 수정된 스크립트

### DistanceRenderTestManager.cs
이미 수정되어 try-catch로 에러를 핸들링하도록 되어 있습니다.

### TestCameraController.cs  
이미 수정되어 Input System 사용 가능 여부를 체크합니다.

### 추가 정보
스크립트에 `inputSystemAvailable` 체크가 추가되어:
- Input System이 사용 가능하면 정상 작동
- 사용 불가능하면 화면에 경고 메시지 표시

---

## 📋 단계별 해결 체크리스트

- [ ] Unity 버전 확인 (2019.3 이상 권장)
- [ ] Edit > Project Settings > Player 열기
- [ ] Active Input Handling 확인
- [ ] "Both" 또는 "Input Manager (Old)"로 변경
- [ ] Unity 재시작
- [ ] 스크립트 재컴파일 확인
- [ ] 플레이 모드에서 테스트

---

## 🆘 여전히 작동하지 않는 경우

### 체크사항:

1. **Unity 재시작했나요?**
   - Input Handling 변경 후 반드시 재시작 필요

2. **콘솔에 컴파일 에러가 있나요?**
   - 모든 스크립트 에러를 먼저 해결

3. **Input Manager 설정 확인**
   - Edit > Project Settings > Input Manager
   - "Horizontal", "Vertical" 축이 존재하는지 확인

4. **카메라에 스크립트가 제대로 붙어있나요?**
   - Main Camera에 TestCameraController 컴포넌트 확인

---

## 🎮 새 Input System 완전 마이그레이션 (선택사항)

새 Input System의 장점을 완전히 활용하고 싶다면:

### 1. Input Actions 설정

```
Actions:
├── Player
│   ├── Move (Value: Vector2)
│   ├── Look (Value: Vector2)
│   ├── Jump (Button)
│   ├── FastMove (Button)
│   └── SlowMove (Button)
└── UI
    ├── SwitchToLOD (Button)
    ├── SwitchToShader (Button)
    └── SwitchToBoth (Button)
```

### 2. 바인딩 설정

**Move:**
- WASD (Keyboard)
- Left Stick (Gamepad)

**Look:**
- Mouse Delta (Mouse)
- Right Stick (Gamepad)

### 3. 스크립트 수정

새 Input System용 스크립트가 필요하면 말씀해주세요! 
완전히 새로 작성해드릴 수 있습니다.

---

## ⚡ 빠른 해결 (1분 안에)

**가장 빠른 방법:**

1. `Edit > Project Settings > Player`
2. `Active Input Handling` → `Both`
3. Unity 재시작
4. 끝!

이렇게 하면 모든 스크립트가 바로 작동합니다! ✅
