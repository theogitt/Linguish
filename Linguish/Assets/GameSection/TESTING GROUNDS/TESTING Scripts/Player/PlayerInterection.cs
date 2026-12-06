using UnityEngine;

namespace Game.Testing
{
    public class PlayerInterection : MonoBehaviour
    {

        /*
         * PLAYER INTERECTION
         * Use this code file to test player interaction and other related features. 
         * Play as much as u like.
         * ITS ATTACHED TO THE PLAYER PREFAB.
         * 
         * WE CAN GO WILDDDD HERE
         */

        [SerializeField] private float interactionRange = 2f;
        public KeyCode interactionKey = KeyCode.E;
        public KeyCode advanceDialogue = KeyCode.Tab;

        [SerializeField] private DialogueUI dialogueUI;
        [SerializeField] private SpeechBubbleUI speechBubbleUI;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (dialogueUI == null)
            {
                dialogueUI = FindAnyObjectByType<DialogueUI>();
            }

            if (dialogueUI == null)
            {
                Debug.LogWarning("Player Interaction: UI for Dialogue couldn't be found");
            }

            if (speechBubbleUI == null)
            {
                speechBubbleUI = FindAnyObjectByType<SpeechBubbleUI>();
            }

            if (speechBubbleUI == null)
            {
                Debug.LogWarning("Player Interaction: UI for Speech Bubble couldn't be found");
            }
        }

        // Update is called once per frame
        void Update()
        {

            if (isDialogueOpen())
            {
                if (Input.GetKeyDown(advanceDialogue))
                {
                    dialogueUI.CloseDialogue();
                }

                return;
            }

            if (Input.GetKeyDown(interactionKey))
            {
                InteractableInfo interactable = GetInteractableObject();

                if (interactable == null)
                {
                    return;
                }

                Debug.Log("Interacted with: " + interactable.name);

                /*
                 * PLEASE READ ME FIRST
                 * Here we can have the logic to grab an item,
                 * open doors, etc.
                 * Like interactable events kind of stuff.
                 */

                //NPC
                NPCInterectable interactableNPC = interactable.GetComponentInParent<NPCInterectable>();

                if (interactableNPC != null)
                {
                    interactableNPC.Interact();
                }

                else
                {
                    Debug.Log("This interable doesn't have the NPC component.");
                }
            }

            if (speechBubbleUI != null)
            {
                if (speechBubbleUI.isSpeechBubbleActive == true)
                {
                    if (Input.GetKeyDown(advanceDialogue))
                    {
                        speechBubbleUI.ShowNextSpeechBubble();
                    }
                    return;
                }
            }
        }

        public bool isDialogueOpen()
        {
            if (dialogueUI != null)
            {
                if (dialogueUI.IsDialogueOpen() == true)
                {
                    return true;
                }
            }

            return false;
        }

        public InteractableInfo GetInteractableObject()
        {
            Collider[] nearbyObjects = Physics.OverlapSphere(transform.position, interactionRange);

            InteractableInfo closestInteractable = null;
            float closestDistance = interactionRange;

            foreach (Collider objects in nearbyObjects)
            {

                InteractableInfo info = objects.GetComponentInParent<InteractableInfo>();

                if (info != null)
                {
                    if (objects.CompareTag("Interactable"))
                    {
                        float distance = Vector3.Distance(transform.position, objects.ClosestPoint(transform.position));

                        if (distance <= closestDistance)
                        {
                            closestDistance = distance;
                            closestInteractable = info;
                        }
                    }
                }
            }

            return closestInteractable;
        }
    }
}
