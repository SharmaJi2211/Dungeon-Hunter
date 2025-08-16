using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSession : MonoBehaviour
{
    [SerializeField] int totalPlayerLives = 3;
    [SerializeField] int totalScore = 0;
    [SerializeField] TextMeshProUGUI lives;
    [SerializeField] TextMeshProUGUI GUItotalscore;

    void Awake()
    {
        int numGameSessions = FindObjectsOfType<GameSession>().Length;
        if (numGameSessions > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    void Start() //
    {
        lives.text = totalPlayerLives.ToString();
        GUItotalscore.text = totalScore.ToString();
    }

    void Update()
    {
        GUItotalscore.text = totalScore.ToString();
    }

    public IEnumerator PlayerDeathProcess()
    {
        yield return new WaitForSecondsRealtime(2);
        if (totalPlayerLives > 1)
        {
            takeLives();
        }
        else 
        {
            ReloadGame();
        }
    }

    void ReloadGame()
    {
        FindFirstObjectByType<ScenePersist>().SceneReload();
        SceneManager.LoadScene(0);
        Destroy(gameObject);
    }

    void takeLives()
    {
        totalPlayerLives --;
        lives.text = totalPlayerLives.ToString(); //
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void setScore(int score)
    {
        totalScore += score;
    }
}
