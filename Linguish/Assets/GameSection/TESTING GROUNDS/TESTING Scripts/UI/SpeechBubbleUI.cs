using UnityEngine;
using TMPro;
using  UnityEngine.UI;

//This is a Testing Script

/*

*/

namespace Game.Testing
{
    public class SpeechBubbleUI : MonoBehaviour
    {

        [SerializeField] private GameObject containerSpeechBubbleUI;
        [SerializeField] private TextMeshProUGUI speechBubbleText;

        private string[] speechBubbles;
        private int currentBubbleIndex = 0;
        public bool isSpeechBubbleActive = false;

        [SerializeField] private Camera mainCamera;
        [SerializeField] private Vector2 offset;
        [SerializeField] private Transform speechBubblePoint;
        [SerializeField] private Transform ripplePoint;

        [Header("Ripple effect")]
        [SerializeField] private GameObject rippleSpecialEffectTeam;
        private Transform currentRipplePoint;

        [Header("Speech Bubbles")]
        [SerializeField] private CanvasGroup currentSpeechBubbleCanvasGroup;
        [SerializeField] private CanvasGroup previousSpeechBubbleCanvasGroup;
        [SerializeField] private CanvasGroup oldestSpeechBubbleCanvasGroup;

        [Header("Bubble Positioning")]
        [SerializeField] private Vector2 currentBubbleOffset;
        [SerializeField] private Vector2 previousBubbleOffset;
        [SerializeField] private Vector2 oldestBubbleOffset;

        [Header("Bubble Opacity & Size ")]
        [SerializeField] private float previousBubbleOpacity = 0.7f;
        [SerializeField] private float oldestBubbleOpacity = 0.35f;
        [Range(0f, 1f)]
        [SerializeField] private float previousBubbleScaleMultiplier = 0.7f;
        [Range(0f, 1f)]
        [SerializeField] private float oldestBubbleScaleMultiplier = 0.5f;

        private Vector3 currentBubbleOriginalScale;
        private Vector3 previousBubbleOriginalScale;
        private Vector3 oldestBubbleOriginalScale;


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            Hide();

            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }

            if (mainCamera == null)
            {
                Debug.LogError("SpeechBubbleUI: Main Camera is not assigned and could not be found.");
            }

            if (speechBubblePoint == null)
            {
                Debug.LogWarning("SpeechBubbleUI: Speech bubble point is not assigned.");
            }

            if (rippleSpecialEffectTeam == null)
            {
                rippleSpecialEffectTeam = GameObject.FindWithTag("Ripple");
            }

            if (rippleSpecialEffectTeam == null)
            {
                Debug.LogWarning("SpeechBubbleUI: Ripple Special Effect Team is not assigned.");
            }


