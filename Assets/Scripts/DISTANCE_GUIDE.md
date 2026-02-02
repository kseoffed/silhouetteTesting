# 실루엣 거리 조절 완전 가이드

## 🎯 현재 상황 이해

**당신의 현재 설정:**
```
28 유닛 이내: 원본 색상 보임 ✅
28~57 유닛: 검정 실루엣 보임 ✅
57 유닛 이상: 안보임 ✅
```

**원하는 설정:**
```
500 유닛 이내: 원본 색상
500~700 유닛: 검정 실루엣
700 유닛 이상: 안보임
```

---

## 📊 거리 단위 이해

Unity에서 거리는 **픽셀이 아니라** "Unity Units" 입니다:
- `Vector3.Distance()`는 월드 공간 거리를 반환
- 1 Unity Unit ≈ 1미터 (관례)
- 화면 픽셀과는 무관

**예시:**
```csharp
Vector3 a = new Vector3(0, 0, 0);
Vector3 b = new Vector3(100, 0, 0);
float distance = Vector3.Distance(a, b); // 100 (유닛)
```

---

## ✅ 방법별 거리 조절

### 방법 1: Method A (Shader 기반) 사용 시

#### 단계 1: 생성된 오브젝트 선택
Hierarchy에서 `MethodA_Object_0` 같은 오브젝트 선택

#### 단계 2: Inspector에서 값 변경
```
SilhouetteMethodA_Shader 컴포넌트:

Visible Distance: 500
Silhouette Distance: 700
Min Alpha: 0.1
Max Alpha: 0.8
```

#### 단계 3: 모든 오브젝트에 적용
```csharp
// 스크립트로 일괄 변경
var objects = FindObjectsOfType<SilhouetteMethodA_Shader>();
foreach (var obj in objects)
{
    obj.visibleDistance = 500f;
    obj.silhouetteDistance = 700f;
}
```

---

### 방법 2: Method B/C (LOD 기반) 사용 시

**⚠️ 중요:** LOD는 거리가 아니라 **화면 크기 비율**로 작동합니다!

#### 문제:
LODGroup은 `screenRelativeTransitionHeight` 값을 사용:
- 0.6 = 화면의 60%를 차지할 때 전환
- 거리와 직접적인 관계 없음

#### 해결책 A: 거리 기반 LOD로 강제 변환

**DistanceBasedLOD.cs 사용:**

1. Method B/C 오브젝트 선택
2. Add Component > DistanceBasedLOD
3. 설정:
   ```
   Visible Distance: 500
   Silhouette Distance: 700
   Cull Distance: 1000
   ```

이 스크립트가 거리를 체크해서 강제로 LOD 레벨을 설정합니다.

#### 해결책 B: ComparisonManager 사용

1. TestManager 오브젝트 선택
2. SilhouetteComparisonManager 컴포넌트
3. 설정:
   ```
   Visible Distance: 500
   Silhouette Distance: 700
   ```
4. Play 모드에서 `U` 키 누르기 (설정 업데이트)

---

## 🔧 완전 새로 설정하기

### 단계 1: 기존 오브젝트 삭제
```
Hierarchy에서:
- MethodA_Group
- MethodB_Group  
- MethodC_Group
모두 삭제
```

### 단계 2: 새 그룹 생성
```
빈 GameObject 3개 생성:
- MethodA_Group (Position: 0, 0, 0)
- MethodB_Group (Position: 0, 0, 0)
- MethodC_Group (Position: 0, 0, 0)
```

### 단계 3: Spawner 추가 및 설정

**MethodA_Group:**
```
Add Component > SilhouetteTestSpawner

Settings:
- Prefab: Cube
- Object Count: 20
- Spawn Radius: 1000
- Min Distance: 100
- Spawn Method: MethodA
- Silhouette Material: SilhouetteMaterial (드래그)

우클릭 > Spawn Objects
```

생성 후 **하나 선택해서 확인:**
```
Inspector > SilhouetteMethodA_Shader:
- Visible Distance: 500 ← 이 값 확인!
- Silhouette Distance: 700 ← 이 값 확인!
```

만약 다른 값이면 → Spawner 코드 확인 필요

### 단계 4: 카메라 위치 조정
```
Main Camera:
Position: (0, 50, 0)

또는 원하는 위치
```

### 단계 5: 테스트
```
Play 모드:
1. WASD로 이동
2. 오브젝트에 가까워지기
3. 500 유닛 이내: 색상 보임
4. 500~700 유닛: 검정 실루엣
5. 700 유닛 이상: 안보임
```

---

