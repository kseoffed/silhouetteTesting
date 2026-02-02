# Unity 6000.1.4f1 실루엣 시스템 완전 설정 가이드

## 🎯 목표
세 가지 실루엣 구현 방법을 비교 테스트할 수 있는 환경 구축
- **Method A**: Shader 기반 (머티리얼 교체)
- **Method B**: LOD 기반
- **Method C**: Hybrid (LOD + Shader 알파 조정)

---

## 📦 1단계: 새 프로젝트 생성

### 1.1 Unity Hub에서 새 프로젝트 생성
```
Template: 3D (URP) 또는 3D Core
Project Name: SilhouetteTest
Unity Version: 6000.1.4f1
```

### 1.2 프로젝트 생성 후 대기
- 초기 패키지 설치 완료 대기
- Console에 에러가 없는지 확인

---

## 📁 2단계: 파일 임포트

### 2.1 폴더 구조 생성
```
Assets/
├── Shaders/
├── Scripts/
│   ├── Methods/
│   └── Managers/
├── Materials/
├── Prefabs/
└── Scenes/
```

### 2.2 파일 배치
다운로드한 파일들을 다음과 같이 배치:

**Shaders 폴더:**
- `SilhouetteShader.shader`

**Scripts/Methods 폴더:**
- `SilhouetteMethodA_Shader.cs`
- `SilhouetteMethodB_LOD.cs`
- `SilhouetteMethodC_Hybrid.cs`

**Scripts/Managers 폴더:**
- `SilhouetteComparisonManager.cs`
- `SilhouetteTestSpawner.cs`
- `SimpleCameraController.cs`

### 2.3 스크립트 컴파일 대기
- Unity가 자동으로 스크립트 컴파일
- Console에 에러가 없는지 확인

---

## 🎨 3단계: 머티리얼 생성

### 3.1 실루엣 머티리얼 생성
1. **Materials 폴더에서 우클릭**
2. **Create > Material**
3. **이름: "SilhouetteMaterial"**
4. **Inspector에서:**
   - Shader: `Custom/SilhouetteShader` 선택
   - Silhouette Color: (0.1, 0.1, 0.1) - 어두운 회색
   - Alpha: 0.5

### 3.2 테스트용 오브젝트 머티리얼
1. **Create > Material**
2. **이름: "TestObjectMaterial"**
3. **원하는 색상 설정 (예: 빨강, 파랑 등)**

---

## 🔧 4단계: Input System 설정

### 중요! 이 단계를 반드시 해야 합니다!

1. **Edit > Project Settings** 열기
2. **Player** 탭 선택
3. **Other Settings** 섹션 펼치기
4. **Active Input Handling** 찾기
5. **"Both"** 선택
6. **Unity 재시작** (Apply 클릭)

> ⚠️ 이 단계를 건너뛰면 Input 에러가 발생합니다!

---

## 🎬 5단계: 씬 설정

### 5.1 기본 씬 설정
1. **새 씬 생성**
   - File > New Scene
   - "SilhouetteTestScene" 이름으로 저장

2. **Main Camera 설정**
   - Position: (0, 50, -100)
   - Rotation: (0, 0, 0)
   - Far Clipping Plane: **2000** (중요!)

3. **Directional Light**
   - 기본 설정 유지
   - Intensity: 1

### 5.2 카메라 컨트롤러 추가
1. **Main Camera 선택**
2. **Add Component > SimpleCameraController**
3. **설정 확인:**
   - Move Speed: 50
   - Fast Speed: 150
   - Look Speed: 2

### 5.3 지형 추가 (선택사항)
1. **GameObject > 3D Object > Plane**
2. **Scale: (100, 1, 100)**
3. **Position: (0, 0, 0)**

---

## 🎯 6단계: 테스트 시스템 구성

### 6.1 Test Manager 생성
1. **빈 GameObject 생성** (이름: "TestManager")
2. **Add Component > SilhouetteComparisonManager**
3. **설정:**
   - Visible Distance: 500
   - Silhouette Distance: 700
   - Silhouette Color: (0.1, 0.1, 0.1, 1)
   - Min Alpha: 0.1
   - Max Alpha: 0.8

### 6.2 테스트 그룹 생성
각 방법을 위한 빈 GameObject 3개 생성:

**Method A 그룹:**
1. 빈 GameObject 생성 (이름: "MethodA_Group")
2. Position: (0, 0, 0)
3. TestManager의 "Method A Group"에 할당

**Method B 그룹:**
1. 빈 GameObject 생성 (이름: "MethodB_Group")
2. Position: (0, 0, 0)
3. TestManager의 "Method B Group"에 할당

