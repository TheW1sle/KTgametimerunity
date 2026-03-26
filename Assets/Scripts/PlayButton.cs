using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;
public class PlayButton : MonoBehaviour
{
    [SerializeField]
    public Canvas gameCanvas;
    [SerializeField]
    public Canvas menuCanvas;
    public Button playButton;
    public Button backButton;
    void StartGame()
    {
        menuCanvas.gameObject.SetActive(false);
        gameCanvas.gameObject.SetActive(true);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        backButton.onClick.AddListener(ShowMenu);
        playButton.onClick.AddListener(StartGame);
    }
    void ShowMenu()
    {
        menuCanvas.gameObject.SetActive(true);
        gameCanvas.gameObject.SetActive(false);
    }

}
