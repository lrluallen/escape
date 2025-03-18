using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemCollect : MonoBehaviour
{
    // Manager Script
    GameManager gmscr;
    // Item name
    public string Identity;
    // Source to play the sound
    public AudioSource soundSource;
    // Sounds
    public AudioClip pickUp;
    public AudioClip useWrong;
    // Item image
    public Sprite icon;
    // Don't Disable item when picked up?
    public bool disableOnCollect = true;

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            if(disableOnCollect)
                gameObject.SetActive(false);
            // Process the item directly using singleton
            other.GetComponent<ItemHandler>().processItem(Identity, this);
            if(pickUp)
                soundSource.PlayOneShot(pickUp, 1);
        }
    }

    public void UseItem()
    {
        // Check if player is in build area using singleton
        if (GameManager.Instance.isin)
        {
            if (!GameManager.Instance.builder.RemoveItem(this) && useWrong)
                soundSource.PlayOneShot(useWrong, 1);
        }
        else
        {
            if(useWrong)
                soundSource.PlayOneShot(useWrong, 1);
        }
    }
}
