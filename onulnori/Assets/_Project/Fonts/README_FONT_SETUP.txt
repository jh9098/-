이 스타터는 TextMeshPro 기반입니다.

기본 스캐폴더는 다음 순서로 TMP 한글 폰트를 처리합니다.
1. 프로젝트 안에 이미 존재하는 TMP_FontAsset 탐색
2. 없으면 Windows OS 폰트(맑은 고딕, 나눔고딕 등)로 자동 생성 시도
3. 그래도 실패하면 TMP 기본 폰트 사용

가장 안정적인 방법:
- 집 PC에서 사용할 한글 폰트(ttf/otf)를 직접 프로젝트에 넣고
- TMP Font Asset Creator로 별도 SDF 에셋 생성
- 이후 Tools > OnulNori > Rebind Preferred TMP Font 실행
