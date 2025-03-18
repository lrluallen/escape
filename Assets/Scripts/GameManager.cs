using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        // Singleton pattern setup
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            // Initialize game state
            unlocked.Add(0);
            UnityEngine.SceneManagement.SceneManager.LoadScene(1);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Mouse sensitivity
    public int sensitivity = 100;

    // Base speeds for speed runs
    public int[] speeds = {600, 300, 210};
    // For indexing speeds
    public int currentLevel = 0;
    // For restting index
    public int levelCount = 3;

    // Journal entry text
    public TextAsset[] entries;

    // Is journal unlocked
    public bool journal = false;
    bool jState;

    // Current index of unlocked for page being read
    public int currIndex = 0;

    // Which entries have been unlocked
    public List<int> unlocked = new List<int>();
    List<int> uState;

    // Inventory cap
    public int inCap = 9;

    // Inventory
    public InventorySlot[] slots;

    // Checks if player is in build area
    public bool isin = false;

    // Build area player is in
    public Build builder;

    // Call at start of each level to update restart point
    public void UpdateState()
    {
        jState = journal;
        uState = new List<int>(unlocked);
    }

    // Called at the end of the level to reset progress
    public void ClearProgress(bool full = false)
    {
        if (full) // Full reset
        {
            journal = false;
            unlocked = new List<int>(uState);
        }
        else // Level reset
            journal = jState;
        currIndex = 0;
    }
}
