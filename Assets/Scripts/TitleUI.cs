using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitleUI : MonoBehaviour
{
    public Button startBtn;
    void Start()
    {
        startBtn.onClick.AddListener(MoveScene);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void MoveScene()
    {
        SceneManager.LoadScene("InGame");
    }
}
