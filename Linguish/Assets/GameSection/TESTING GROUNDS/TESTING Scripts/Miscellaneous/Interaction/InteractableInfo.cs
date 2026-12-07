using UnityEngine;
//Change to Game.Main for all
namespace Game.Testing
{
    public class InteractableInfo : MonoBehaviour
    {
        public InteractableSO interactableData;
        public NPCDataSO npcData;
        public NPCInterectable npcInteractable;

        public Transform interactionHelper;

        void Start()
        {

            if (npcInteractable == null)
            {
                Debug.LogWarning("NPC Interactable is not assigned for " + gameObject.name + ". Prob forgot to assign it. Attempting to find it on the same GameObject.");

                npcInteractable = GetComponent<NPCInterectable>();

                if (npcInteractable != null)
                {
                    Debug.Log("Found NPC Interactable on " + gameObject.name);
                }
                else
                {
                    Debug.LogWarning("GG go next. Could not find NPC Interactable on " + gameObject.name);
                }
            }
            else
            {
                npcData = npcInteractable.Data;

                if (npcData == null)
                {
                    Debug.LogWarning("NPC Data is not assigned for " + gameObject.name);
                }
            }

        }

        public string GetInteractableName()
        {
            if (interactableData != null)
            {
                if (interactableData.interactableType == InteractableType.NPC)
                {
                    if (!string.IsNullOrEmpty(npcData.npcName))
                    {
                        return npcData.npcName;
                    }

                    else
                    {
                        Debug.LogWarning("NPC Name is not assigned for " + gameObject.name);
                    }
                }
            }

            return gameObject.name;
        }
    }
}