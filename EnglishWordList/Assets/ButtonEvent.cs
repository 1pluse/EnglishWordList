using UnityEngine;

public class ButtonEvent : MonoBehaviour
{
    static public ButtonEvent instance;
    public GameObject ParentObject;
    [SerializeField] GameObject CreateObject;

    private void Awake()
    {
        instance = this;
    }
    public void OnCreateList()
    {
        Instantiate(CreateObject,ParentObject.transform);
    }
}
