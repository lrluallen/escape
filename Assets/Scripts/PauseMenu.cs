using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuUI;
    public Text sensitivityText;
    public int increment = 5;
    private bool isMenuActive = false;

    private void Start()
    {
        sensitivityText.text = "Mouse Sensitivity: " + GameManager.Instance.sensitivity.ToString();
        pauseMenuUI.SetActive(false);
        isMenuActive = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (isMenuActive)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void ReduceSensitivity()
    {
        if(GameManager.Instance.sensitivity > 0)
        {
            GameManager.Instance.sensitivity -= increment;
            sensitivityText.text = "Mouse Sensitivity: " + GameManager.Instance.sensitivity.ToString();
        }
    }

    public void AddSensitivity()
    {
        GameManager.Instance.sensitivity += increment;
        sensitivityText.text = "Mouse Sensitivity: " + GameManager.Instance.sensitivity.ToString();
    }

    public void ResumeGame()
    {
        isMenuActive = false;
        pauseMenuUI.SetActive(false);
        
        // Lock cursor when resuming
        var player = GameObject.FindGameObjectWithTag("Player");
        var fpsController = player.GetComponent<UnityStandardAssets.Characters.FirstPerson.FirstPersonController>();
        if (fpsController != null)
        {
            fpsController.SetMouseLock(true);
        }
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game Now... So long, and thanks for all the fish!");
        Application.Quit();
    }

    public void PauseGame()
    {
        isMenuActive = true;
        Time.timeScale = 0f;
        pauseMenuUI.SetActive(true);
        
        // Unlock cursor when pausing
        var player = GameObject.FindGameObjectWithTag("Player");
        var fpsController = player.GetComponent<UnityStandardAssets.Characters.FirstPerson.FirstPersonController>();
        if (fpsController != null)
        {
            fpsController.SetMouseLock(false);
        }
    }

    public bool IsMenuActive()
    {
        return isMenuActive;
    }
}
