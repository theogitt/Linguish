using System.Collections.Generic;
using UnityEngine;

public class QuestAssigner : MonoBehaviour
{
    [SerializeField] private List<Quest> quests = new List<Quest>();
    private Queue<Quest> questQueue = new Queue<Quest>();

    private void Start()
    {
        foreach(Quest quest in quests)
        {
            questQueue.Enqueue(quest);
        }
    }

    public void assignQuest()
    {
        if(questQueue.Count <= 0) return;
        FindAnyObjectByType<QuestHandler>().giveQuest(questQueue.Dequeue());
    }
}
