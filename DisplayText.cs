using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DisplayText : MonoBehaviour
{
    public Text text;
    public InputField display;

    private void Start()
    {
        text.text = PlayerPrefs.GetString("user_name");
    }

    public void Create()
    {
        text.text = display.text;
        PlayerPrefs.SetString("user_name", text.text);
        PlayerPrefs.Save();
    }
}
