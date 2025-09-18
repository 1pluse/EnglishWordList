using TMPro;
using UnityEngine;
using System;

public class MaimnUiManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI CurrentDate;

    private void Update()
    {
        CurrentDate.text = DateTime.Now.ToString("yyyy / MM / dd");
    }
}
