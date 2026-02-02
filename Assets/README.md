# Unity 실루엣 시스템 - 3가지 방법 비교 테스트 패키지

## 📦 패키지 내용

### 📁 Scripts/ (6개)
- `SilhouetteMethodA_Shader.cs` - 방법 A: Shader 기반 (머티리얼 교체)
- `SilhouetteMethodB_LOD.cs` - 방법 B: LOD 기반
- `SilhouetteMethodC_Hybrid.cs` - 방법 C: Hybrid (LOD + Shader)
- `SilhouetteComparisonManager.cs` - 비교 테스트 매니저
- `SilhouetteTestSpawner.cs` - 테스트 오브젝트 생성기
- `SimpleCameraController.cs` - 카메라 컨트롤러

### 📁 Shaders/ (1개)
- `SilhouetteShader.shader` - 실루엣 셰이더

### 📁 Documentation/ (3개)
- `UNITY6_SETUP_GUIDE.md` - 완전 설정 가이드
- `METHOD_COMPARISON.md` - 방법 비교 분석
- `INPUT_SYSTEM_FIX.md` - Input System 문제 해결

---

## 🚀 빠른 시작

### 1. Unity 프로젝트 준비
- Unity 6000.1.4f1 사용 권장
- 3D 프로젝트 생성

### 2. 패키지 임포트
```
SilhouetteSystem/
├── Scripts/ → Assets/Scripts/
├── Shaders/ → Assets/Shaders/
└── Documentation/ → 읽어보기
```

### 3. Input System 설정
```
Edit > Project Settings > Player
> Active Input Handling = "Both"
> Unity 재시작
```

### 4. 상세 가이드 확인
`Documentation/UNITY6_SETUP_GUIDE.md` 파일을 열어서 단계별로 따라하세요!

---

## 🎮 사용 방법

### 키보드 조작
- **1** - Method A 보기
- **2** - Method B 보기
- **3** - Method C 보기
- **4** - 모두 보기 (비교)
- **U** - 설정 업데이트
- **WASD** - 카메라 이동
- **마우스** - 카메라 회전

---

## 🎯 핵심 기능

✅ 5청크(500m) 이내: 완전히 보임
✅ 5~7청크: 검은 실루엣 (거리에 따라 명암 변화)
✅ 7청크 이상: 안보임
✅ 실시간 밸런싱 조절 가능
✅ 세 가지 방법 동시 비교 테스트

---

## 📚 문서

자세한 내용은 `Documentation/` 폴더의 문서를 참고하세요:

1. **UNITY6_SETUP_GUIDE.md** - 처음 시작하는 분
2. **METHOD_COMPARISON.md** - 방법 비교 및 선택 가이드
3. **INPUT_SYSTEM_FIX.md** - 문제 발생 시

---

## 🏆 추천

**Method C (Hybrid)** 를 추천합니다!
- 최고의 품질
- 실시간 명암 조절
- 모든 요구사항 완벽 구현

하지만 세 가지 모두 테스트해보고 결정하세요! 😊

---

## 💡 도움이 필요하신가요?

1. `Documentation/UNITY6_SETUP_GUIDE.md` 확인
2. `Documentation/INPUT_SYSTEM_FIX.md` 확인
3. Console 로그 확인

---

## 📝 버전

- Version: 1.0
- Unity: 6000.1.4f1
- Date: 2026-01-30

---

즐거운 개발 되세요! 🎮✨
