using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

public class SettingToGame : MonoBehaviour
{
    [SerializeField]
    public Canvas gameCanvas;
    [SerializeField]
    public Canvas menuCanvas;
    [SerializeField]
    public Canvas SettingsCanvas;
    public Button ExitButton;
    public Button SettingsButton;
    void SettingsOn()
    {
        menuCanvas.gameObject.SetActive(false);
        gameCanvas.gameObject.SetActive(false);
        SettingsCanvas.gameObject.SetActive(true);
    }
    void BackToMenu()
    {
        menuCanvas.gameObject.SetActive(false);
        gameCanvas.gameObject.SetActive(true);
        SettingsCanvas.gameObject.SetActive(false);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ExitButton.onClick.AddListener(BackToMenu);
        SettingsButton.onClick.AddListener(SettingsOn);
    }

}