**Method C 그룹:**
1. 빈 GameObject 생성 (이름: "MethodC_Group")
2. Position: (0, 0, 0)
3. TestManager의 "Method C Group"에 할당

---

## 🎲 7단계: 테스트 오브젝트 생성

### 7.1 테스트 프리팹 만들기

**Option A: 간단한 Cube 사용**
1. **GameObject > 3D Object > Cube**
2. **머티리얼 적용** (TestObjectMaterial)
3. **Prefabs 폴더로 드래그** (이름: "TestCube")
4. **Hierarchy에서 삭제**

**Option B: 더 복잡한 오브젝트**
1. **여러 개의 Primitive 조합**
2. **부모 GameObject로 그룹화**
3. **Prefab으로 저장**

### 7.2 각 그룹에 Spawner 추가

**Method A Spawner:**
1. **MethodA_Group 선택**
2. **Add Component > SilhouetteTestSpawner**
3. **설정:**
   - Prefab: TestCube (드래그)
   - Object Count: 30
   - Spawn Radius: 1000
   - Min Distance: 100
   - Spawn Method: **MethodA**
   - Silhouette Material: SilhouetteMaterial (드래그)
4. **Inspector에서 우클릭 > Spawn Objects**

**Method B Spawner:**
1. **MethodB_Group 선택**
2. **Add Component > SilhouetteTestSpawner**
3. **설정:** (위와 동일하되 Spawn Method: **MethodB**)
4. **Spawn Objects 실행**

**Method C Spawner:**
1. **MethodC_Group 선택**
2. **Add Component > SilhouetteTestSpawner**
3. **설정:** (위와 동일하되 Spawn Method: **MethodC**)
4. **Spawn Objects 실행**

---

## 🎮 8단계: 텔레포트 포인트 설정 (선택사항)

### 8.1 텔레포트 지점 생성
각 거리에 빈 GameObject 배치:

1. **Near Point** (이름: "TP_Near")
   - Position: (0, 50, -300)

2. **Visible Boundary** (이름: "TP_Visible")
   - Position: (0, 50, -500)

3. **Silhouette Start** (이름: "TP_SilhouetteStart")
   - Position: (0, 50, -700)

4. **Far Point** (이름: "TP_Far")
   - Position: (0, 50, -900)

### 8.2 카메라에 할당
1. **Main Camera 선택**
2. **SimpleCameraController 컴포넌트**
3. **Teleport Points 배열 크기: 4**
4. **각 포인트 드래그하여 할당**

---

## 🎨 9단계: UI 설정 (선택사항)

### 9.1 Canvas 생성
1. **GameObject > UI > Canvas**
2. **Canvas Scaler:**
   - UI Scale Mode: Scale With Screen Size
   - Reference Resolution: 1920 x 1080

### 9.2 텍스트 추가

**Method Text:**
1. **Canvas 우클릭 > UI > Text - TextMeshPro** (또는 Legacy Text)
2. **이름: "MethodText"**
3. **RectTransform:**
   - Anchor: Top Left
   - Position: (200, -50, 0)
4. **Text 설정:**
   - Font Size: 18
   - Color: White

**FPS Text:**
1. **UI > Text - TextMeshPro**
2. **이름: "FPSText"**
3. **Anchor: Top Right**
4. **Position: (-100, -30, 0)**

**Info Text:**
1. **UI > Text - TextMeshPro**
2. **이름: "InfoText"**
3. **Anchor: Bottom Left**
4. **Position: (200, 100, 0)**

### 9.3 TestManager에 UI 연결
1. **TestManager 선택**
2. **SilhouetteComparisonManager 컴포넌트**
3. **UI 필드에 각 Text 오브젝트 드래그**

---

## ✅ 10단계: 테스트 실행

### 10.1 Play 모드 진입
1. **Play 버튼 클릭**
2. **에러 확인** (Console)

### 10.2 기본 테스트
1. **카메라 이동** (WASD, 마우스)
2. **방법 전환:**
   - `1` - Method A
   - `2` - Method B
   - `3` - Method C
   - `4` - All (비교)

3. **텔레포트:**
   - `T` - 다음 지점
   - `F1~F4` - 특정 지점

### 10.3 확인 사항
- [ ] 5청크 이내: 오브젝트 완전히 보임
- [ ] 5~7청크: 검은 실루엣으로 변함
- [ ] 실루엣이 가까울수록 진해짐
- [ ] 7청크 이상: 안보임
- [ ] FPS 표시 정상
- [ ] 방법 전환 작동

---

## 🎮 조작법

