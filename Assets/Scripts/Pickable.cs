using UnityEngine;

public enum PickableType
{
    Item1 = 0,
    Item2 = 1,
    Item3 = 2
}
public class Pickable : MonoBehaviour
{
    [SerializeField] SpriteRenderer spriteRenderer;
    public PickableType type = PickableType.Item1;
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerHitbox"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            SoundManager.Instance.PlaySfx("PickItem");
            player.Resources[(int)type] = true;
            spriteRenderer.color = Color.white;
            Destroy(gameObject);
        }
    }
}
