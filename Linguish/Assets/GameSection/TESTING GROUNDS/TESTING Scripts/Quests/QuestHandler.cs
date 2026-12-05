using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class QuestHandler : MonoBehaviour
{
    private Quest activeQuest;

    [SerializeField] private List<Collectble> playerInventory = new List<Collectble>();
    [SerializeField] GameObject craftingMenu;

    public void Awake()
    {
        FindAnyObjectByType<GlyphGrid>().phraseValidated += debugCompletion;
    }

    public void giveQuest(Quest quest)
    {
        this.activeQuest = quest;
        Debug.Log(quest.questDescription);
        if(this.activeQuest.questType == QuestType.WordCrafting)
        {
            craftingMenu.SetActive(true);
            craftingMenu.GetComponentInChildren<GlyphGrid>().assignWord(this.activeQuest.requiredWordToCraft);
        }
    }

    public void debugCompletion(bool completed)
    {
        Debug.Log(completed);
        if(completed) craftingMenu.SetActive(false);
    }

    public bool checkQuestForCompletion()
    {
        //Validation method for if the active quest is a collection style quest
        if(this.activeQuest.questType  == QuestType.Collection)
        {
            //Checks if the player inventory is missing any items and returns false if so
            foreach(Collectble collectible in activeQuest.requiredObjects)
            {
                if(!playerInventory.Contains(collectible)) return false;
            }
            //if the player isn't missing any items, clear their inventory and then return true
            playerInventory.Clear();
            return true;
        }
        //Valudation method for if the active quest is a word crafting style quest
        if(this.activeQuest.questType == QuestType.WordCrafting)
        {
            //return to this
        }
        return false;
    }

    public void addToPlayerInventory(Collectble collectible)
    {
        this.playerInventory.Add(collectible);
        Debug.Log(collectible.collectibleName);
        Debug.Log(checkQuestForCompletion());
    }
}
