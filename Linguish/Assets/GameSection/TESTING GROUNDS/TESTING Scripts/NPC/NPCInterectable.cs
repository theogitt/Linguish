using System;
using Unity.VisualScripting;
using UnityEngine;

namespace Game.Testing
{
    public class NPCInterectable : MonoBehaviour
    {

        public NPCDataSO Data;

        [SerializeField] private DialogueUI dialogueUI;

        [SerializeField] private SpeechBubbleUI speechBubbleUI;
        [SerializeField] private Transform speechBubblePoint;
        [SerializeField] private Transform ripplePoint;
        //Only used if there is a quest
        private bool givenQuest = false;

        // private bool isTalking = false;


        void Start()
        {
            if (dialogueUI == null)
            {
                dialogueUI = FindAnyObjectByType<DialogueUI>();
            }

            if (speechBubbleUI == null)
            {
                speechBubbleUI = FindAnyObjectByType<SpeechBubbleUI>();
            }
        }

        public void Interact()
        {
            if (Data == null)
            {
                Debug.LogWarning("NPCInteractable: NPC Data is not assigned for " + gameObject.name);
                return;
            }

            // if (!string.IsNullOrWhiteSpace(Data.npcDialogue))
            // {
            //     if (dialogueUI != null)
            //     {
            //         dialogueUI.ShowDialogue(
            //             Data.npcName,
            //             Data.npcDialogue
            //         );
            //     }

            //     return;
            // }

            if (Data.npcSpeechBubble != null)
            {
                if (Data.npcSpeechBubble.Length > 0)
                {
                    if (speechBubbleUI != null)
                    {
                        speechBubbleUI.StartSpeechBubbleSequence(Data, speechBubblePoint, ripplePoint);
                        if (!givenQuest)
                        {
                            GetComponent<QuestAssigner>().assignQuest();
                            this.givenQuest = true;
                        } 
                    }
                }
            }
        }
    }
}