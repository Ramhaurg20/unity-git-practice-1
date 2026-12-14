//using UnityEngine;

//public class Enemy1 : Enemy
//{
//    [Header("위쪽 스폰(좌우 웨이브 하강) 설정")]
//    public float downSpeed = 2.2f;       // 아래 방향 하강 속도
//    public float swayAmplitude = 1.5f;   // 좌우 흔들림 폭
//    public float swayFrequency = 2.0f;   // 좌우 흔들림 속도
//    public float minX = -2.2f;
//    public float maxX = 2.2f;

//    [Header("사이드 스폰(아래쪽 사선 낙하) 설정")]
//    public float sideMoveSpeed = 2.5f;   // 기본 속도 (사이드 스폰 시 -1 적용)
//    public float minSideSpeed = 0.5f;    // 최소 속도 제한
//    public float sideHorizontalSpeed = 1.6f; // 사선 가로 성분 크기
//    public float sideVerticalSpeed = 1.8f;   // 사선 아래 낙하 성분 크기
//    public bool rotateOnSideSpawn = false;
//    public float rightAngleZ = 90f;
//    public float leftAngleZ = -90f;

//    [Header("화면 밖 삭제")]
//    public float destroyX = 6f;
//    public float destroyY = -6f;

//    private Rigidbody2D rb;
//    private float startX;
//    private float elapsedTime;
//    private bool isSideSpawn;
//    private int sideSign = 1; // 왼쪽 스폰: +1 (오른쪽 사선), 오른쪽 스폰: -1 (왼쪽 사선)
//    private float activeSideSpeed;

//    protected override void Awake()
//    {
//        base.Awake();
//        rb = GetComponent<Rigidbody2D>();
//        activeSideSpeed = sideMoveSpeed;
//    }

//    private void Start()
//    {
//        startX = Mathf.Clamp(transform.position.x, minX, maxX);
//    }

//    // SpawnManager에서 호출: 사이드 스폰 여부와 좌/우 방향 설정
//    public void ConfigureSpawnMode(bool sideSpawn, float spawnPosX)
//    {
//        isSideSpawn = sideSpawn;

//        if (isSideSpawn)
//        {
//            sideSign = spawnPosX < 0f ? 1 : -1;
//            activeSideSpeed = Mathf.Max(minSideSpeed, sideMoveSpeed - 1f);

//            if (rotateOnSideSpawn)
//            {
//                float angleZ = sideSign > 0 ? rightAngleZ : leftAngleZ;
//                transform.rotation = Quaternion.Euler(0f, 0f, angleZ);
//            }
//            else
//            {
//                transform.rotation = Quaternion.identity;
//            }
//        }
//        else
//        {
//            activeSideSpeed = sideMoveSpeed;
//            transform.rotation = Quaternion.identity;
//        }
//    }

//    public override void move()
//    {
//        Move();
//    }

//    private void Update()
//    {
//        if (transform.position.y < destroyY || Mathf.Abs(transform.position.x) > destroyX)
//        {
//            Destroy(gameObject);
//        }
//    }

//    private void FixedUpdate()
//    {
//        Move();
//    }

//    private void Move()
//    {
//        Vector2 nextPos;

//        if (isSideSpawn)
//        {
//            float speedScale = activeSideSpeed / Mathf.Max(0.01f, sideMoveSpeed);
//            float vx = sideSign * sideHorizontalSpeed * speedScale;
//            float vy = -sideVerticalSpeed * speedScale;

//            Vector2 currentPos = rb != null ? rb.position : (Vector2)transform.position;
//            nextPos = currentPos + new Vector2(vx, vy) * Time.fixedDeltaTime;
//        }
//        else
//        {
//            elapsedTime += Time.fixedDeltaTime;
//            float nextX = Mathf.Clamp(
//                startX + Mathf.Sin(elapsedTime * swayFrequency) * swayAmplitude,
//                minX,
//                maxX
//            );
//            float currentY = rb != null ? rb.position.y : transform.position.y;
//            float nextY = currentY - downSpeed * Time.fixedDeltaTime;
//            nextPos = new Vector2(nextX, nextY);
//        }

