using UnityEngine;

public class EnemySideMover : Enemy
{
    [Header("이동 설정")]
    public float moveSpeed = 2.5f;   // 기본 스피드 (가로 스폰 시 -1 적용)
    public float minSpeed = 0.5f;    // 스피드가 0 이하로 내려가지 않도록 하한선
    public float destroyX = 6f;
    public float destroyY = -6f;

    [Header("가로 이동 시 회전 각도 (Z축)")]
    public float rightAngleZ = 90f;   // 오른쪽으로 갈 때 각도
    public float leftAngleZ = -90f;   // 왼쪽으로 갈 때 각도

    private Rigidbody2D rb;
    private Vector2 moveDirection = Vector2.down;
    private float currentSpeed;

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
        currentSpeed = moveSpeed;
    }

    public override void move()
    {
        Move();
    }

    // SpawnManager에서 호출: 가로 이동 여부, 방향, 스피드(-1 보정) 및 머리 방향 설정
    public void ConfigureMovement(Vector2 dir, bool isHorizontal)
    {
        moveDirection = dir.normalized;
        currentSpeed = isHorizontal ? Mathf.Max(minSpeed, moveSpeed - 1f) : moveSpeed;

        if (!isHorizontal)
        {
            transform.rotation = Quaternion.identity;
            return;
        }

        if (moveDirection.x > 0f)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, rightAngleZ);
        }
        else if (moveDirection.x < 0f)
        {
            transform.rotation = Quaternion.Euler(0f, 0f, leftAngleZ);
        }
    }

    private void Update()
    {
        if (transform.position.y < destroyY || Mathf.Abs(transform.position.x) > destroyX)
        {
            Destroy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        Vector2 nextPos = rb.position + moveDirection * currentSpeed * Time.fixedDeltaTime;

        if (rb != null)
        {
            rb.MovePosition(nextPos);
        }
        else
        {
            transform.position = nextPos;
        }
    }
}