            if (rippleSpecialEffectTeam != null)
            {
                rippleSpecialEffectTeam.SetActive(false);
            }
            currentBubbleOriginalScale = currentSpeechBubbleCanvasGroup.transform.localScale;
            previousBubbleOriginalScale = previousSpeechBubbleCanvasGroup.transform.localScale;
            oldestBubbleOriginalScale = oldestSpeechBubbleCanvasGroup.transform.localScale;


        }


        private void Hide()
        {
            if (containerSpeechBubbleUI != null)
            {
                containerSpeechBubbleUI.SetActive(false);
            }
            else
            {
                Debug.LogError("SpeechBubbleUI: Container Speech Bubble UI is not assigned in the inspector.");
            }
        }

        private void Show()
        {
            if (containerSpeechBubbleUI != null)
            {
                containerSpeechBubbleUI.SetActive(true);
            }
            else
            {
                Debug.LogError("SpeechBubbleUI: Container Speech Bubble UI is not assigned in the inspector.");
            }
        }

        public void ShowSpeechBubble(string text)
        {
            if (speechBubbleText != null)
            {
                speechBubbleText.text = text;
                DisplaySpeechBubble(currentSpeechBubbleCanvasGroup, text, currentBubbleOffset, 1f, 1f, currentBubbleOriginalScale);

                if (currentBubbleIndex > 0)
                {
                    DisplaySpeechBubble(previousSpeechBubbleCanvasGroup, speechBubbles[currentBubbleIndex - 1], previousBubbleOffset, previousBubbleOpacity, previousBubbleScaleMultiplier, previousBubbleOriginalScale);
                }

                else
                {
                    previousSpeechBubbleCanvasGroup.gameObject.SetActive(false);
                }

                if (currentBubbleIndex > 1)
                {
                    DisplaySpeechBubble(oldestSpeechBubbleCanvasGroup, speechBubbles[currentBubbleIndex - 2], oldestBubbleOffset, oldestBubbleOpacity, oldestBubbleScaleMultiplier, oldestBubbleOriginalScale);
                }

                else
                {
                    oldestSpeechBubbleCanvasGroup.gameObject.SetActive(false);
                }
                Show();
            }
            else
            {
                Debug.LogError("SpeechBubbleUI: Speech Bubble Text is not assigned in the inspector.");
            }
        }

        public void ShowNextSpeechBubble()
        {
            if (speechBubbles == null)
            {
                Debug.LogWarning("SpeechBubbleUI: No speech bubbles to show.");
                return;
            }

            currentBubbleIndex++;

            if (currentBubbleIndex >= speechBubbles.Length)
            {
                CloseSpeechBubble();
                return;
            }

            else
            {
                ShowSpeechBubble(speechBubbles[currentBubbleIndex]);
            }
        }

        public void CloseSpeechBubble()
        {
            isSpeechBubbleActive = false;
            currentBubbleIndex = 0;

            speechBubbles = null;
            speechBubbleText.text = string.Empty;

            speechBubblePoint = null;
            currentRipplePoint = null;

            Hide();
            HideRipple();
        }

        public void StartSpeechBubbleSequence(NPCDataSO npcData, Transform bubblePoint, Transform ripplePoint)
        {
            if (npcData == null || npcData.npcSpeechBubble == null || npcData.npcSpeechBubble.Length == 0)
            {
                Debug.LogError("SpeechBubbleUI: NPC Data or speech bubbles are not assigned or empty.");
                return;
            }

            if (bubblePoint == null)
            {
                Debug.LogError("SpeechBubbleUI: Speech bubble point is not assigned.");
                return;
            }

            if (ripplePoint == null)
            {
                Debug.LogError("SpeechBubbleUI: Ripple point is not assigned.");
                return;
            }

            if (isSpeechBubbleActive)
            {
                return;
            }

            speechBubblePoint = bubblePoint;
            currentRipplePoint = ripplePoint;

            speechBubbles = npcData.npcSpeechBubble;
            currentBubbleIndex = 0;
            isSpeechBubbleActive = true;
            ShowSpeechBubble(speechBubbles[currentBubbleIndex]);
            ShowRipple();
        }

        private void ShowRipple()
        {
            if (rippleSpecialEffectTeam != null && currentRipplePoint != null)
            {
                rippleSpecialEffectTeam.transform.position = currentRipplePoint.position;
                rippleSpecialEffectTeam.SetActive(true);
            }
        }

        private void HideRipple()
        {
            if (rippleSpecialEffectTeam != null)
            {
                rippleSpecialEffectTeam.SetActive(false);
            }
        }

        private void DisplaySpeechBubble(CanvasGroup bubble, string speech, Vector2 offset, float opacity, float scaleMultiplier, Vector3 originalScale)
        {
            RectTransform bubbleRectTransform = bubble.GetComponent<RectTransform>();
            VerticalLayoutGroup vertLayout = bubble.GetComponent<VerticalLayoutGroup>();

            bubbleRectTransform.anchoredPosition = offset;
            //Debug.Log("bubbleRectTransform.localScale before: " + bubbleRectTransform.localScale);
            bubbleRectTransform.localScale = new Vector3(scaleMultiplier * originalScale.x, scaleMultiplier * originalScale.y, 1f);
            //Debug.Log("bubbleRectTransform.localScale after: " + bubbleRectTransform.localScale);

            bubble.alpha = opacity;

            TextMeshProUGUI bubbleText = bubble.GetComponentInChildren<TextMeshProUGUI>(true);
            if (bubbleText != null)
            {
                if (speech.Length == 1){
                    vertLayout.padding = new RectOffset(-10, -10, 10, 10);
                    
                }
                else vertLayout.padding = new RectOffset(40, 40, 10, 10);
                bubbleText.text = speech;

                bubble.gameObject.SetActive(true);
            }
        }

        // Update is called once per frame
        void LateUpdate()
        {
            if (isSpeechBubbleActive == false)
            {
                return;
            }

            if (speechBubblePoint == null)
            {
                Debug.LogWarning("SpeechBubbleUI: Speech bubble point is not assigned.");
                CloseSpeechBubble();
                return;
            }

            if (rippleSpecialEffectTeam == null)
            {
                Debug.LogWarning("SpeechBubbleUI: Ripple Special Effect Team is not assigned.");
                return;
            }

            if (rippleSpecialEffectTeam != null && currentRipplePoint != null)
            {
                rippleSpecialEffectTeam.transform.position = currentRipplePoint.position;
            }

            if (mainCamera == null)
            {
                Debug.LogWarning("SpeechBubbleUI: Main Camera is not assigned.");
                return;
            }


            Vector3 screenPosition = mainCamera.WorldToScreenPoint(speechBubblePoint.position);

            screenPosition.x += offset.x;
            screenPosition.y += offset.y;

            containerSpeechBubbleUI.transform.position = new Vector3(screenPosition.x, screenPosition.y, 0f);

            Show();
        }
    }
}
