using System;
using TMPro;
using UnityEngine;

public class ScrollViewSonucRowUI : MonoBehaviour
{
    [Header("Satır Elemanları")]
    public TextMeshProUGUI idText;
    public TextMeshProUGUI tempText;

    public void SatiriKur(string id, string sicaklik)
    {
        idText.text = id;
        tempText.text = sicaklik;
    }
}
