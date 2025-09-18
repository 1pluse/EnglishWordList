using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;

[System.Serializable]
public class WordInform
{
    string Word;
    string Meaning;
}

[System.Serializable]
public class WordList
{
    public List<WordInform> wordlist = new List<WordInform>();
}

public class DataManager : MonoBehaviour
{
    static public DataManager instance;
    public WordList wordList = new WordList();
    string path;
    string filename = "save.json";
    private void Awake()
    {
        instance = this;
        path  = Application.persistentDataPath + "/";
    }

    private void Start()
    {
        LoadData();
    }

    public void SaveData()
    {
        string data = JsonUtility.ToJson(wordList ,true);
        File.WriteAllText(path + filename, data);
    }

    public void LoadData() 
    { 
        string fullpath = path + filename;
        if (File.Exists(fullpath))
        {
            string date = File.ReadAllText(path + filename);
            wordList = JsonUtility.FromJson<WordList>(date);
        }
        else
        {
            wordList = new WordList();
        }
    }
}   
