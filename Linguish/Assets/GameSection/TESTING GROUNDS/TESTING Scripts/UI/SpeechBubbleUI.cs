using UnityEngine;
using TMPro;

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
        [SerializeField] private float previousBubbleScale = 0.7f;
        [SerializeField] private float oldestBubbleScale = 0.5f;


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
                return;
            }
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
                DisplaySpeechBubble(currentSpeechBubbleCanvasGroup, text, currentBubbleOffset, 1f, 1f);

                if (currentBubbleIndex > 0)
                {
                    DisplaySpeechBubble(previousSpeechBubbleCanvasGroup, speechBubbles[currentBubbleIndex - 1], previousBubbleOffset, previousBubbleOpacity, previousBubbleScale);
                }

                else
                {
                    previousSpeechBubbleCanvasGroup.gameObject.SetActive(false);
                }

                if (currentBubbleIndex > 1)
                {
                    DisplaySpeechBubble(oldestSpeechBubbleCanvasGroup, speechBubbles[currentBubbleIndex - 2], oldestBubbleOffset, oldestBubbleOpacity, oldestBubbleScale);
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

            Hide();
        }

        public void StartSpeechBubbleSequence(NPCDataSO npcData, Transform bubblePoint)
        {
            if (npcData == null || npcData.npcSpeechBubble == null || npcData.npcSpeechBubble.Length == 0)
            {
                Debug.LogError("SpeechBubbleUI: NPC Data or speech bubbles are not assigned or empty.");
                return;
            }

            speechBubblePoint = bubblePoint;

            speechBubbles = npcData.npcSpeechBubble;
            currentBubbleIndex = 0;
            isSpeechBubbleActive = true;
            ShowSpeechBubble(speechBubbles[currentBubbleIndex]);
        }

        private void DisplaySpeechBubble(CanvasGroup bubble, string speech, Vector2 offset, float opacity, float scale)
        {
            RectTransform bubbleRectTransform = bubble.GetComponent<RectTransform>();

            bubbleRectTransform.anchoredPosition = offset;
            bubbleRectTransform.localScale = new Vector3(scale, scale, 1f);
            bubble.alpha = opacity;

            TextMeshProUGUI bubbleText = bubble.GetComponentInChildren<TextMeshProUGUI>(true);
            if (bubbleText != null)
            {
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
