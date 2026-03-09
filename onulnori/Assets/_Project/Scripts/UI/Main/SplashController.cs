using System.Collections;
using OnulNori.Core;
using OnulNori.Services;
using TMPro;
using UnityEngine;

namespace OnulNori.UI.Main
{
    public class SplashController : MonoBehaviour
    {
        [SerializeField] private float delaySeconds = 1.7f;
        [SerializeField] private TextMeshProUGUI loadingText;

        private void Start()
        {
            AppBootstrap.EnsureRuntime();
            StartCoroutine(Flow());
        }

        private IEnumerator Flow()
        {
            if (loadingText != null)
            {
                loadingText.text = "오늘 놀이를 준비하고 있어요...";
            }

            yield return new WaitForSeconds(delaySeconds);

            if (LocalSaveManager.GetUserProfile().firstLaunchDone)
            {
                SceneFlowManager.LoadMain();
            }
            else
            {
                SceneFlowManager.LoadOnboarding();
            }
        }
    }
}
