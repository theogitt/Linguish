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

        [Header("Speech Bubble/Dialogue UI")]
        [SerializeField] private DialogueUI dialogueUI;
        [SerializeField] private SpeechBubbleUI speechBubbleUI;
        [SerializeField] private float speechBubbleRange = 3f;
        private NPCInterectable currentSpeechBubbleNPC;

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

            // if (isDialogueOpen())
            // {
            //     if (Input.GetKeyDown(advanceDialogue))
            //     {
            //         dialogueUI.CloseDialogue();
            //     }

            //     return;
            // }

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

                    if (speechBubbleUI != null)
                    {
                        if (speechBubbleUI.isSpeechBubbleActive == true)
                        {
                            currentSpeechBubbleNPC = interactableNPC;
                        }
                    }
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
                        if (isSpeechBubbleNPCInRange() == true)
                        {
                            speechBubbleUI.ShowNextSpeechBubble();

                        }
                    }
                    return;
                }

                if (Input.GetKeyDown(KeyCode.Z))
                {
                    speechBubbleUI.CloseSpeechBubble();

                    currentSpeechBubbleNPC = null;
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

        public bool isSpeechBubbleNPCInRange()
        {
            if (currentSpeechBubbleNPC == null)
            {
                return false;
            }

            Collider[] nearbyObjects = Physics.OverlapSphere(transform.position, speechBubbleRange);

            foreach (Collider objects in nearbyObjects)
            {
                if (objects.CompareTag("Interactable"))
                {
                    NPCInterectable npc = objects.GetComponentInParent<NPCInterectable>();

                    if (npc == currentSpeechBubbleNPC)
                    {
                        return true;
                    }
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

//Please no one should change this code
        private void OnDrawGizmosSelected()
        {
            // Regular interaction range
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position,interactionRange);

            // Speech bubble advancement range
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position,speechBubbleRange);
        }
    }
}
