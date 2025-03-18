using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HighScore : MonoBehaviour
{
    public Text speedsText;

    // Start is called before the first frame update
    void Start()
    {
        if (GameManager.Instance == null) {
            Debug.LogError("No GameManager instance found!");
            return;
        }

        string speedVals = "Top Speeds:\n";
        for (int i = 0; i < GameManager.Instance.speeds.Length; ++i)
        {
            speedVals += string.Format("Level {0} | {1:D2}:{2:D2} |\n", i, GameManager.Instance.speeds[i]/60, GameManager.Instance.speeds[i] % 60);
        }
        speedsText.text = speedVals;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
