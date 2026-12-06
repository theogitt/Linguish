using UnityEngine;


namespace Game.Testing
{
    [CreateAssetMenu(fileName = "NPCData_TESTING", menuName = "Scriptable Objects/NPCData_TESTING")]


    public class NPCDataSO : ScriptableObject
    {
        public string npcName;
        public string npcDescription;
        public string npcRole;
        public string npcSociety;
        public Sprite npcImage;

        [TextArea(3, 10)]
        public string npcDialogue;

        [TextArea(2, 5)]
        public string[] npcSpeechBubble;

        [TextArea(2, 5)]
        public string[] npcConditionalSpeechBubble;
    }

}
