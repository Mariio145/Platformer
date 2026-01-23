using UnityEngine;
using UnityEngine.InputSystem;

public class Computer : MonoBehaviour
{
    [SerializeField] GameObject DoorToOpen;
    Animator anim;
    [SerializeField] bool finalDoor;

    void Start()
    {
        anim = GetComponent<Animator>();
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerHitbox"))
        {
            PlayerController controller = other.GetComponent<PlayerController>();
            if (finalDoor)
            {
                foreach (var itemPicked in controller.Resources)
                {
                    if (!itemPicked) return;
                }
            }
            controller.interact.action.started += OpenDoor;
            controller.LetInteract();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("PlayerHitbox"))
        {
            PlayerController controller = other.GetComponent<PlayerController>();
            controller.interact.action.started -= OpenDoor;
            controller.CancelInteract();
        }
    }
    
    void OpenDoor(InputAction.CallbackContext obj)
    {
        SoundManager.Instance.PlaySfx("OpenDoor", DoorToOpen.gameObject);
        anim.Play("Deactivated");
        DoorToOpen.GetComponent<Animator>().Play("Opening");
    }
}
