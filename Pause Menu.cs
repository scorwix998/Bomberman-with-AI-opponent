using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;
    [SerializeField] GameObject player;
    AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void ResumeGame() 
    {
        audioSource.Play();
        pauseMenu.SetActive(false);
        player.GetComponent<PlayerMovement>().isPaused = false;
    }

    public void BackToMainMenu()
    {
        StartCoroutine(ClickTimer());       
    }

    public void PlayAgain()
    {
        audioSource.Play();
        StartCoroutine(ClickTimer());
        SceneManager.LoadScene(1);
    }

    IEnumerator ClickTimer() 
    {
        audioSource.Play();
        if (player != null)
        {
            player.GetComponent<PlayerMovement>().isPaused = false;
        }
        yield return new WaitForSeconds(0.4f);
        SceneManager.LoadScene(0);
    }
}
