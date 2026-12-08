using UnityEngine;

[CreateAssetMenu(fileName = "Quest", menuName = "Linguish/Quest")]
public class Quest : ScriptableObject
{
    public string questName;
    public string questDescription;
    public QuestType questType;
    public Collectble[] requiredObjects;
    public Word requiredWordToCraft;
    public Word dictionaryUnlock;
}

public enum QuestType
{
    Collection,
    WordCrafting
}
