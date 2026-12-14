using UnityEngine;

public class Enemy3 : Enemy
{
    [Header("이동 설정")]
    public float downSpeed = 2.2f;        // 아래 방향 하강 속도
    public float waveAmplitude = 1.8f;    // 좌우 물결 진폭(넓이)
    public float waveFrequency = 2.5f;    // 좌우 물결 속도(주기)

    [Header("좌우 이동 제한 (월드 X 좌표)")]
    public float minX = -2.2f;
    public float maxX = 2.2f;

    [Header("화면 밖 삭제")]
    public float destroyY = -6f;

    private Rigidbody2D rb;
    private float startX;
    private float elapsedTime;

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        startX = Mathf.Clamp(transform.position.x, minX, maxX);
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
        elapsedTime += Time.fixedDeltaTime;

        float nextX = Mathf.Clamp(
            startX + Mathf.Sin(elapsedTime * waveFrequency) * waveAmplitude,
            minX,
            maxX
        );

        float nextY = transform.position.y - downSpeed * Time.fixedDeltaTime;
        Vector2 nextPos = new Vector2(nextX, nextY);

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