using OnulNori.Core;
using OnulNori.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OnulNori.UI.Main
{
    public class OnboardingController : MonoBehaviour
    {
        [SerializeField] private TMP_InputField childNameInput;
        [SerializeField] private TMP_InputField monthsInput;
        [SerializeField] private Button minusButton;
        [SerializeField] private Button plusButton;
        [SerializeField] private Button startButton;
        [SerializeField] private TextMeshProUGUI helperText;

        private void Awake()
        {
            if (minusButton != null)
            {
                minusButton.onClick.AddListener(() => ChangeMonths(-1));
            }
            if (plusButton != null)
            {
                plusButton.onClick.AddListener(() => ChangeMonths(1));
            }
            if (startButton != null)
            {
                startButton.onClick.AddListener(SaveAndStart);
            }
        }

        private void Start()
        {
            var profile = LocalSaveManager.GetUserProfile();
            childNameInput.text = profile.childName;
            monthsInput.text = Mathf.Clamp(profile.months, 12, 84).ToString();
            helperText.text = "아이 이름은 비워도 괜찮아요. 개월수만 입력해도 시작할 수 있어요.";
        }

        private void ChangeMonths(int delta)
        {
            int value = ReadMonths();
            value = Mathf.Clamp(value + delta, 12, 84);
            monthsInput.text = value.ToString();
        }

        private int ReadMonths()
        {
            if (!int.TryParse(monthsInput.text, out int months))
            {
                months = 29;
            }
            return Mathf.Clamp(months, 12, 84);
        }

        private void SaveAndStart()
        {
            LocalSaveManager.SaveUserProfile(childNameInput.text, ReadMonths(), true);
            SceneFlowManager.LoadMain();
        }
    }
}
