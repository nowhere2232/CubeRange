using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public TMP_Text scoreText;
    public TMP_Text doneText;
    public int totalTargets = 8;
    private int hitCount = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        doneText.gameObject.SetActive(false);
        UpdateScoreText();
    }

    public void AddScore()
    {
        hitCount++;
        UpdateScoreText();
        if (hitCount >= totalTargets)
        {
            doneText.gameObject.SetActive(true);
        }
    }

    void UpdateScoreText()
    {
        scoreText.text = "Сбито: " + hitCount + "/" + totalTargets;
    }
}
