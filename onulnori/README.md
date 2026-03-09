# 오늘놀이 Unity 6 + TextMeshPro MVP Starter

이 스타터는 **Unity 6.3 LTS (6000.3.10f1)** 기준으로 설계한 **프로젝트 파일 세트**입니다.
바로 열리는 완성 프로젝트가 아니라, **새로 만든 Unity 6.3 2D Mobile 프로젝트에 복사해서 쓰는 구조**입니다.

## 권장 사용 순서
1. Unity Hub에서 **Unity 6.3 LTS**로 새 **2D Mobile** 프로젝트를 만듭니다.
2. 이 zip 압축을 풀고, 내부 파일을 새 프로젝트 루트에 덮어씁니다.
3. Unity에서 프로젝트를 열고 스크립트 컴파일이 끝날 때까지 기다립니다.
4. 메뉴에서 **Tools > OnulNori > Scaffold MVP Scenes (Unity 6 + TMP)** 를 실행합니다.
5. 메뉴에서 **Tools > OnulNori > Add Scenes To Build Settings** 를 실행합니다.
6. `SplashScene` 을 열고 Play 하면 온보딩 → 메인 → 동물 소리 맞추기 흐름을 확인할 수 있습니다.

## 포함 범위
- Unity 6용 구조
- TextMeshPro 기반 UI 생성기
- Splash / Onboarding / Main / Play 씬 자동 생성기
- 부모 홈 / 놀이 / 리포트 / 가이드 / 프로필 최소 구조
- 동물 소리 맞추기 4문제 루프
- 부모 종료 게이트
- 로컬 JSON 저장
- 추천 문구 / 기본 리포트 / 가이드 샘플 데이터

## 주의
- `.meta` 파일은 새 Unity 프로젝트 안에서 최초 임포트 시 자동 생성됩니다.
- 한글 표시를 위해 Editor 메뉴 스캐폴더가 **맑은 고딕/나눔고딕 계열 OS 폰트로 TMP 폰트 에셋을 자동 생성**하려고 시도합니다.
- 실제 루루 원화, 실제 동물 소리, 브랜드 폰트는 별도 교체 전제입니다.
- 제공된 동물 소리는 **플레이 루프 확인용 placeholder tone** 입니다.
