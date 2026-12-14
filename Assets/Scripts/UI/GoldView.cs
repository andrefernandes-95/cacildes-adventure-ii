using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace AF
{
    public sealed class GoldView : MonoBehaviour
    {
        [SerializeField] PanelRenderer panelRenderer;
        [SerializeField] GoldWallet goldWallet;

        [SerializeField] Soundbank soundbank;

        [SerializeField, Min(0f)] float gainDisplayDuration = 2f;

        VisualElement goldBox;
        Label goldText;
        Label goldGainedText;

        Coroutine countRoutine;
        int displayedGold;
        int previousGold;

        AudioSource audioSource;

        void Awake()
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.volume = 0.5f;
        }


        void OnEnable()
        {
            previousGold = goldWallet.Gold;
            displayedGold = goldWallet.Gold;

            goldWallet.Changed += OnGoldChanged;
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        void OnDisable()
        {
            goldWallet.Changed -= OnGoldChanged;
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);

            StopCounting();

            goldText = null;
            goldGainedText = null;
        }



        void OnUIReload(
            PanelRenderer renderer,
            VisualElement root,
            int version)
        {
            StopCounting();

            goldText = root.Q<Label>("GoldText");
            goldGainedText = root.Q<Label>("GoldGainedText");

            displayedGold = goldWallet.Gold;
            previousGold = goldWallet.Gold;

            goldText.text = displayedGold.ToString();

            goldBox = root.Q<VisualElement>("GoldBox");
            goldBox.AddToClassList("gold-gained--hidden");
        }

        void OnGoldChanged(int currentGold)
        {
            int change = currentGold - previousGold;
            previousGold = currentGold;

            if (goldText == null || goldGainedText == null)
            {
                return;
            }

            StopCounting();

            if (change <= 0)
            {
                displayedGold = currentGold;
                goldText.text = displayedGold.ToString();
                return;
            }

            countRoutine = StartCoroutine(CountGold(currentGold));
        }

        IEnumerator CountGold(int targetGold)
        {
            int startingGold = displayedGold;
            float elapsed = 0f;
            float duration = 1f;


            audioSource.PlayOneShot(soundbank.Gold);

            int remainingGold = targetGold - displayedGold;
            goldText.text = displayedGold.ToString();
            goldGainedText.text = $"+{remainingGold}";

            goldBox.RemoveFromClassList("gold-gained--hidden");


            yield return new WaitForSecondsRealtime(0.5f);

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;

                float progress = Mathf.Clamp01(elapsed / duration);

                displayedGold = Mathf.FloorToInt(Mathf.Lerp(startingGold, targetGold, progress));

                remainingGold = targetGold - displayedGold;
                goldText.text = displayedGold.ToString();
                goldGainedText.text = $"+{remainingGold}";
                yield return null;
            }

            displayedGold = targetGold;
            goldText.text = displayedGold.ToString();
            goldGainedText.text = "+0";

            yield return new WaitForSecondsRealtime(0.5f);

            goldBox.AddToClassList("gold-gained--hidden");
            countRoutine = null;
        }

        void StopCounting()
        {
            if (countRoutine == null)
            {
                return;
            }

            StopCoroutine(countRoutine);
            countRoutine = null;
        }
    }
}
