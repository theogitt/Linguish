using UnityEngine;
using UnityEngine.UIElements;

public class DropdownMenuControls : MonoBehaviour
{
    private Button dictionaryButton;

    void Start()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        dictionaryButton = root.Q<Button>("dictionaryButton");
        dictionaryButton.RegisterCallback<ClickEvent>(OnDictionaryClicked);
    }

    private void OnDictionaryClicked(ClickEvent clickEvent)
    {
        Debug.Log("clicked");
        FindAnyObjectByType<GraphemeDictionary>().toggleVisibility();
    }
}
