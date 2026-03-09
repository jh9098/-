using OnulNori.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OnulNori.UI.Main
{
    public class ProfileController : MonoBehaviour
    {
        [SerializeField] private GameObject popupRoot;
        [SerializeField] private TMP_InputField childNameInput;
        [SerializeField] private TextMeshProUGUI monthsText;
        [SerializeField] private Button minusButton;
        [SerializeField] private Button plusButton;
        [SerializeField] private Button saveButton;
        [SerializeField] private Button closeButton;

        private int _months;
        private MainSceneRootController _root;
        private HomeController _homeController;
        private ReportController _reportController;
        private GuideController _guideController;

        public void Initialize(MainSceneRootController root, HomeController homeController, ReportController reportController, GuideController guideController)
        {
            _root = root;
            _homeController = homeController;
            _reportController = reportController;
            _guideController = guideController;
            minusButton.onClick.AddListener(() => ChangeMonths(-1));
            plusButton.onClick.AddListener(() => ChangeMonths(1));
            saveButton.onClick.AddListener(Save);
            closeButton.onClick.AddListener(Close);
            popupRoot.SetActive(false);
        }

        public void Open()
        {
            var profile = LocalSaveManager.GetUserProfile();
            childNameInput.text = profile.childName;
            _months = profile.months;
            UpdateMonthsText();
            popupRoot.SetActive(true);
        }

        public void Close()
        {
            popupRoot.SetActive(false);
        }

        private void ChangeMonths(int delta)
        {
            _months = Mathf.Clamp(_months + delta, 12, 84);
            UpdateMonthsText();
        }

        private void UpdateMonthsText()
        {
            monthsText.text = $"{_months}개월";
        }

        private void Save()
        {
            LocalSaveManager.SaveUserProfile(childNameInput.text, _months, true);
            popupRoot.SetActive(false);
            _homeController.RefreshView();
            _reportController.RefreshView();
            _guideController.RefreshView();
        }
    }
}
