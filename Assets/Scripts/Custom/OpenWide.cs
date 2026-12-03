using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OpenWide : MonoBehaviour
{
    public int openwide;
    private Game game;
    public Text buttonText;
    public string newButtonText = "";
    public Wide wide;
    [SerializeField] private Button buttonA; // 在Inspector中关联按钮A
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        game = Game.Instance;
        Variable<bool> isInGame2 = game.isInGame;
        isInGame2.OnChange = (Variable<bool>.OnChangeDelegate)Delegate.Combine(isInGame2.OnChange, (Variable<bool>.OnChangeDelegate)delegate (bool isInGame)
        {
            if (!isInGame)
            {
                buttonA.gameObject.SetActive(true);
            }
            else
            {
                buttonA.gameObject.SetActive(false);
            }
        });
    }

    public void OnButtonClick()
    {
        if (openwide == 0)
        {
            newButtonText = "开启宽体";
            buttonText.text = newButtonText;
            openwide = 1;
            wide.iswide = 0;

        }
        else
        {
            newButtonText = "关闭宽体";
            buttonText.text = newButtonText;
            openwide = 0;
            wide.iswide = 1;
        }
        wide.CheckWide();
    }
}
