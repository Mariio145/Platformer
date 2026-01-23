using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    void Start()
    {
        SoundManager.Instance.PlayMusic("MainMenu");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Play()
    {
        SoundManager.Instance.PlaySfx("Button");
        StartCoroutine(StartGame());
    }

    // Update is called once per frame
    public void Exit()
    {
        SoundManager.Instance.PlaySfx("Button");
        StartCoroutine(ExitGame());
    }

    IEnumerator StartGame()
    {
        yield return new WaitForSeconds(0.5f);
        SoundManager.Instance.StopMusic();
        SceneManager.LoadScene("Gameplay");
    }

    IEnumerator ExitGame()
    {
        yield return new WaitForSeconds(0.5f);
        Application.Quit();
    }
}
