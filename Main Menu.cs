using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    
    // Start is called before the first frame update
    [SerializeField] GameObject controlScreen;
    [SerializeField] GameObject mainMenuScreen;
    [SerializeField] GameObject buttonClick;
    AudioSource audioSource;
    [SerializeField] AudioClip clip;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void Play() 
    {
        audioSource.clip = clip;
        audioSource.Play();
        buttonClick.GetComponent<AudioSource>().Play();
        StartCoroutine(ClickTimer());
        StartCoroutine(PlayTimer());
    }

    public void Exit() 
    {
        buttonClick.GetComponent<AudioSource>().Play();
        StartCoroutine(ClickTimer());
        Application.Quit();
    }

    IEnumerator PlayTimer() {
        mainMenuScreen.SetActive(false);
        controlScreen.SetActive(true);
        yield return new WaitForSeconds(3.2f);
        SceneManager.LoadScene(1);
    }

    IEnumerator ClickTimer()
    {
        yield return new WaitForSeconds(0.5f);
       
    }
}
