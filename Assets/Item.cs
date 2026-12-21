using UnityEngine;

public class Item : MonoBehaviour
{
    public enum ItemType { Coin, Power, Boom }
    public ItemType type;
    public float moveSpeed = 2.5f;

    private Rigidbody2D rb;

    void Awake() => rb = GetComponent<Rigidbody2D>();

    void Start()
    {
        if (rb != null)
            rb.linearVelocity = Vector2.down * moveSpeed;
    }
} 