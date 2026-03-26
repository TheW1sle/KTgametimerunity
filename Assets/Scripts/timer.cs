using System;
using UnityEngine;
using TMPro;
using Unity.Mathematics;
using Microsoft.Unity.VisualStudio.Editor;

public class timer : MonoBehaviour
{
    [SerializeField]
    public float time = 0;
    public bool timerIsRunning = false;
    [SerializeField]
    private TMP_Text timerText;
    [SerializeField] public Canvas gameCanvas;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (timerIsRunning == true)
        {
            if (time > 0)
            {
                time -= Time.deltaTime;
                float minutes = math.floor(time/60);
                double seconds = math.floor(time - minutes*60);
                timerText.text = $"{minutes}  минут {seconds}  секунд";
            }
            else if (time == 0)
            {
                gameCanvas.gameObject.SetActive(true);
            }
        }
    }
    public void StartTimer()
    {
        timerIsRunning = true;
    }
    public void StopTimer()
    {
        timerIsRunning = false;
    }

}
