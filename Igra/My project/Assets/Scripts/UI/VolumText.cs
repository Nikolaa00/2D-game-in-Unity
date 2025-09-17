using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VolumeText : MonoBehaviour
{
    [SerializeField] private string volumeType;
    [SerializeField] private string textIntro;
    [SerializeField] private TMP_Text txt;

    private void Update()
    {
        UpdateText();
    }

    private void UpdateText()
    {
        float volumeValue = PlayerPrefs.GetFloat(volumeType) * 100;
        txt.text = textIntro + volumeValue.ToString("F0"); // format as integer
    }
}