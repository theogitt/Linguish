using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

public class QuestHandler : MonoBehaviour
{
    private Quest activeQuest;

    [SerializeField] private List<Collectble> playerInventory = new List<Collectble>();
    [SerializeField] GameObject craftingMenu;
    [SerializeField] Transform itemDisplayTransform;
    private bool wordQuestComplete = false;

    public void Awake()
    {
        FindAnyObjectByType<GlyphGrid>().phraseValidated += completeWordQuest;
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            this.playerInventory.Clear();
            this.displayItem(null);
        }
    }

    public void completeWordQuest(bool completed)
    {
        if(activeQuest.questType == QuestType.WordCrafting)
        {
            this.wordQuestComplete = completed;
        }
    }

    public void giveQuest(Quest quest)
    {
        this.activeQuest = quest;
        playerInventory.Clear();
        if(this.activeQuest.questType == QuestType.WordCrafting)
        {
            this.wordQuestComplete = false;
            StartCoroutine(openGrid(0f));
        }
    }

    public void debugCompletion(bool completed)
    {
        Debug.Log(completed);
        if(completed) craftingMenu.SetActive(false);
    }

    public bool checkQuestForCompletion()
    {
        if(this.activeQuest == null) return true;
        //Validation method for if the active quest is a collection style quest
        if(this.activeQuest.questType  == QuestType.Collection)
        {
            //Checks if the player inventory is missing any items and returns false if so
            foreach(Collectble collectible in activeQuest.requiredObjects)
            {
                if(!playerInventory.Contains(collectible)) return false;
            }
            //if the player isn't missing any items, clear their inventory and then return true
            return true;
        }
        //Valudation method for if the active quest is a word crafting style quest
        if(this.activeQuest.questType == QuestType.WordCrafting)
        {
            return this.wordQuestComplete;
        }
        return false;
    }

    private IEnumerator openGrid(float delay)
    {
        yield return new WaitForSeconds(delay);
        craftingMenu.SetActive(true);
        craftingMenu.GetComponentInChildren<GlyphGrid>().assignWord(this.activeQuest.requiredWordToCraft);
    }

    public void addToPlayerInventory(Collectble collectible, bool shouldClearInventory = true)
    {
        if(collectible == null) return;
        if(shouldClearInventory) this.playerInventory.Clear();
        this.playerInventory.Add(collectible);
    }

    public void giveQuestReward()
    {
        if(this.activeQuest.dictionaryUnlock != null) 
            FindAnyObjectByType<GraphemeDictionary>().unlockGrapheme(this.activeQuest.dictionaryUnlock);
    }

    public void displayItem(GameObject gameObject)
    {
        foreach(Transform transform in itemDisplayTransform)
            Destroy(transform.gameObject);
        
        if(gameObject == null) return;
        
        GameObject clone = Instantiate(gameObject, itemDisplayTransform.position,Quaternion.identity,itemDisplayTransform);
        Component[] cloneComponents = clone.GetComponentsInChildren<Component>(true);
        foreach(Component component in cloneComponents)
        {
            if(!(component is Transform) && !(component is MeshFilter) && !(component is MeshRenderer))
            Destroy(component);
        }
    }
}
