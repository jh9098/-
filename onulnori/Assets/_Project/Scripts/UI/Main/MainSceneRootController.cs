using UnityEngine;
using UnityEngine.UI;

namespace OnulNori.UI.Main
{
    public class MainSceneRootController : MonoBehaviour
    {
        [SerializeField] private GameObject homePanel;
        [SerializeField] private GameObject playPanel;
        [SerializeField] private GameObject reportPanel;
        [SerializeField] private GameObject guidePanel;

        [SerializeField] private Button homeTabButton;
        [SerializeField] private Button playTabButton;
        [SerializeField] private Button reportTabButton;
        [SerializeField] private Button guideTabButton;
        [SerializeField] private Button profileButton;

        [SerializeField] private HomeController homeController;
        [SerializeField] private GameListController gameListController;
        [SerializeField] private ReportController reportController;
        [SerializeField] private GuideController guideController;
        [SerializeField] private ProfileController profileController;

        private void Awake()
        {
            homeTabButton.onClick.AddListener(ShowHome);
            playTabButton.onClick.AddListener(ShowPlay);
            reportTabButton.onClick.AddListener(ShowReport);
            guideTabButton.onClick.AddListener(ShowGuide);
            profileButton.onClick.AddListener(profileController.Open);

            homeController.Initialize(this);
            gameListController.Initialize(this);
            reportController.Initialize();
            guideController.Initialize();
            profileController.Initialize(this, homeController, reportController, guideController);
        }

        private void Start()
        {
            ShowHome();
        }

        public void ShowHome()
        {
            homePanel.SetActive(true);
            playPanel.SetActive(false);
            reportPanel.SetActive(false);
            guidePanel.SetActive(false);
            homeController.RefreshView();
        }

        public void ShowPlay()
        {
            homePanel.SetActive(false);
            playPanel.SetActive(true);
            reportPanel.SetActive(false);
            guidePanel.SetActive(false);
            gameListController.RefreshView();
        }

        public void ShowReport()
        {
            homePanel.SetActive(false);
            playPanel.SetActive(false);
            reportPanel.SetActive(true);
            guidePanel.SetActive(false);
            reportController.RefreshView();
        }

        public void ShowGuide()
        {
            homePanel.SetActive(false);
            playPanel.SetActive(false);
            reportPanel.SetActive(false);
            guidePanel.SetActive(true);
            guideController.RefreshView();
        }
    }
}
