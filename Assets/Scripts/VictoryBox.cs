using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryBox : MonoBehaviour
{
    [SerializeField] GameObject VictoryObject;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerHitbox"))
        {
            StartCoroutine(Win());
        }
    }

    IEnumerator Win()
    {
        VictoryObject.SetActive(true);
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene("MainMenu");
    }
}
