using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Yfix : MonoBehaviour
{
    public GameManagerScript gameovr;
    public GameObject gameovrUI;
    void Restart(){
        if(FindObjectOfType<GameSession>().abc == true){
            gameovrUI.SetActive(true);
        }
    }
    void Start()
    {

    }

    // Update is called once per frame
    public void Update()
    {
        Restart();
    }
}
