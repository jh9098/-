using OnulNori.Core;
using OnulNori.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OnulNori.UI.Main
{
    public class HomeController : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI childInfoText;
        [SerializeField] private TextMeshProUGUI headlineText;
        [SerializeField] private TextMeshProUGUI sublineText;
        [SerializeField] private TextMeshProUGUI recentReactionText;
        [SerializeField] private TextMeshProUGUI parentTipText;
        [SerializeField] private Button primaryRecommendationButton;
        [SerializeField] private Button secondaryRecommendationButton;
        [SerializeField] private Button recentReactionButton;
        [SerializeField] private Button parentTipButton;

        private MainSceneRootController _root;
        private string _primaryGameId;
        private string _secondaryGameId;

        public void Initialize(MainSceneRootController root)
        {
            _root = root;
            primaryRecommendationButton.onClick.AddListener(OnPrimaryRecommendationClicked);
            secondaryRecommendationButton.onClick.AddListener(OnSecondaryRecommendationClicked);
            recentReactionButton.onClick.AddListener(root.ShowReport);
            parentTipButton.onClick.AddListener(root.ShowGuide);
        }

        public void RefreshView()
        {
            var profile = LocalSaveManager.GetUserProfile();
            var recommendation = RecommendationService.Build();
            var primaryGame = GameCatalogService.GetById(recommendation.primaryGameId);
            var secondaryGame = GameCatalogService.GetById(recommendation.secondaryGameId);

            _primaryGameId = primaryGame.gameId;
            _secondaryGameId = secondaryGame.gameId;

            childInfoText.text = $"{profile.childName} · {profile.months}개월";
            headlineText.text = recommendation.headline;
            sublineText.text = recommendation.subline;
            recentReactionText.text = recommendation.recentReactionText;
            parentTipText.text = recommendation.parentTipText;

            primaryRecommendationButton.GetComponentInChildren<TextMeshProUGUI>().text = $"추천 1\n{primaryGame.title}";
            secondaryRecommendationButton.GetComponentInChildren<TextMeshProUGUI>().text = secondaryGame.isImplemented
                ? $"추천 2\n{secondaryGame.title}"
                : $"추천 2\n{secondaryGame.title} (준비중)";
        }

        private void OnPrimaryRecommendationClicked()
        {
            SceneFlowManager.LoadPlay(_primaryGameId);
        }

        private void OnSecondaryRecommendationClicked()
        {
            var game = GameCatalogService.GetById(_secondaryGameId);
            if (game.isImplemented)
            {
                SceneFlowManager.LoadPlay(_secondaryGameId);
                return;
            }

            _root.ShowPlay();
        }
    }
}
