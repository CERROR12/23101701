# 23101701
---
## 피드백
### 11.25
- 기획 내용 AI와 함께 대화하면서 정리해서 Readme.md에 저장
- 표적을 컨트롤해 난이도 조절하는 것은 뒤로 미루고 우선 고정 표적에 사격해 점수를 얻는 기본 로직부터 구현
- Antigravity에 유니티 프로젝트 전달하고 기본 토큰 최대한 활용해서 진행 추천
- --------------------------------------------------------------------------------------------------------------
# 🎯 VR 사격 훈련장 (VR Shooting Range)

- **개발 환경:** Unity 6 (6000.x) / XR Interaction Toolkit / Universal Render Pipeline (URP)
- **개발자:** [가상현실학과 / 23101701 / 장준혁]

---

## 1. 프로젝트 기획 의도 및 목표
VR 환경에서 실제 총기를 파지하고 조준·격발하는 몰입형 사격 훈련장을 구현하는 것을 목표로 합니다. 단순 표적 사격을 넘어 **부위별 피격 판정(헤드샷/바디샷)**과 **3단계 난이도 시스템**, 그리고 **클리어 타임 기록 경쟁 요소**를 결합해 반복 플레이의 재미와 사격 정밀도 훈련 효과를 높였습니다.

---

## 2. 핵심 구현 기능

### ① VR 총기 파지 및 격발 시스템 (`SimpleShoot.cs`, `XR Grab Interactable`)
- **직관적인 무기 상호작용:** `XR Grab Interactable`과 커스텀 `AttachPoint`를 적용해 컨트롤러로 권총 손잡이를 자연스럽게 파지할 수 있습니다.
- **현실감 있는 격발 연출:** 트리거 입력 시 총기 슬라이드 반동 애니메이션, 총구 화염(`MuzzleFlash`), 탄피 배출(`CasingRelease`) 및 물리 기반 탄환 발사가 연동됩니다.

### ② 부위별 히트박스 및 체력 시스템 (`Hitbox.cs`, `EnemyTarget.cs`, `Bullet.cs`)
- **계층형 뼈대(Armature) 콜라이더 분리:** 적 캐릭터(`Basic_Bandit`)의 `Head` 뼈대(Sphere Collider)와 `Spine` 뼈대(Capsule Collider)의 충돌 영역을 분리해 판정 정확도를 확보했습니다.
- **차등 데미지 적용:** 총 체력 2칸 기준으로 **헤드샷(2배율) 시 1발 즉사**, **몸통(1배율) 피격 시 2발 처치**로 구현했습니다.

### ③ 3단계 난이도 및 순차 스폰 매니저 (`ShootingRangeManager.cs`)
- **순차 리스폰 로직:** 한 번에 1명의 적이 생성되며, 처치 시 쓰러짐 연출 후 다음 적이 지정된 줄의 무작위 위치에서 스폰됩니다(총 10명 처치 시 종료).
- **난이도별 차별화:**
  - **쉬움(Easy):** 앞쪽 3개 라인 내 무작위 고정 위치 생성
  - **보통(Normal):** 앞쪽 3개 라인 생성 + 좌우 왕복 이동
  - **어려움(Hard):** 원거리 뒤쪽 2개 라인 생성 + 좌우 왕복 이동

### ④ 실시간 타이머 및 최단 기록 영구 저장 (`World Space UI`, `PlayerPrefs`)
- 사격대 전면에 `World Space Canvas`를 배치해 플레이어가 시선을 돌리지 않고 현재 경과 시간(`TIME`)과 난이도별 최단 기록(`BEST`)을 실시간으로 확인할 수 있습니다.
- 난이도 버튼 클릭 시 타이머가 `0.00s`로 즉시 초기화되며, 10명 처치 완료 시 기존 기록을 경신하면 `PlayerPrefs`를 통해 로컬에 영구 저장됩니다.

---

## 3. 스크립트 구조 요약
| 스크립트명 | 부착 대상 | 주요 역할 |
| :--- | :--- | :--- |
| `ShootingRangeManager.cs` | 매니저 오브젝트 | 난이도 선택, 적 순차 스폰, 킬 카운트, 타이머 및 `PlayerPrefs` 최고 기록 관리 |
| `EnemyTarget.cs` | 적군 프리팹 루트 | 체력 관리, 로컬 기준 좌우 왕복 이동(`Mathf.PingPong`), 사망 연출 및 매니저 보고 |
| `Hitbox.cs` | 적군 `Head` / `Spine` 뼈대 | 부위별 데미지 배율(머리 2배, 몸통 1배) 계산 후 상위 `EnemyTarget`에 전달 |
| `SimpleShoot.cs` | 권총 프리팹 | VR 파지 상태(`isSelected`) 확인, 격발 애니메이션 및 탄환/탄피 생성 |
| `Bullet.cs` | 탄환 프리팹 | `OnTriggerEnter` 기반 `Hitbox` 충돌 감지 및 데미지 전달 |

---

## 4. 개발 과정에서의 트러블슈팅 (AI 협업 기록)
1. **Input System 충돌 해결:** 에셋 내장 `SimpleShoot.cs`의 구버전 `UnityEngine.Input` 호출 오류를 VR 환경에 맞춰 `New Input System` 및 `XR Grab Interactable` 상태 체크 구조로 리팩토링했습니다.
2. **히트박스 중복 판정 개선:** 몸통 `Sphere Collider`가 턱밑까지 덮어 헤드샷을 가로채던 문제를 몸통 전용 `Capsule Collider` 축소 및 머리 `Sphere Collider` 위치 보정으로 해결했습니다.
3.  플레이 영상 링크 https://drive.google.com/file/d/1F9O9QmYUhV3cqkgqUTGvZxxkBUl0zxkc/view?usp=sharing
4.  ai 대화 링크 https://share.gemini.google/TDkea3TzwWfj