### 카메라 이동
- **W/A/S/D** - 전후좌우 이동
- **마우스** - 카메라 회전
- **Shift** - 빠른 이동
- **Ctrl** - 느린 이동
- **E/Q** - 상승/하강
- **ESC** - 커서 잠금 해제

### 테스트 제어
- **1** - Method A만 표시
- **2** - Method B만 표시
- **3** - Method C만 표시
- **4** - 모두 표시 (비교)
- **U** - 설정 업데이트
- **T** - 다음 텔레포트 지점
- **F1~F12** - 특정 텔레포트 지점

---

## 🔍 11단계: 비교 테스트 방법

### 성능 비교
1. **각 방법으로 전환하며 FPS 기록**
2. **오브젝트 수를 증가시키며 테스트**
3. **Profiler 열기** (Window > Analysis > Profiler)
4. **CPU/GPU 사용량 비교**

### 시각적 품질 비교
1. **4번 키로 모든 방법 동시 표시**
2. **천천히 이동하며 전환 확인**
3. **실루엣 품질 비교**
4. **팝핑 현상 확인**

### 조정 테스트
1. **TestManager 선택**
2. **Inspector에서 값 변경:**
   - Visible Distance
   - Silhouette Distance
   - Min/Max Alpha
   - Silhouette Color
3. **U 키 눌러 즉시 적용**
4. **결과 확인**

---

## 🐛 문제 해결

### Input 에러 발생
```
Edit > Project Settings > Player > Active Input Handling > "Both"
Unity 재시작
```

### 실루엣이 안보임
- SilhouetteMaterial이 제대로 할당되었는지 확인
- Shader가 "Custom/SilhouetteShader"인지 확인
- Alpha 값이 0이 아닌지 확인

### LOD가 작동 안함
- Camera Far Clipping Plane을 2000 이상으로 설정
- LOD Group이 제대로 구성되었는지 확인
- Spawner에서 "Setup LOD" 재실행

### 오브젝트가 너무 많아서 느림
- Object Count 줄이기 (30 → 10)
- Update Interval 늘리기
- Disable When Too Far 활성화

### 전환이 갑작스러움
- Use Smooth Transition 활성화 (Method A)
- Use Cross Fade 활성화 (Method B, C)
- Transition Duration 증가

---

## 📊 벤치마크 가이드

### 테스트 시나리오

**시나리오 1: 고정 카메라**
```
1. 카메라를 (0, 50, 0)에 고정
2. 각 방법별로 Play
3. 5분간 FPS 기록
4. 평균 FPS 계산
```

**시나리오 2: 이동 테스트**
```
1. 카메라를 300m에서 900m까지 이동
2. 실루엣 전환 품질 관찰
3. 끊김 현상 체크
```

**시나리오 3: 스트레스 테스트**
```
1. Object Count를 점진적으로 증가
   - 30, 50, 100, 200, 500
2. FPS가 30 이하로 떨어지는 지점 기록
3. 각 방법 비교
```

---

## 💡 최적화 팁

### Method A 최적화
- Update Interval 증가 (0.1 → 0.2초)
- Disable When Too Far 활성화
- Smooth Transition 비활성화 (성능 우선 시)

### Method B 최적화
- Cross Fade 비활성화
- LOD Bias 조정 (Quality Settings)
- 실루엣 메시를 Low-poly로 교체

### Method C 최적화
- Update Interval 증가
- Cross Fade 비활성화
- MaterialPropertyBlock 재사용

---

## 🎓 다음 단계

### 추가 개선 사항
1. **Occlusion Culling** 설정
2. **GPU Instancing** 활성화
3. **Custom Shader Graph** 생성
4. **Dithering 효과** 추가
5. **안개(Fog) 통합**

### 프로덕션 준비
1. 최적의 방법 선택
2. 설정값 밸런싱
3. 다양한 오브젝트 타입 테스트
4. 모바일 빌드 테스트
5. 프로파일링 및 최적화

---

## 📝 체크리스트

프로젝트 설정 완료 체크:
- [ ] Unity 6000.1.4f1 설치
- [ ] 새 프로젝트 생성
- [ ] 모든 스크립트 임포트
- [ ] 셰이더 임포트
- [ ] Input System 설정 (Both)
- [ ] 머티리얼 생성
- [ ] 씬 구성
- [ ] 테스트 그룹 생성
- [ ] Spawner 설정
- [ ] 오브젝트 생성
- [ ] Play 모드 테스트
- [ ] 세 가지 방법 모두 작동 확인

---

## 🎉 완료!

이제 세 가지 실루엣 방법을 완벽하게 비교 테스트할 수 있습니다!

질문이나 문제가 있으면 Console 로그를 확인하세요.
