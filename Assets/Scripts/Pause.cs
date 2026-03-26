using UnityEngine;
using UnityEngine.UI;

public class Pause : MonoBehaviour
{
    [SerializeField]
    public Canvas gameCanvas;
    [SerializeField]
    public Canvas PauseCanvas;
    public Button ExitPauseButton;
    public Button PauseButton;
    void Start()
    {
        ExitPauseButton.onClick.AddListener(PauseOff);
        PauseButton.onClick.AddListener(PauseOn);
    }
    void PauseOn()
    {
        gameCanvas.gameObject.SetActive(false);
        PauseCanvas.gameObject.SetActive(true);
    }
    void PauseOff()
    {
        gameCanvas.gameObject.SetActive(true);
        PauseCanvas.gameObject.SetActive(false);
    }
}
