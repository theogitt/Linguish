using UnityEngine;

public class CollectibleGiver : MonoBehaviour
{
    [SerializeField] private Collectble collectible;
    private bool hasGiven = false;

    public void givePlayerCollectible()
    {
        if(this.hasGiven) return;
        FindAnyObjectByType<QuestHandler>()?.addToPlayerInventory(collectible);        
        this.hasGiven = true;
    }
}
