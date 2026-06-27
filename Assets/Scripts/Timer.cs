using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [SerializeField] private int timerCount;
    [SerializeField] private Text timerText;
    private int timerValue;

    void Start()
    {

    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.T))
        {
            StartCoroutine(StartTimer());
            UpdateTimerText();
        }

        if(Input.GetKeyDown(KeyCode.R))
        {
            timerValue = 0;
            timerText.text = "Press T to start";
        }
    }

    void UpdateTimerText()
    {
        timerText.text = timerValue.ToString();
    }

    IEnumerator StartTimer()
    {
        yield return new WaitForSeconds(1f);
        
        for(int i = 0; i < timerCount; i++)
        {
            timerValue++;
            UpdateTimerText();
            yield return new WaitForSeconds(1f);
        }

        timerText.text = "Press R to reload";
    }
}
