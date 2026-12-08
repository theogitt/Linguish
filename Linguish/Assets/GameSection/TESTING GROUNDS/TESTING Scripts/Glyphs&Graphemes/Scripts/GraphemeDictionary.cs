using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GraphemeDictionary : MonoBehaviour
{
    [SerializeField] private int unlockableGraphemeCount = 16;
    [SerializeField] private List<Word> unlockedGraphemes = new List<Word>();
    [SerializeField] private Word nullGrapheme;

    [Header("Selected Grapheme Display")]
    [SerializeField] private Image displayImage;
    [SerializeField] private TextMeshProUGUI symbolText;
    [SerializeField] private TextMeshProUGUI displayText;
    [SerializeField] private WordCategory currentCategory = WordCategory.Noun;
    private Word[] wordsOfCategory;
    private bool isShowing = true;
    public List<Word> UnlockedGraphemes
    {
        get {return this.unlockedGraphemes;}
    }
    public void unlockGrapheme(Word word)
    {
        if(unlockedGraphemes.Contains(word)) return;
        else unlockedGraphemes.Add(word);
        
    }

    public override string ToString()
    {
        StringBuilder returnString = new StringBuilder();

        foreach(Word g in unlockedGraphemes)
            returnString.Append(g.wordMeaning + "\n");
        
        return returnString.ToString();
    }
    private void Start()
    {
        toggleVisibility();
    }

    public void changeCategory(WordCategory wordCategory)
    {
        this.currentCategory = wordCategory;
        if(this.isShowing) populateDictionary(this.currentCategory);
    }

    public void toggleVisibility()
    {
        if (isShowing)
            transform.GetChild(0).gameObject.SetActive(false);
        else
        {
            transform.GetChild(0).gameObject.SetActive(true);
            populateDictionary(currentCategory);
        }
        this.isShowing = !this.isShowing;
    }

    public void populateDictionary(WordCategory wordCategory)
    {
        GlyphDictionaryIcon[] icons = GetComponentsInChildren<GlyphDictionaryIcon>();
        wordsOfCategory = getCategoryCount(wordCategory).ToArray();
        for(int i = 0; i < wordsOfCategory.Length; i++)
        {
            icons[i].setVisual(wordsOfCategory[i]);
        }
        for(int i = wordsOfCategory.Length; i < icons.Length; i++)
        {
            icons[i].setVisual(nullGrapheme);
        }
    }

    public void displaySelectedGrapheme(int dictionarySelection)
    {
        this.displayImage.sprite = wordsOfCategory[dictionarySelection].wordImage;
        this.displayText.text = wordsOfCategory[dictionarySelection].wordMeaning;
        this.symbolText.text = wordsOfCategory[dictionarySelection].wordInLanguage;
    }

    private List<Word> getCategoryCount(WordCategory wordCategory)
    {
        List<Word> wordsOfCategory = new List<Word>();
        foreach(Word grapheme in unlockedGraphemes)
        {
            if(grapheme.wordCategory == wordCategory)
                wordsOfCategory.Add(grapheme);
        }

        return wordsOfCategory;
    }
}
