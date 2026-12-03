using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Jetpack1 : MonoBehaviour
{
    public Game game;
    [SerializeField] private Button buttonA; // 在Inspector中关联按钮D
    public GameObject buttonB;

    // Start is called before the first frame update
    void Start()
    {
        buttonA.onClick.AddListener(UseJetpack);
    }

    // Update is called once per frame
    void Update()
    {
        if (buttonB != null && buttonB.activeSelf)
        {
            buttonA.gameObject.SetActive(false);
        }
        else 
        {
            buttonA.gameObject.SetActive(true);
        }
    }

    public void UseJetpack()
    {
        game.ActivateJetpack();
    }
}
