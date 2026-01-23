using TMPro;
using UnityEngine;

public class TutorialBox : MonoBehaviour
{
    [SerializeField] Transform tutorialPosition;
    [SerializeField] GameObject tutorialObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
        tutorialObject.transform.parent = tutorialPosition;
        tutorialObject.transform.localPosition = Vector3.zero;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerHitbox"))
        {
            tutorialObject.SetActive(true);
        }
    }


    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("PlayerHitbox"))
        {
            tutorialObject.SetActive(false);
        }
    }
}
