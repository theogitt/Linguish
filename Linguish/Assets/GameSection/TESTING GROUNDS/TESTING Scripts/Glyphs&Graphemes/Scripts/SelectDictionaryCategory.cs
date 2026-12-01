using UnityEngine;

public class SelectDictionaryCategory : MonoBehaviour
{
    [SerializeField] private WordCategory wordCategory;

    public void selectWordCategory() => FindAnyObjectByType<GraphemeDictionary>().populateDictionary(wordCategory);
}
