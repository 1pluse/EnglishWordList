using Unity.VisualScripting;
using UnityEngine;

public class ButtonEvent : MonoBehaviour
{
    [SerializeField] Transform ParentObject;
    [SerializeField] GameObject CreateObject;
    [SerializeField] GameObject WordsPanel;
    private void Start()
    {
        WordsPanel.SetActive(false);
    }

    public void OnCreateList()
    {
        GameObject CreatedList = Instantiate(CreateObject,ParentObject.transform);
        WordInform newWord = new WordInform();
    }

    public void OnClickWordList()
    {
        WordsPanel.SetActive(true);
    }
}
