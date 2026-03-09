using System.Collections.Generic;
using OnulNori.Core;
using OnulNori.Data;
using OnulNori.Services;
using OnulNori.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OnulNori.UI.Main
{
    public class GameListController : MonoBehaviour
    {
        [SerializeField] private RectTransform categoryRoot;
        [SerializeField] private RectTransform listRoot;
        [SerializeField] private RectTransform replayRoot;
        [SerializeField] private GameObject detailPopup;
        [SerializeField] private TextMeshProUGUI detailTitleText;
        [SerializeField] private TextMeshProUGUI detailDescriptionText;
        [SerializeField] private TextMeshProUGUI detailMetaText;
        [SerializeField] private Button detailStartButton;
        [SerializeField] private Button detailCloseButton;

        private string _selectedCategory = "전체";
        private MainSceneRootController _root;
        private GameMetaModel _selectedGame;

        public void Initialize(MainSceneRootController root)
        {
            _root = root;
            BuildCategoryButtons();
            detailCloseButton.onClick.AddListener(() => detailPopup.SetActive(false));
            detailStartButton.onClick.AddListener(StartSelectedGame);
            detailPopup.SetActive(false);
        }

        public void RefreshView()
        {
            BuildGameList();
            BuildReplayArea();
        }

        private void BuildCategoryButtons()
        {
            TmpUiHelpers.ClearChildren(categoryRoot);
            foreach (var category in GameCatalogService.GetCategories())
            {
                var button = TmpUiHelpers.CreateButton(categoryRoot, $"Chip_{category}", category, category == _selectedCategory ? AppPalette.Accent : AppPalette.SurfaceSoft, 84);
                string captured = category;
                button.onClick.AddListener(() =>
                {
                    _selectedCategory = captured;
                    BuildCategoryButtons();
                    BuildGameList();
                });
            }
        }

        private void BuildGameList()
        {
            TmpUiHelpers.ClearChildren(listRoot);
            IReadOnlyList<GameMetaModel> games = GameCatalogService.FilterByCategory(_selectedCategory);
            foreach (var game in games)
            {
                var card = TmpUiHelpers.CreateCard(listRoot, $"Card_{game.gameId}");
                TmpUiHelpers.CreateText(card.transform, "Title", game.title, 34, FontStyles.Bold);
                TmpUiHelpers.CreateText(card.transform, "Body", game.description, 26);
                TmpUiHelpers.CreateText(card.transform, "Meta", $"카테고리 {game.category} · 약 {game.durationMin}분", 22);
                var button = TmpUiHelpers.CreateButton(card.transform, "OpenButton", game.isImplemented ? "놀이 보기" : "상세 보기", AppPalette.Primary, 88);
                button.onClick.AddListener(() => OpenDetail(game));
            }
        }

        private void BuildReplayArea()
        {
            TmpUiHelpers.ClearChildren(replayRoot);
            var recent = LocalSaveManager.GetRecentSessions(3);
            if (recent.Count == 0)
            {
                TmpUiHelpers.CreateText(replayRoot, "EmptyReplay", "아직 다시 할 놀이가 없어요. 첫 놀이를 해보세요.", 24);
                return;
            }

            foreach (var session in recent)
            {
                var game = GameCatalogService.GetById(session.gameId);
                var button = TmpUiHelpers.CreateButton(replayRoot, $"Replay_{game.gameId}", $"다시 하기 · {game.title}", AppPalette.Secondary, 84);
                button.onClick.AddListener(() => SceneFlowManager.LoadPlay(game.gameId));
            }
        }

        private void OpenDetail(GameMetaModel game)
        {
            _selectedGame = game;
            detailPopup.SetActive(true);
            detailTitleText.text = game.title;
            detailDescriptionText.text = game.description;
            detailMetaText.text = $"카테고리 {game.category} · {game.durationMin}분 예상" + (game.isImplemented ? "" : "\n현재는 준비 중인 화면입니다.");
            detailStartButton.gameObject.SetActive(game.isImplemented);
        }

        private void StartSelectedGame()
        {
            if (_selectedGame == null)
            {
                return;
            }

            SceneFlowManager.LoadPlay(_selectedGame.gameId);
        }
    }
}
