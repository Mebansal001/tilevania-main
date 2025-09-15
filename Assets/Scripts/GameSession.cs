using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameSession : MonoBehaviour
{
    [SerializeField] public int playerLives = 3;
    [SerializeField] int score = 0;
    [SerializeField] TextMeshProUGUI livesText;
    [SerializeField] TextMeshProUGUI scoreText;
    public bool abc;
    //public GameManagerScript gameManagerr;
    void Awake()
    {
        int numGameSessions = FindObjectsOfType<GameSession>().Length;
        if(numGameSessions > 1){
            Destroy(gameObject);
        }
        else{
            DontDestroyOnLoad(gameObject);
        }
    }

    void Start() {
        livesText.text = playerLives.ToString();
        scoreText.text = score.ToString();
    }
    public void processPlayerDeath(){
        if(playerLives>1){
            TakeLife();
        }
        else{
            
            ResetGameSessions();
        }
    }

    public void addToScore(int pointToAdd){
        score+=pointToAdd;
        scoreText.text = score.ToString();

    }

    void TakeLife()
    {
        playerLives--;
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
        livesText.text = playerLives.ToString();
    }

    void ResetGameSessions(){
        
        FindObjectOfType<ScenePersist>().ResetScenePersist();
        abc = true;
        // SceneManager.LoadScene(0);
        Destroy(gameObject);
        
    }
}
