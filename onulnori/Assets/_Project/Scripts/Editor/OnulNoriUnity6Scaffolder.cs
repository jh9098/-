#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using OnulNori.Core;
using OnulNori.UI.Main;
using OnulNori.UI.Play;
using TMPro;
using TMPro.EditorUtilities;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace OnulNori.EditorTools
{
    public static class OnulNoriUnity6Scaffolder
    {
        private const string Root = "Assets/_Project";
        private const string ScenesPath = "Assets/_Project/Scenes";
        private const string GeneratedFontPath = "Assets/_Project/Fonts/Generated/OnulNoriKorean SDF.asset";
        private static TMP_FontAsset _preferredFont;

        [MenuItem("Tools/OnulNori/Scaffold MVP Scenes (Unity 6 + TMP)")]
        public static void ScaffoldScenes()
        {
            EnsureFolders();
            ImportTmpEssentialsIfPossible();
            EnsureLuluSpriteImport();
            EnsurePreferredTmpFont();

            CreateSplashScene();
            CreateOnboardingScene();
            CreateMainScene();
            CreatePlayScene();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("오늘놀이", "Unity 6 + TMP 기준 MVP 씬 스캐폴딩이 완료되었습니다.", "확인");
        }

        [MenuItem("Tools/OnulNori/Add Scenes To Build Settings")]
        public static void AddScenesToBuildSettings()
        {
            var scenePaths = SceneIds.All.Select(x => $"{ScenesPath}/{x}.unity").ToList();
            var existing = EditorBuildSettings.scenes.ToList();
            foreach (var path in scenePaths)
            {
                if (existing.All(x => x.path != path))
                {
                    existing.Add(new EditorBuildSettingsScene(path, true));
                }
            }
            EditorBuildSettings.scenes = existing.ToArray();
            EditorUtility.DisplayDialog("오늘놀이", "Build Settings에 씬이 반영되었습니다.", "확인");
        }

        [MenuItem("Tools/OnulNori/Rebind Preferred TMP Font")]
        public static void RebindPreferredFontMenu()
        {
            EnsurePreferredTmpFont();
            EditorUtility.DisplayDialog("오늘놀이", _preferredFont != null ? "기본 TMP 폰트를 다시 연결했습니다." : "TMP 폰트를 찾지 못했습니다.", "확인");
        }

        [MenuItem("Tools/OnulNori/Reset Local Save Data")]
        public static void ResetLocalSaveData()
        {
            if (EditorUtility.DisplayDialog("오늘놀이", "로컬 저장 데이터를 리셋할까요?", "리셋", "취소"))
            {
                OnulNori.Services.LocalSaveManager.ResetAll();
                Debug.Log("[OnulNori] Local save data reset.");
            }
        }

        private static void EnsureFolders()
        {
            EnsureFolder("Assets", "_Project");
            EnsureFolder(Root, "Fonts");
            EnsureFolder($"{Root}/Fonts", "Generated");
            EnsureFolder(Root, "Scenes");
        }

        private static void EnsureFolder(string parent, string child)
        {
            var path = $"{parent}/{child}";
            if (!AssetDatabase.IsValidFolder(path))
            {
                AssetDatabase.CreateFolder(parent, child);
            }
        }

        private static void ImportTmpEssentialsIfPossible()
        {
            try
            {
                var importerType = Type.GetType("TMPro.EditorUtilities.TMP_PackageResourceImporter, Unity.TextMeshPro.Editor");
                if (importerType == null)
                {
                    return;
                }

                var importMethod = importerType.GetMethod("ImportProjectResources", BindingFlags.Public | BindingFlags.Static);
                importMethod?.Invoke(null, null);
            }
            catch
            {
                // ignore
            }
        }

        private static void EnsureLuluSpriteImport()
        {
            const string assetPath = "Assets/_Project/Art/Characters/Lulu/lulu_placeholder.png";
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            if (importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.SaveAndReimport();
            }
        }

        private static void EnsurePreferredTmpFont()
        {
            _preferredFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(GeneratedFontPath);
            if (_preferredFont == null)
            {
                _preferredFont = AssetDatabase.FindAssets("t:TMP_FontAsset")
                    .Select(AssetDatabase.GUIDToAssetPath)
                    .Select(AssetDatabase.LoadAssetAtPath<TMP_FontAsset>)
                    .FirstOrDefault(x => x != null && x.name.Contains("OnulNoriKorean"));
            }

            if (_preferredFont == null)
            {
                string[] candidates =
                {
                    "Malgun Gothic",
                    "맑은 고딕",
                    "NanumGothic",
                    "나눔고딕",
                    "Arial Unicode MS"
                };

                foreach (var name in candidates)
                {
                    try
                    {
                        var osFont = Font.CreateDynamicFontFromOSFont(name, 48);
                        if (osFont == null)
                        {
                            continue;
                        }

                        _preferredFont = TMP_FontAsset.CreateFontAsset(osFont);
                        AssetDatabase.CreateAsset(_preferredFont, GeneratedFontPath);
                        break;
                    }
                    catch
                    {
                        // ignore and continue
                    }
                }
            }

            if (_preferredFont == null && TMP_Settings.instance != null)
            {
                _preferredFont = TMP_Settings.instance.defaultFontAsset;
            }

            if (_preferredFont != null && TMP_Settings.instance != null)
            {
                TMP_Settings.instance.defaultFontAsset = _preferredFont;
                EditorUtility.SetDirty(TMP_Settings.instance);
            }
        }

        private static void CreateSplashScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateEventSystem();
            var canvas = CreateCanvas();
            var bg = CreateFullStretchPanel("Background", canvas.transform, OnulNori.Core.AppPalette.Background);

            var layout = bg.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(80, 80, 220, 220);
            layout.spacing = 28;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandHeight = false;

            CreateSpriteImage(bg.transform, "Lulu", 280, 280);
            CreateText(bg.transform, "Title", "오늘놀이", 70, FontStyles.Bold, TextAlignmentOptions.Center);
            CreateText(bg.transform, "Subtitle", "부모가 먼저 고르고, 아이가 즐겁게 하고, 부모가 다시 확인하는 생활형 놀이 앱", 28, FontStyles.Normal, TextAlignmentOptions.Center);
            var loading = CreateText(bg.transform, "Loading", "오늘 놀이를 준비하고 있어요...", 26, FontStyles.Normal, TextAlignmentOptions.Center);

            var controller = bg.AddComponent<SplashController>();
            SetField(controller, "loadingText", loading);
            CreateBootstrapIfMissing();
            SaveScene(scene, SceneIds.Splash);
        }

        private static void CreateOnboardingScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateEventSystem();
            var canvas = CreateCanvas();
            var bg = CreateFullStretchPanel("Background", canvas.transform, OnulNori.Core.AppPalette.Background);

            var wrapper = CreateCenteredPanel(bg.transform, "Card", new Vector2(920, 1080), OnulNori.Core.AppPalette.Surface);
            var layout = wrapper.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(56, 56, 56, 56);
            layout.spacing = 22;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandHeight = false;

            CreateText(wrapper, "Title", "오늘놀이 시작하기", 54, FontStyles.Bold, TextAlignmentOptions.Center);
            CreateText(wrapper, "Body", "아이 기본 정보를 가볍게 입력하면, 오늘 할 놀이 추천을 더 쉽게 보여드릴 수 있어요.", 28, FontStyles.Normal, TextAlignmentOptions.Center);

            var childName = CreateTmpInput(wrapper, "ChildNameInput", "아이 이름(생략 가능)", 110);
            var monthsLabel = CreateText(wrapper, "MonthsLabel", "아이 개월수", 28, FontStyles.Bold, TextAlignmentOptions.Left);
            monthsLabel.margin = new Vector4(0, 16, 0, 0);

            var monthsRow = CreateHorizontalGroup(wrapper, "MonthsRow", 16);
            var minus = CreateButton(monthsRow.transform, "MinusButton", "-", OnulNori.Core.AppPalette.SurfaceSoft, 110, 140);
            var monthsInput = CreateTmpInput(monthsRow.transform, "MonthsInput", "29", 110);
            var plus = CreateButton(monthsRow.transform, "PlusButton", "+", OnulNori.Core.AppPalette.SurfaceSoft, 110, 140);
            var helper = CreateText(wrapper, "Helper", "", 24, FontStyles.Normal, TextAlignmentOptions.Left);
            helper.color = OnulNori.Core.AppPalette.TextSecondary;
            var start = CreateButton(wrapper, "StartButton", "시작하기", OnulNori.Core.AppPalette.Primary, 120);

            var controller = bg.AddComponent<OnboardingController>();
            SetField(controller, "childNameInput", childName);
            SetField(controller, "monthsInput", monthsInput);
            SetField(controller, "minusButton", minus);
            SetField(controller, "plusButton", plus);
            SetField(controller, "startButton", start);
            SetField(controller, "helperText", helper);
            CreateBootstrapIfMissing();
            SaveScene(scene, SceneIds.Onboarding);
        }

        private static void CreateMainScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateEventSystem();
            var canvas = CreateCanvas();
            var bg = CreateFullStretchPanel("Background", canvas.transform, OnulNori.Core.AppPalette.Background);

            var safe = new GameObject("SafeArea", typeof(RectTransform));
            safe.transform.SetParent(bg.transform, false);
            Stretch(safe.GetComponent<RectTransform>(), 0, 0, 0, 0);

            var topBar = new GameObject("TopBar", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            topBar.transform.SetParent(safe.transform, false);
            var topRect = topBar.GetComponent<RectTransform>();
            topRect.anchorMin = new Vector2(0, 1);
            topRect.anchorMax = new Vector2(1, 1);
            topRect.pivot = new Vector2(0.5f, 1f);
            topRect.sizeDelta = new Vector2(0, 170);
            topRect.anchoredPosition = Vector2.zero;
            topBar.GetComponent<Image>().color = OnulNori.Core.AppPalette.Surface;
            var topLayout = topBar.GetComponent<HorizontalLayoutGroup>();
            topLayout.padding = new RectOffset(36, 36, 30, 24);
            topLayout.spacing = 18;
            topLayout.childControlWidth = false;
            topLayout.childControlHeight = true;
            topLayout.childForceExpandWidth = false;

            var title = CreateText(topBar.transform, "Title", "오늘놀이", 52, FontStyles.Bold, TextAlignmentOptions.Left);
            title.GetComponent<LayoutElement>().flexibleWidth = 1;
            var profileButton = CreateButton(topBar.transform, "ProfileButton", "프로필", OnulNori.Core.AppPalette.SurfaceSoft, 92, 200);

            var contentRoot = new GameObject("ContentRoot", typeof(RectTransform));
            contentRoot.transform.SetParent(safe.transform, false);
            var contentRect = contentRoot.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 0);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.offsetMin = new Vector2(24, 164);
            contentRect.offsetMax = new Vector2(-24, -152);

            var homePanel = CreateScrollableSection(contentRoot.transform, "HomePanel");
            var playPanel = CreateScrollableSection(contentRoot.transform, "PlayPanel");
            var reportPanel = CreateScrollableSection(contentRoot.transform, "ReportPanel");
            var guidePanel = CreateScrollableSection(contentRoot.transform, "GuidePanel");
            playPanel.SetActive(false);
            reportPanel.SetActive(false);
            guidePanel.SetActive(false);

            var bottomTabs = new GameObject("BottomTabs", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup));
            bottomTabs.transform.SetParent(safe.transform, false);
            var bottomRect = bottomTabs.GetComponent<RectTransform>();
            bottomRect.anchorMin = new Vector2(0, 0);
            bottomRect.anchorMax = new Vector2(1, 0);
            bottomRect.pivot = new Vector2(0.5f, 0f);
            bottomRect.sizeDelta = new Vector2(0, 136);
            bottomRect.anchoredPosition = Vector2.zero;
            bottomTabs.GetComponent<Image>().color = OnulNori.Core.AppPalette.Surface;
            var bottomLayout = bottomTabs.GetComponent<HorizontalLayoutGroup>();
            bottomLayout.padding = new RectOffset(24, 24, 18, 18);
            bottomLayout.spacing = 12;
            bottomLayout.childControlWidth = true;
            bottomLayout.childControlHeight = true;
            bottomLayout.childForceExpandWidth = true;

            var homeTab = CreateButton(bottomTabs.transform, "HomeTab", "홈", OnulNori.Core.AppPalette.SurfaceSoft, 100);
            var playTab = CreateButton(bottomTabs.transform, "PlayTab", "놀이", OnulNori.Core.AppPalette.SurfaceSoft, 100);
            var reportTab = CreateButton(bottomTabs.transform, "ReportTab", "리포트", OnulNori.Core.AppPalette.SurfaceSoft, 100);
            var guideTab = CreateButton(bottomTabs.transform, "GuideTab", "가이드", OnulNori.Core.AppPalette.SurfaceSoft, 100);

            var profilePopup = CreateOverlayPopup(contentRoot.transform, "ProfilePopup");
            var profileCard = CreateCenteredPanel(profilePopup.transform, "PopupCard", new Vector2(860, 820), OnulNori.Core.AppPalette.Surface);
            var profileLayout = profileCard.gameObject.AddComponent<VerticalLayoutGroup>();
            profileLayout.padding = new RectOffset(48, 48, 48, 48);
            profileLayout.spacing = 18;
            profileLayout.childControlWidth = true;
            profileLayout.childForceExpandHeight = false;
            var profileTitle = CreateText(profileCard, "Title", "프로필/설정", 42, FontStyles.Bold, TextAlignmentOptions.Center);
            var profileNameInput = CreateTmpInput(profileCard, "ProfileNameInput", "아이 이름", 100);
            var monthsTitle = CreateText(profileCard, "MonthsTitle", "개월수", 26, FontStyles.Bold, TextAlignmentOptions.Left);
            var profileMonthsRow = CreateHorizontalGroup(profileCard, "MonthsRow", 16);
            var profileMinus = CreateButton(profileMonthsRow.transform, "Minus", "-", OnulNori.Core.AppPalette.SurfaceSoft, 100, 130);
            var profileMonthsText = CreateText(profileMonthsRow.transform, "MonthsText", "29개월", 30, FontStyles.Bold, TextAlignmentOptions.Center);
            profileMonthsText.GetComponent<LayoutElement>().preferredHeight = 100;
            profileMonthsText.GetComponent<LayoutElement>().flexibleWidth = 1;
            var profilePlus = CreateButton(profileMonthsRow.transform, "Plus", "+", OnulNori.Core.AppPalette.SurfaceSoft, 100, 130);
            var profileButtons = CreateHorizontalGroup(profileCard, "Buttons", 16);
            var profileSave = CreateButton(profileButtons.transform, "Save", "저장", OnulNori.Core.AppPalette.Primary, 100);
            var profileClose = CreateButton(profileButtons.transform, "Close", "닫기", OnulNori.Core.AppPalette.SurfaceSoft, 100);
            profilePopup.SetActive(false);

            var homeRefs = BuildHomePanel(homePanel.transform);
            var gameListRefs = BuildPlayListPanel(playPanel.transform);
            var reportRefs = BuildReportPanel(reportPanel.transform);
            var guideRefs = BuildGuidePanel(guidePanel.transform);

            var rootController = bg.AddComponent<MainSceneRootController>();
            SetField(rootController, "homePanel", homePanel);
            SetField(rootController, "playPanel", playPanel);
            SetField(rootController, "reportPanel", reportPanel);
            SetField(rootController, "guidePanel", guidePanel);
            SetField(rootController, "homeTabButton", homeTab);
            SetField(rootController, "playTabButton", playTab);
            SetField(rootController, "reportTabButton", reportTab);
            SetField(rootController, "guideTabButton", guideTab);
            SetField(rootController, "profileButton", profileButton);

            var homeController = bg.AddComponent<HomeController>();
            SetField(homeController, "childInfoText", homeRefs.childInfoText);
            SetField(homeController, "headlineText", homeRefs.headlineText);
            SetField(homeController, "sublineText", homeRefs.sublineText);
            SetField(homeController, "recentReactionText", homeRefs.recentReactionText);
            SetField(homeController, "parentTipText", homeRefs.parentTipText);
            SetField(homeController, "primaryRecommendationButton", homeRefs.primaryButton);
            SetField(homeController, "secondaryRecommendationButton", homeRefs.secondaryButton);
            SetField(homeController, "recentReactionButton", homeRefs.recentReactionButton);
            SetField(homeController, "parentTipButton", homeRefs.parentTipButton);

            var gameListController = bg.AddComponent<GameListController>();
            SetField(gameListController, "categoryRoot", gameListRefs.categoryRoot);
            SetField(gameListController, "listRoot", gameListRefs.listRoot);
            SetField(gameListController, "replayRoot", gameListRefs.replayRoot);
            SetField(gameListController, "detailPopup", gameListRefs.detailPopup);
            SetField(gameListController, "detailTitleText", gameListRefs.detailTitleText);
            SetField(gameListController, "detailDescriptionText", gameListRefs.detailDescriptionText);
            SetField(gameListController, "detailMetaText", gameListRefs.detailMetaText);
            SetField(gameListController, "detailStartButton", gameListRefs.detailStartButton);
            SetField(gameListController, "detailCloseButton", gameListRefs.detailCloseButton);

            var reportController = bg.AddComponent<ReportController>();
            SetField(reportController, "recentReactionText", reportRefs.recentReactionText);
            SetField(reportController, "frequentPlayText", reportRefs.frequentPlayText);
            SetField(reportController, "recommendedNextText", reportRefs.recommendedNextText);
            SetField(reportController, "noteText", reportRefs.noteText);

            var guideController = bg.AddComponent<GuideController>();
            SetField(guideController, "introText", guideRefs.introText);
            SetField(guideController, "guideListRoot", guideRefs.guideListRoot);

            var profileController = bg.AddComponent<ProfileController>();
            SetField(profileController, "popupRoot", profilePopup);
            SetField(profileController, "childNameInput", profileNameInput);
            SetField(profileController, "monthsText", profileMonthsText);
            SetField(profileController, "minusButton", profileMinus);
            SetField(profileController, "plusButton", profilePlus);
            SetField(profileController, "saveButton", profileSave);
            SetField(profileController, "closeButton", profileClose);

            SetField(rootController, "homeController", homeController);
            SetField(rootController, "gameListController", gameListController);
            SetField(rootController, "reportController", reportController);
            SetField(rootController, "guideController", guideController);
            SetField(rootController, "profileController", profileController);

            CreateBootstrapIfMissing();
            SaveScene(scene, SceneIds.Main);
        }

        private static void CreatePlayScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateEventSystem();
            var canvas = CreateCanvas();
            var bg = CreateFullStretchPanel("Background", canvas.transform, OnulNori.Core.AppPalette.Background);

            var hiddenGate = new GameObject("HiddenParentGate", typeof(RectTransform), typeof(Image), typeof(ParentGateController));
            hiddenGate.transform.SetParent(bg.transform, false);
            var gateRect = hiddenGate.GetComponent<RectTransform>();
            gateRect.anchorMin = new Vector2(0, 1);
            gateRect.anchorMax = new Vector2(1, 1);
            gateRect.pivot = new Vector2(0.5f, 1f);
            gateRect.sizeDelta = new Vector2(0, 140);
            gateRect.anchoredPosition = Vector2.zero;
            hiddenGate.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.02f);

            var startPanel = CreateFullStretchPanel("StartPanel", bg.transform, Color.clear);
            var startCard = CreateCenteredPanel(startPanel.transform, "Card", new Vector2(940, 1280), OnulNori.Core.AppPalette.Surface);
            var startLayout = startCard.gameObject.AddComponent<VerticalLayoutGroup>();
            startLayout.padding = new RectOffset(56, 56, 70, 56);
            startLayout.spacing = 28;
            startLayout.childAlignment = TextAnchor.UpperCenter;
            startLayout.childControlWidth = true;
            startLayout.childForceExpandHeight = false;
            CreateSpriteImage(startCard, "Lulu", 320, 320);
            var startTitle = CreateText(startCard, "Title", "동물 소리 맞추기", 56, FontStyles.Bold, TextAlignmentOptions.Center);
            var startBody = CreateText(startCard, "Body", "루루와 함께 동물 소리를 듣고 같은 친구를 골라보세요.", 30, FontStyles.Normal, TextAlignmentOptions.Center);
            var startButton = CreateButton(startCard, "StartButton", "시작하기", OnulNori.Core.AppPalette.Primary, 120);

            var questionPanel = CreateFullStretchPanel("QuestionPanel", bg.transform, Color.clear);
            questionPanel.SetActive(false);
            var qWrapper = CreateCenteredPanel(questionPanel.transform, "QuestionCard", new Vector2(980, 1440), OnulNori.Core.AppPalette.Surface);
            var qLayout = qWrapper.gameObject.AddComponent<VerticalLayoutGroup>();
            qLayout.padding = new RectOffset(48, 48, 48, 48);
            qLayout.spacing = 24;
            qLayout.childControlWidth = true;
            qLayout.childForceExpandHeight = false;
            var progress = CreateText(qWrapper, "Progress", "1/4", 28, FontStyles.Bold, TextAlignmentOptions.Center);
            var prompt = CreateText(qWrapper, "Prompt", "어떤 동물 소리일까요?", 44, FontStyles.Bold, TextAlignmentOptions.Center);
            var replayButton = CreateButton(qWrapper, "ReplayButton", "다시 듣기", OnulNori.Core.AppPalette.Accent, 96);
            var optionRoot = new GameObject("OptionRoot", typeof(RectTransform), typeof(VerticalLayoutGroup));
            optionRoot.transform.SetParent(qWrapper, false);
            var optLayout = optionRoot.GetComponent<VerticalLayoutGroup>();
            optLayout.spacing = 18;
            optLayout.childControlWidth = true;
            optLayout.childControlHeight = true;
            optLayout.childForceExpandHeight = false;
            var cards = new List<QuestionCardController>();
            for (int i = 0; i < 3; i++)
            {
                var button = CreateButton(optionRoot.transform, $"Option_{i+1}", $"선택지 {i+1}", OnulNori.Core.AppPalette.SurfaceSoft, 170);
                var card = button.gameObject.AddComponent<QuestionCardController>();
                SetField(card, "button", button);
                SetField(card, "background", button.GetComponent<Image>());
                SetField(card, "label", button.GetComponentInChildren<TextMeshProUGUI>());
                cards.Add(card);
            }
            var helper = CreateText(qWrapper, "Helper", "소리를 다시 들어보고 동물을 골라주세요.", 24, FontStyles.Normal, TextAlignmentOptions.Center);
            helper.color = OnulNori.Core.AppPalette.TextSecondary;
            CreateSpriteImage(qWrapper, "LuluMini", 180, 180);

            var feedbackPanel = CreateOverlayPopup(bg.transform, "FeedbackPanel");
            var feedbackCard = CreateCenteredPanel(feedbackPanel.transform, "FeedbackCard", new Vector2(760, 360), OnulNori.Core.AppPalette.Surface);
            var feedbackLayout = feedbackCard.gameObject.AddComponent<VerticalLayoutGroup>();
            feedbackLayout.padding = new RectOffset(40, 40, 40, 40);
            feedbackLayout.spacing = 14;
            feedbackLayout.childAlignment = TextAnchor.MiddleCenter;
            var feedbackTitle = CreateText(feedbackCard, "Title", "잘했어요!", 42, FontStyles.Bold, TextAlignmentOptions.Center);
            var feedbackBody = CreateText(feedbackCard, "Body", "루루가 반갑게 박수치고 있어요.", 28, FontStyles.Normal, TextAlignmentOptions.Center);
            feedbackPanel.SetActive(false);

            var completeRoot = CreateOverlayPopup(bg.transform, "CompletePanel");
            var completeCard = CreateCenteredPanel(completeRoot.transform, "CompleteCard", new Vector2(940, 1080), OnulNori.Core.AppPalette.Surface);
            var completeLayout = completeCard.gameObject.AddComponent<VerticalLayoutGroup>();
            completeLayout.padding = new RectOffset(48, 48, 56, 48);
            completeLayout.spacing = 20;
            completeLayout.childAlignment = TextAnchor.MiddleCenter;
            CreateSpriteImage(completeCard, "LuluComplete", 260, 260);
            var completeTitle = CreateText(completeCard, "Title", "루루와 함께 끝까지 했어요!", 50, FontStyles.Bold, TextAlignmentOptions.Center);
            var completeBody = CreateText(completeCard, "Body", "", 28, FontStyles.Normal, TextAlignmentOptions.Center);
            var completeButtons = CreateVerticalGroup(completeCard, "ButtonGroup", 16);
            var replayAction = CreateButton(completeButtons.transform, "Replay", "한 번 더 하기", OnulNori.Core.AppPalette.Primary, 100);
            var otherGamesAction = CreateButton(completeButtons.transform, "OtherGames", "다른 놀이 보기", OnulNori.Core.AppPalette.SurfaceSoft, 100);
            var parentHomeAction = CreateButton(completeButtons.transform, "ParentHome", "부모 화면으로", OnulNori.Core.AppPalette.Secondary, 100);
            completeRoot.SetActive(false);

            var parentPopup = CreateOverlayPopup(bg.transform, "ParentPopup");
            var parentCard = CreateCenteredPanel(parentPopup.transform, "ParentCard", new Vector2(820, 620), OnulNori.Core.AppPalette.Surface);
            var parentLayout = parentCard.gameObject.AddComponent<VerticalLayoutGroup>();
            parentLayout.padding = new RectOffset(40, 40, 40, 40);
            parentLayout.spacing = 16;
            parentLayout.childAlignment = TextAnchor.MiddleCenter;
            CreateText(parentCard, "Title", "부모 메뉴", 42, FontStyles.Bold, TextAlignmentOptions.Center);
            CreateText(parentCard, "Body", "상단 숨은 영역을 2초 길게 눌러 열었어요.", 26, FontStyles.Normal, TextAlignmentOptions.Center);
            var pReplay = CreateButton(parentCard, "Replay", "한 번 더 하기", OnulNori.Core.AppPalette.Primary, 90);
            var pOther = CreateButton(parentCard, "Other", "다른 놀이 보기", OnulNori.Core.AppPalette.SurfaceSoft, 90);
            var pHome = CreateButton(parentCard, "Home", "놀이 종료", OnulNori.Core.AppPalette.Secondary, 90);
            var pClose = CreateButton(parentCard, "Close", "닫기", OnulNori.Core.AppPalette.SurfaceSoft, 90);
            parentPopup.SetActive(false);

            var resultController = bg.AddComponent<ResultController>();
            SetField(resultController, "root", completeRoot);
            SetField(resultController, "titleText", completeTitle);
            SetField(resultController, "bodyText", completeBody);
            SetField(resultController, "replayButton", replayAction);
            SetField(resultController, "otherGamesButton", otherGamesAction);
            SetField(resultController, "parentHomeButton", parentHomeAction);

            var playController = bg.AddComponent<PlaySceneController>();
            SetField(playController, "startPanel", startPanel);
            SetField(playController, "questionPanel", questionPanel);
            SetField(playController, "feedbackPanel", feedbackPanel);
            SetField(playController, "resultController", resultController);
            SetField(playController, "startTitleText", startTitle);
            SetField(playController, "startBodyText", startBody);
            SetField(playController, "startButton", startButton);
            SetField(playController, "progressText", progress);
            SetField(playController, "promptText", prompt);
            SetField(playController, "helperText", helper);
            SetField(playController, "replaySoundButton", replayButton);
            SetField(playController, "questionCards", cards.ToArray());
            SetField(playController, "feedbackTitleText", feedbackTitle);
            SetField(playController, "feedbackBodyText", feedbackBody);
            SetField(playController, "parentPopup", parentPopup);
            SetField(playController, "parentCloseButton", pClose);
            SetField(playController, "parentReplayButton", pReplay);
            SetField(playController, "parentOtherGamesButton", pOther);
            SetField(playController, "parentHomeButton", pHome);

            var gateController = hiddenGate.GetComponent<ParentGateController>();
            SetField(gateController, "popupRoot", parentPopup);
            CreateBootstrapIfMissing();
            SaveScene(scene, SceneIds.Play);
        }

        private static (TextMeshProUGUI childInfoText, TextMeshProUGUI headlineText, TextMeshProUGUI sublineText, TextMeshProUGUI recentReactionText, TextMeshProUGUI parentTipText, Button primaryButton, Button secondaryButton, Button recentReactionButton, Button parentTipButton) BuildHomePanel(Transform parent)
        {
            var content = GetScrollContent(parent);
            CreateText(content, "Header", "부모가 5초 안에 오늘 할 놀이를 고르게 만드는 홈", 26, FontStyles.Normal, TextAlignmentOptions.Left);
            var infoCard = CreateCardBlock(content, "InfoCard");
            var childInfo = CreateText(infoCard, "ChildInfo", "우리 아이 · 29개월", 28, FontStyles.Bold, TextAlignmentOptions.Left);
            var headline = CreateText(infoCard, "Headline", "오늘은 짧고 바로 반응하는 놀이가 잘 맞아요", 38, FontStyles.Bold, TextAlignmentOptions.Left);
            var subline = CreateText(infoCard, "Subline", "대표 놀이 1개부터 천천히 익히는 흐름으로 가면 충분해요.", 26, FontStyles.Normal, TextAlignmentOptions.Left);

            var recCard = CreateCardBlock(content, "RecommendationCard");
            CreateText(recCard, "Title", "추천 카드", 28, FontStyles.Bold, TextAlignmentOptions.Left);
            var recButtons = CreateHorizontalGroup(recCard, "Buttons", 14);
            var primary = CreateButton(recButtons.transform, "Primary", "추천 1", OnulNori.Core.AppPalette.Primary, 140);
            var secondary = CreateButton(recButtons.transform, "Secondary", "추천 2", OnulNori.Core.AppPalette.Secondary, 140);

            var recentCard = CreateCardBlock(content, "RecentCard");
            CreateText(recentCard, "Title", "최근 반응", 28, FontStyles.Bold, TextAlignmentOptions.Left);
            var recentReactionText = CreateText(recentCard, "Body", "아직 플레이 기록이 없어요. 오늘 첫 반응을 남겨보세요.", 24, FontStyles.Normal, TextAlignmentOptions.Left);
            var recentBtn = CreateButton(recentCard, "GoReport", "리포트 보기", OnulNori.Core.AppPalette.SurfaceSoft, 92);

            var tipCard = CreateCardBlock(content, "TipCard");
            CreateText(tipCard, "Title", "오늘의 부모 팁", 28, FontStyles.Bold, TextAlignmentOptions.Left);
            var parentTipText = CreateText(tipCard, "Body", "설명은 짧게, 칭찬은 크게 해주세요.", 24, FontStyles.Normal, TextAlignmentOptions.Left);
            var parentTipBtn = CreateButton(tipCard, "GoGuide", "가이드 보기", OnulNori.Core.AppPalette.SurfaceSoft, 92);

            var extraCard = CreateCardBlock(content, "ExtraCard");
            CreateText(extraCard, "Title", "함께 보면 좋아요", 28, FontStyles.Bold, TextAlignmentOptions.Left);
            CreateText(extraCard, "Body", "루루는 장식이 아니라 UX 가이드예요. 아이가 무엇을 해야 하는지 바로 알 수 있게 돕는 역할을 해요.", 24, FontStyles.Normal, TextAlignmentOptions.Left);

            return (childInfo, headline, subline, recentReactionText, parentTipText, primary, secondary, recentBtn, parentTipBtn);
        }

        private static (RectTransform categoryRoot, RectTransform listRoot, RectTransform replayRoot, GameObject detailPopup, TextMeshProUGUI detailTitleText, TextMeshProUGUI detailDescriptionText, TextMeshProUGUI detailMetaText, Button detailStartButton, Button detailCloseButton) BuildPlayListPanel(Transform parent)
        {
            var content = GetScrollContent(parent);
            var title = CreateText(content, "Title", "직접 놀이 고르기", 42, FontStyles.Bold, TextAlignmentOptions.Left);
            var categoryRoot = CreateVerticalGroup(content, "CategoryHost", 0).transform as RectTransform;
            var categoryScroll = new GameObject("CategoryRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
            categoryScroll.transform.SetParent(categoryRoot, false);
            var cLayout = categoryScroll.GetComponent<HorizontalLayoutGroup>();
            cLayout.spacing = 12;
            cLayout.childControlHeight = true;
            cLayout.childControlWidth = false;
            cLayout.childForceExpandWidth = false;
            var cFit = categoryScroll.GetComponent<ContentSizeFitter>();
            cFit.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            cFit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            categoryRoot = categoryScroll.GetComponent<RectTransform>();

            CreateText(content, "ListTitle", "추천 놀이 리스트", 28, FontStyles.Bold, TextAlignmentOptions.Left);
            var listRootGo = CreateVerticalGroup(content, "ListRoot", 16).transform as RectTransform;

            CreateText(content, "ReplayTitle", "다시 하기", 28, FontStyles.Bold, TextAlignmentOptions.Left);
            var replayRootGo = CreateVerticalGroup(content, "ReplayRoot", 12).transform as RectTransform;

            var detailPopup = CreateOverlayPopup(parent, "DetailPopup");
            var detailCard = CreateCenteredPanel(detailPopup.transform, "DetailCard", new Vector2(860, 760), OnulNori.Core.AppPalette.Surface);
            var layout = detailCard.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(40, 40, 40, 40);
            layout.spacing = 16;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            var detailTitle = CreateText(detailCard, "Title", "놀이 상세", 44, FontStyles.Bold, TextAlignmentOptions.Center);
            var detailDescription = CreateText(detailCard, "Description", "", 28, FontStyles.Normal, TextAlignmentOptions.Left);
            var detailMeta = CreateText(detailCard, "Meta", "", 24, FontStyles.Normal, TextAlignmentOptions.Left);
            var buttonRow = CreateHorizontalGroup(detailCard, "Buttons", 12);
            var detailStart = CreateButton(buttonRow.transform, "Start", "놀이 시작", OnulNori.Core.AppPalette.Primary, 96);
            var detailClose = CreateButton(buttonRow.transform, "Close", "닫기", OnulNori.Core.AppPalette.SurfaceSoft, 96);
            detailPopup.SetActive(false);

            return (categoryRoot, listRootGo, replayRootGo, detailPopup, detailTitle, detailDescription, detailMeta, detailStart, detailClose);
        }

        private static (TextMeshProUGUI recentReactionText, TextMeshProUGUI frequentPlayText, TextMeshProUGUI recommendedNextText, TextMeshProUGUI noteText) BuildReportPanel(Transform parent)
        {
            var content = GetScrollContent(parent);
            CreateText(content, "Title", "최근 반응 리포트", 42, FontStyles.Bold, TextAlignmentOptions.Left);
            var card1 = CreateCardBlock(content, "RecentReactionCard");
            CreateText(card1, "Title", "최근 반응 요약", 28, FontStyles.Bold, TextAlignmentOptions.Left);
            var recentReaction = CreateText(card1, "Body", "", 24, FontStyles.Normal, TextAlignmentOptions.Left);

            var card2 = CreateCardBlock(content, "FrequentCard");
            CreateText(card2, "Title", "자주 한 놀이", 28, FontStyles.Bold, TextAlignmentOptions.Left);
            var frequent = CreateText(card2, "Body", "", 24, FontStyles.Normal, TextAlignmentOptions.Left);

            var card3 = CreateCardBlock(content, "RecommendCard");
            CreateText(card3, "Title", "추천 놀이", 28, FontStyles.Bold, TextAlignmentOptions.Left);
            var recommended = CreateText(card3, "Body", "", 24, FontStyles.Normal, TextAlignmentOptions.Left);

            var card4 = CreateCardBlock(content, "NoteCard");
            CreateText(card4, "Title", "보조 설명", 28, FontStyles.Bold, TextAlignmentOptions.Left);
            var note = CreateText(card4, "Body", "", 24, FontStyles.Normal, TextAlignmentOptions.Left);
            return (recentReaction, frequent, recommended, note);
        }

        private static (TextMeshProUGUI introText, RectTransform guideListRoot) BuildGuidePanel(Transform parent)
        {
            var content = GetScrollContent(parent);
            CreateText(content, "Title", "부모 가이드", 42, FontStyles.Bold, TextAlignmentOptions.Left);
            var intro = CreateText(content, "Intro", "", 24, FontStyles.Normal, TextAlignmentOptions.Left);
            var listRoot = CreateVerticalGroup(content, "GuideListRoot", 16).transform as RectTransform;
            return (intro, listRoot);
        }

        private static GameObject CreateScrollableSection(Transform parent, string name)
        {
            var root = new GameObject(name, typeof(RectTransform));
            root.transform.SetParent(parent, false);
            Stretch(root.GetComponent<RectTransform>(), 0, 0, 0, 0);

            var scrollGo = new GameObject("ScrollView", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            scrollGo.transform.SetParent(root.transform, false);
            Stretch(scrollGo.GetComponent<RectTransform>(), 0, 0, 0, 0);
            scrollGo.GetComponent<Image>().color = Color.clear;

            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            viewport.transform.SetParent(scrollGo.transform, false);
            Stretch(viewport.GetComponent<RectTransform>(), 0, 0, 0, 0);
            viewport.GetComponent<Image>().color = Color.clear;
            viewport.GetComponent<Mask>().showMaskGraphic = false;

            var content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            content.transform.SetParent(viewport.transform, false);
            var rect = content.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(1, 1);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0, 0);
            var layout = content.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(8, 8, 8, 24);
            layout.spacing = 18;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandHeight = false;
            var fitter = content.GetComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;

            var scroll = scrollGo.GetComponent<ScrollRect>();
            scroll.content = rect;
            scroll.viewport = viewport.GetComponent<RectTransform>();
            scroll.horizontal = false;
            scroll.vertical = true;
            return root;
        }

        private static Transform GetScrollContent(Transform panelRoot)
        {
            return panelRoot.Find("ScrollView/Viewport/Content");
        }

        private static Transform CreateCardBlock(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = OnulNori.Core.AppPalette.Surface;
            var layout = go.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(28, 28, 24, 24);
            layout.spacing = 12;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandHeight = false;
            var fitter = go.GetComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return go.transform;
        }

        private static GameObject CreateCanvas()
        {
            var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 1f;
            return go;
        }

        private static void CreateEventSystem()
        {
            if (UnityEngine.Object.FindObjectOfType<EventSystem>() != null)
            {
                return;
            }
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        private static GameObject CreateFullStretchPanel(string name, Transform parent, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Stretch(go.GetComponent<RectTransform>(), 0, 0, 0, 0);
            go.GetComponent<Image>().color = color;
            return go;
        }

        private static GameObject CreateOverlayPopup(Transform parent, string name)
        {
            return CreateFullStretchPanel(name, parent, OnulNori.Core.AppPalette.Overlay);
        }

        private static Transform CreateCenteredPanel(Transform parent, string name, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = Vector2.zero;
            go.GetComponent<Image>().color = color;
            return go.transform;
        }

        private static HorizontalLayoutGroup CreateHorizontalGroup(Transform parent, string name, int spacing)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
            go.transform.SetParent(parent, false);
            var layout = go.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = spacing;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            var fitter = go.GetComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return layout;
        }

        private static VerticalLayoutGroup CreateVerticalGroup(Transform parent, string name, int spacing)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            go.transform.SetParent(parent, false);
            var layout = go.GetComponent<VerticalLayoutGroup>();
            layout.spacing = spacing;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandHeight = false;
            var fitter = go.GetComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return layout;
        }

        private static TextMeshProUGUI CreateText(Transform parent, string name, string text, float fontSize, FontStyles style, TextAlignmentOptions alignment)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.fontStyle = style;
            tmp.alignment = alignment;
            tmp.color = OnulNori.Core.AppPalette.TextPrimary;
            tmp.enableWordWrapping = true;
            if (_preferredFont != null)
            {
                tmp.font = _preferredFont;
            }
            return tmp;
        }

        private static Button CreateButton(Transform parent, string name, string label, Color color, float height, float width = 0)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = color;
            var layout = go.GetComponent<LayoutElement>();
            layout.preferredHeight = height;
            if (width > 0)
            {
                layout.preferredWidth = width;
            }
            var labelText = CreateText(go.transform, "Label", label, 30, FontStyles.Bold, TextAlignmentOptions.Center);
            var rect = labelText.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(20, 12);
            rect.offsetMax = new Vector2(-20, -12);
            return go.GetComponent<Button>();
        }

        private static TMP_InputField CreateTmpInput(Transform parent, string name, string placeholderText, float height)
        {
            var root = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            root.transform.SetParent(parent, false);
            root.GetComponent<Image>().color = OnulNori.Core.AppPalette.SurfaceSoft;
            root.GetComponent<LayoutElement>().preferredHeight = height;

            var textArea = new GameObject("Text Area", typeof(RectTransform), typeof(RectMask2D));
            textArea.transform.SetParent(root.transform, false);
            var textAreaRect = textArea.GetComponent<RectTransform>();
            textAreaRect.anchorMin = Vector2.zero;
            textAreaRect.anchorMax = Vector2.one;
            textAreaRect.offsetMin = new Vector2(24, 16);
            textAreaRect.offsetMax = new Vector2(-24, -16);

            var placeholder = CreateText(textArea.transform, "Placeholder", placeholderText, 28, FontStyles.Italic, TextAlignmentOptions.Left);
            placeholder.color = OnulNori.Core.AppPalette.TextSecondary;
            var placeholderRect = placeholder.GetComponent<RectTransform>();
            Stretch(placeholderRect, 0, 0, 0, 0);

            var text = CreateText(textArea.transform, "Text", string.Empty, 28, FontStyles.Normal, TextAlignmentOptions.Left);
            var textRect = text.GetComponent<RectTransform>();
            Stretch(textRect, 0, 0, 0, 0);

            var input = root.AddComponent<TMP_InputField>();
            input.textViewport = textAreaRect;
            input.textComponent = text;
            input.placeholder = placeholder;
            input.lineType = TMP_InputField.LineType.SingleLine;
            input.pointSize = 28;
            input.caretWidth = 4;
            return input;
        }

        private static void CreateSpriteImage(Transform parent, string name, float width, float height)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/Characters/Lulu/lulu_placeholder.png");
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            var layout = go.GetComponent<LayoutElement>();
            layout.preferredWidth = width;
            layout.preferredHeight = height;
        }

        private static void Stretch(RectTransform rect, float left, float right, float top, float bottom)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
        }

        private static void SaveScene(Scene scene, string sceneName)
        {
            var path = $"{ScenesPath}/{sceneName}.unity";
            EditorSceneManager.SaveScene(scene, path);
        }

        private static void CreateBootstrapIfMissing()
        {
            var existing = UnityEngine.Object.FindObjectOfType<AppBootstrap>();
            if (existing != null)
            {
                return;
            }
            var boot = new GameObject("AppBootstrap");
            boot.AddComponent<AppBootstrap>();
        }

        private static void SetField(object target, string fieldName, object value)
        {
            var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            var field = target.GetType().GetField(fieldName, flags);
            if (field != null)
            {
                field.SetValue(target, value);
            }
        }
    }
}
#endif
