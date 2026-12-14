using UnityEngine;

public class Enemy2 : Enemy
{
    [Header("이동 설정")]
    public float downSpeed = 3.0f;        // 아래 방향 직선 이동 속도

    [Header("화면 밖 삭제")]
    public float destroyY = -6f;

    private Rigidbody2D rb;

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        Move();
    }

    public override void move()
    {
        Move();
    }

    private void Move()
    {
        Vector2 targetVelocity = new Vector2(0f, -downSpeed);

        if (rb != null)
        {
            rb.linearVelocity = targetVelocity;
        }
        else
        {
            transform.position += (Vector3)(targetVelocity * Time.fixedDeltaTime);
        }
    }
}