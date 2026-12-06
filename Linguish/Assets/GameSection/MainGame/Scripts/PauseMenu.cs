using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    private UIDocument document;
    private Button exitTitle;
    private Button quitGame;
    private Button settings;
    private Button exitMenu;
    private bool isPaused = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //onStart hide pause menu
        document = GetComponent<UIDocument>();
        document.rootVisualElement.style.display = DisplayStyle.None;

        exitTitle = document.rootVisualElement.Q("exitTitleButton") as Button;
        exitMenu = document.rootVisualElement.Q("exitMenuButton") as Button;
        quitGame = document.rootVisualElement.Q("quitGameButton") as Button;
        settings = document.rootVisualElement.Q("settingsButton") as Button;
        
        exitTitle.RegisterCallback<ClickEvent>(OnExitToTitle);
        exitMenu.RegisterCallback<ClickEvent>(OnExitMenu);
        quitGame.RegisterCallback<ClickEvent>(OnQuitGame);
        settings.RegisterCallback<ClickEvent>(OnSettings);

    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)){
            isPaused = !isPaused;
            if (isPaused == true)
            {
                document.rootVisualElement.style.display = DisplayStyle.None;
                Time.timeScale = 1.0f;
            }
            else
            {
                document.rootVisualElement.style.display = DisplayStyle.Flex;
                Time.timeScale = 0;
            }
        }
        
    }


    private void OnExitToTitle(ClickEvent evt)
    {
        //change scene to title
        SceneManager.LoadScene(0);
    }

    private void OnExitMenu(ClickEvent evt)
    {
        //disable pause
        Time.timeScale = 1.0f;
        document.rootVisualElement.style.display = DisplayStyle.None;

    }

    private void OnQuitGame(ClickEvent evt) {
        //quit game
        Application.Quit();
    }
        
        private void OnSettings(ClickEvent evt)
    {
        //change visibility of settings
    }
}

