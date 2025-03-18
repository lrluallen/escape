using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.Characters.FirstPerson;

public class canvasControl : MonoBehaviour
{
    public CanvasGroup[] groups;
    int length;
    private FirstPersonController fpsController;
    private bool isAnyUIOpen = false;

    public void Awake()
    {
        // Get reference to the FirstPersonController
        var player = GameObject.FindGameObjectWithTag("Player");
        fpsController = player.GetComponent<FirstPersonController>();

        // Make sure all canvas start invisible
        length = groups.Length;
        for (int i = 0; i < length; ++i)
        {
            groups[i].alpha = 0f;
            groups[i].interactable = false;
            groups[i].blocksRaycasts = false;
        }
        
        // Start with cursor locked (no UI open)
        if (fpsController != null)
        {
            fpsController.SetMouseLock(true);
        }
    }

    public void ToggleHandler(CanvasGroup cGrp)
    {
        // Toggle desired group, and make sure rest are off
        for (int i = 0; i < length; ++i)
        {
            if (groups[i].alpha == 1 || groups[i] == cGrp)
            {
                ToggleGroup(groups[i]);
            }
        }

        // Check if any UI is now open
        isAnyUIOpen = false;
        for (int i = 0; i < length; ++i)
        {
            if (groups[i].alpha == 1)
            {
                isAnyUIOpen = true;
                break;
            }
        }

        // When UI is open: cursor should be visible (not locked)
        // When UI is closed: cursor should be locked (not visible)
        if (fpsController != null)
        {
            fpsController.SetMouseLock(!isAnyUIOpen);
        }
    }

    void ToggleGroup(CanvasGroup cGrp)
    {
        cGrp.alpha = (cGrp.alpha + 1) % 2;
        cGrp.interactable = !cGrp.interactable;
        cGrp.blocksRaycasts = !cGrp.blocksRaycasts;
    }

    public bool IsUIOpen()
    {
        return isAnyUIOpen;
    }
}