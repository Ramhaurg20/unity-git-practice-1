using UnityEngine;

public class EnemyBullet2 : MonoBehaviour
{
    [Header("탄환 설정")]
    public float speed = 12f;
    public int damage = 1;
    public float lifeTime = 4f;
    public float destroyY = -6.5f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void FixedUpdate()
    {
        Vector2 downVelocity = Vector2.down * speed;

        if (rb != null)
        {
            rb.linearVelocity = downVelocity;
        }
        else
        {
            transform.position += (Vector3)(downVelocity * Time.fixedDeltaTime);
        }
    }

    private void Update()
    {
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // 플레이어 체력 처리 스크립트가 있다면 여기서 호출하세요.
            Destroy(gameObject);
        }
    }
}