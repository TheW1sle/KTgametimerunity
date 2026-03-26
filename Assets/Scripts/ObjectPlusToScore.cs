using System.Threading;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ObjectPlusToScore : MonoBehaviour
{
    [SerializeField] private Button _enemy;
    [SerializeField] private Canvas myCanvas;
    [SerializeField] private RectTransform _enemyTransform;
    public TMP_Text ScoreText;
    public int Score = 0;
    public Vector2 random = new Vector2(-530, 530);
    void Start()
    {
        _enemy.onClick.AddListener(AddScore);
    }
    void Update()
    {
        ScoreText.text = $"{Score} очков"; 
    }
    void AddScore()
    {
        Score++;
        SetRandomEnemyPos();
        
    }
       

    private void SetRandomEnemyPos()
    {
        RectTransform canvasRect = myCanvas.GetComponent<RectTransform>();
        float width = canvasRect.rect.width;
        float height = canvasRect.rect.height;

        float randomX = Random.Range(-width / 2f, width / 2f);
        float randomY = Random.Range(-height / 2f, height / 2f);
        _enemyTransform.anchoredPosition = new Vector2(randomX, randomY);
    }
}
