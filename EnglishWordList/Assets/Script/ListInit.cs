using UnityEngine;
using System;
using TMPro;
public class ListInit : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI CreatedDate;
    void Start()
    {
        CreatedDate.text = DateTime.Now.ToString("yyyy-MM-dd");
    }
}
