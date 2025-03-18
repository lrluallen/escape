using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;

public class PageHandler : MonoBehaviour
{
    public Text J_Text;
    public GameObject nextB;
    public GameObject prevB;

    int index;
    int page;

    // Start is called before the first frame update
    void Start()
    {
        index = GameManager.Instance.currIndex;
        page = GameManager.Instance.unlocked[index];
        J_Text.text = GameManager.Instance.entries[page].text;
        CheckButtons();
    }

    // Turns to next or previous page
    public void PageTurn(int dir)
    {
        index += dir;
        if (index >= 0 && index < GameManager.Instance.unlocked.Count)
        {
            page = GameManager.Instance.unlocked[index];
            J_Text.text = GameManager.Instance.entries[page].text;
        }
        else
            index -= dir;
        GameManager.Instance.currIndex = index;
        CheckButtons();
    }

    // Checks to see if pages have been unlocked
    // And enabled buttons to turn to them if so
    public void CheckButtons()
    {
        if (page > 0)
            prevB.SetActive(true);
        else
            prevB.SetActive(false);
        if (page < GameManager.Instance.unlocked[GameManager.Instance.unlocked.Count - 1])
            nextB.SetActive(true);
        else
            nextB.SetActive(false);
        index = GameManager.Instance.unlocked.IndexOf(page);
    }
}