## 🐛 여전히 28/57로 작동한다면?

### 디버그 방법

#### 1. 실제 설정값 확인
```csharp
// 오브젝트 선택 후 Console에서 확인
var component = GetComponent<SilhouetteMethodA_Shader>();
Debug.Log($"Visible: {component.visibleDistance}");
Debug.Log($"Silhouette: {component.silhouetteDistance}");
```

예상 출력:
```
Visible: 500
Silhouette: 700
```

실제 출력이 28/57이면 → Spawner가 잘못된 값 설정

#### 2. Spawner 코드 확인

`SilhouetteTestSpawner.cs` 열기:

**SetupMethodA 함수 찾기:**
```csharp
void SetupMethodA(GameObject obj)
{
    var component = obj.AddComponent<SilhouetteMethodA_Shader>();
    
    component.visibleDistance = 500f;  // ← 이 값이 맞나요?
    component.silhouetteDistance = 700f; // ← 이 값이 맞나요?
    component.silhouetteMaterial = silhouetteMaterial;
    component.minAlpha = 0.1f;
    component.maxAlpha = 0.8f;
}
```

만약 다른 값이면 수정하고 재생성!

#### 3. 수동 테스트

**완전 새로 시작:**
```
1. GameObject > 3D Object > Cube
2. Position: (0, 0, 600) ← 600 유닛 거리
3. Add Component > SilhouetteMethodA_Shader
4. 설정:
   - Visible Distance: 500
   - Silhouette Distance: 700
   - Silhouette Material: SilhouetteMaterial
5. Play 모드
6. 카메라를 (0, 50, 0)에 위치
```

이제 Cube가 검정 실루엣으로 보여야 합니다!

---

## 📐 거리 계산 공식

Unity에서 실제 거리 계산:

```csharp
// 카메라 위치
Vector3 cameraPos = Camera.main.transform.position;

// 오브젝트 위치
Vector3 objectPos = transform.position;

// 거리 계산
float distance = Vector3.Distance(cameraPos, objectPos);

Debug.Log($"Distance: {distance} units");
```

**예시:**
```
Camera: (0, 50, 0)
Object: (0, 0, 600)

Distance = sqrt((0-0)² + (50-0)² + (0-600)²)
         = sqrt(0 + 2500 + 360000)
         = sqrt(362500)
         = 602.08 units
```

---

## 🎮 실시간 거리 모니터링

화면에 거리를 실시간으로 표시하려면:

```csharp
void OnGUI()
{
    if (Camera.main == null) return;
    
    float distance = Vector3.Distance(
        transform.position, 
        Camera.main.transform.position
    );
    
    GUIStyle style = new GUIStyle();
    style.fontSize = 20;
    style.normal.textColor = Color.white;
    
    GUI.Label(new Rect(10, 10, 300, 50), 
        $"Distance: {distance:F1} units", 
        style);
}
```

이걸 아무 스크립트에나 추가하면 됩니다!

---

## 🔍 28과 57이 나오는 이유 추측

### 가능성 1: LOD 화면 비율 계산
```
LOD의 screenRelativeHeight 0.6과 0.3이
실제 거리로 변환되면서 28, 57이 나올 수 있음
```

### 가능성 2: 카메라 FOV 영향
```
카메라 FOV가 크면 같은 화면 크기여도
더 가까운 거리에서 전환됨
```

### 가능성 3: 오브젝트 크기
```
오브젝트가 기본 Cube(1x1x1)면
화면 비율 계산이 달라질 수 있음
```

### 해결: Method A 사용 권장!
```
Method A는 순수 거리 기반이라
LOD의 화면 크기 계산 영향 없음
```

---

## ✅ 최종 체크리스트

거리 500/700으로 설정하려면:

- [ ] Method A 사용 중
- [ ] Spawner에서 500/700 설정 확인
- [ ] 생성된 오브젝트 Inspector에서 500/700 확인
- [ ] SimpleSilhouetteTest로 직접 테스트
- [ ] Console에 거리 로그 확인
- [ ] Scene 뷰에서 Gizmo 확인 (초록/노랑/빨강 원)

---

## 💡 간단 요약

**거리 조절 3단계:**

1. **오브젝트 선택**
2. **Inspector > Visible Distance/Silhouette Distance 변경**
3. **끝!**

500과 700으로 설정했는데도 28/57로 작동한다면:
→ LOD 기반 방법(B/C) 사용 중일 가능성
→ Method A로 변경 또는 DistanceBasedLOD 추가

---

이제 500/700으로 완벽하게 작동할 거예요! 🎉