//        if (rb != null)
//        {
//            rb.MovePosition(nextPos);
//        }
//        else
//        {
//            transform.position = nextPos;
//        }
//    }
//}

using UnityEngine;

public class Enemy1 : Enemy
{
    [Header("위쪽 스폰(좌우 웨이브 하강) 설정")]
    public float downSpeed = 2.2f;       // 아래 방향 하강 속도
    public float swayAmplitude = 1.5f;   // 좌우 흔들림 폭
    public float swayFrequency = 2.0f;   // 좌우 흔들림 속도
    public bool randomizeStartSide = true; // 스폰 시 좌/우 시작 방향 랜덤 여부
    public float minX = -2.2f;
    public float maxX = 2.2f;

    [Header("사이드 스폰(아래쪽 사선 낙하) 설정")]
    public float sideMoveSpeed = 2.5f;      // 기본 속도 (사이드 스폰 시 -1 적용)
    public float minSideSpeed = 0.5f;       // 최소 속도 제한
    public float sideHorizontalSpeed = 1.6f; // 사선 가로 성분 크기
    public float sideVerticalSpeed = 1.8f;   // 사선 아래 낙하 성분 크기
    public bool rotateOnSideSpawn = false;
    public float rightAngleZ = 90f;
    public float leftAngleZ = -90f;

    [Header("화면 밖 삭제")]
    public float destroyX = 6f;
    public float destroyY = -6f;

    private Rigidbody2D rb;
    private float startX;
    private float elapsedTime;
    private float startDirectionSign = 1f; // +1: 오른쪽 시작, -1: 왼쪽 시작
    private float phaseOffset = 0f;
    private bool isSideSpawn;
    private int sideSign = 1; // 왼쪽 스폰: +1 (오른쪽 사선), 오른쪽 스폰: -1 (왼쪽 사선)
    private float activeSideSpeed;

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
        activeSideSpeed = sideMoveSpeed;
    }

    private void Start()
    {
        startX = Mathf.Clamp(transform.position.x, minX, maxX);

        if (randomizeStartSide)
        {
            startDirectionSign = Random.value < 0.5f ? -1f : 1f;
            phaseOffset = Random.Range(0f, 0.75f);
        }
        else
        {
            startDirectionSign = 1f;
            phaseOffset = 0f;
        }
    }

    // SpawnManager에서 호출: 사이드 스폰 여부와 좌/우 방향 설정
    public void ConfigureSpawnMode(bool sideSpawn, float spawnPosX)
    {
        isSideSpawn = sideSpawn;

        if (isSideSpawn)
        {
            sideSign = spawnPosX < 0f ? 1 : -1;
            activeSideSpeed = Mathf.Max(minSideSpeed, sideMoveSpeed - 1f);

            if (rotateOnSideSpawn)
            {
                float angleZ = sideSign > 0 ? rightAngleZ : leftAngleZ;
                transform.rotation = Quaternion.Euler(0f, 0f, angleZ);
            }
            else
            {
                transform.rotation = Quaternion.identity;
            }
        }
        else
        {
            activeSideSpeed = sideMoveSpeed;
            transform.rotation = Quaternion.identity;
        }
    }

    public override void move()
    {
        Move();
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
        Vector2 nextPos;

        if (isSideSpawn)
        {
            float speedScale = activeSideSpeed / Mathf.Max(0.01f, sideMoveSpeed);
            float vx = sideSign * sideHorizontalSpeed * speedScale;
            float vy = -sideVerticalSpeed * speedScale;

            Vector2 currentPos = rb != null ? rb.position : (Vector2)transform.position;
            nextPos = currentPos + new Vector2(vx, vy) * Time.fixedDeltaTime;
        }
        else
        {
            elapsedTime += Time.fixedDeltaTime;
            float wave = Mathf.Sin((elapsedTime + phaseOffset) * swayFrequency) * startDirectionSign;
            float nextX = Mathf.Clamp(
                startX + wave * swayAmplitude,
                minX,
                maxX
            );
            float currentY = rb != null ? rb.position.y : transform.position.y;
            float nextY = currentY - downSpeed * Time.fixedDeltaTime;
            nextPos = new Vector2(nextX, nextY);
        }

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