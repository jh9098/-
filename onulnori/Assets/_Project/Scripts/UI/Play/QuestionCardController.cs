using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using OnulNori.Core;

namespace OnulNori.UI.Play
{
    public class QuestionCardController : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [SerializeField] private TextMeshProUGUI label;

        private Action<string> _onClick;
        public string AnswerId { get; private set; }

        public void Setup(string answerId, string title, Action<string> onClick)
        {
            AnswerId = answerId;
            _onClick = onClick;
            label.text = title;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => _onClick?.Invoke(AnswerId));
            SetNeutral();
        }

        public void SetInteractable(bool value)
        {
            button.interactable = value;
        }

        public void SetCorrect()
        {
            background.color = AppPalette.Positive;
        }

        public void SetSoftRetry()
        {
            background.color = AppPalette.SoftError;
        }

        public void SetNeutral()
        {
            background.color = AppPalette.Surface;
        }
    }
}
