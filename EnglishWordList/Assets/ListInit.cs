using UnityEngine;

public class ListInit : MonoBehaviour
{
    void Start()
    {
        transform.parent = ButtonEvent.instance.ParentObject.transform;
    }
}
