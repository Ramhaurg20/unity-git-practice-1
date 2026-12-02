using System.Collections;
using UnityEngine;

public class Enemy2 : Enemy
{
    private enum State
    {
        Enter,      // 위에서 직선으로 내려옴
        AimAndFire, // 멈춰서 한 발 발사
        DiveDown    // 쭉 직선으로 내려감
    }

    [Header("이동 및 발사 설정")]
    public float enterSpeed = 3.5f;        // 처음 내려오는 속도
    public float stopY = 3.2f;             // 멈춰서 쏠 Y 위치
    public float aimDelay = 0.45f;         // 멈춘 뒤 쏘기까지 시간
    public float postFireDelay = 0.2f;     // 쏜 뒤 직선 돌진 시작까지 시간
    public float diveSpeed = 8.5f;         // 쏜 뒤 쭉 내려가는 속도
    public float destroyY = -6.5f;         // 화면 아래로 벗어나면 삭제

    [Header("탄환 설정")]
    public GameObject bulletPrefab;        // EnemyBullet2 프리팹
    public Transform firePoint;            // 비워둬도 됨
    public float bulletSpeed = 12f;

    [Header("피격 스프라이트 교체")]
    public Sprite hitSprite;
    public float flashDuration = 0.08f;

    private State currentState = State.Enter;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Sprite normalSprite;
    private Coroutine flashRoutine;
    private float stateTimer = 0f;
    private bool hasFired = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            normalSprite = sr.sprite;
        }
    }

    private void Update()
    {
        switch (currentState)
        {
            case State.Enter:
                if (transform.position.y <= stopY)
                {
                    currentState = State.AimAndFire;
                    stateTimer = 0f;
                }
                break;

            case State.AimAndFire:
                stateTimer += Time.deltaTime;
                if (!hasFired && stateTimer >= aimDelay)
                {
                    FireSniperBullet();
                    hasFired = true;
                }
                else if (hasFired && stateTimer >= aimDelay + postFireDelay)
                {
                    currentState = State.DiveDown;
                }
                break;

            case State.DiveDown:
                if (transform.position.y <= destroyY)
                {
                    Destroy(gameObject);
                }
                break;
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
        Vector2 targetVelocity = Vector2.zero;

        switch (currentState)
        {
            case State.Enter:
                targetVelocity = Vector2.down * enterSpeed;
                break;

            case State.AimAndFire:
                targetVelocity = Vector2.zero; // 쏘는 동안 정지
                break;

            case State.DiveDown:
                targetVelocity = Vector2.down * diveSpeed; // 옆으로 틀지 않고 정직하게 아래로 직진
                break;
        }

        if (rb != null)
        {
            rb.linearVelocity = targetVelocity;
        }
        else
        {
            transform.position += (Vector3)(targetVelocity * Time.fixedDeltaTime);
        }
    }

    private void FireSniperBullet()
    {
        if (bulletPrefab == null) return;

        Vector3 spawnPos = firePoint != null
            ? firePoint.position
            : transform.position + Vector3.down * 0.4f;

        GameObject bulletObj = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
        EnemyBullet2 bulletScript = bulletObj.GetComponent<EnemyBullet2>();
        if (bulletScript != null)
        {
            bulletScript.speed = bulletSpeed;
        }
    }

    public void PlayHitFlash()
    {
        if (sr == null)
        {
            sr = GetComponentInChildren<SpriteRenderer>();
        }
        if (sr == null || hitSprite == null) return;

        if (normalSprite == null)
        {
            normalSprite = sr.sprite;
        }

        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

        flashRoutine = StartCoroutine(HitFlashRoutine());
    }

    private IEnumerator HitFlashRoutine()
    {
        sr.sprite = hitSprite;
        yield return new WaitForSeconds(flashDuration);

        sr.sprite = normalSprite;
        flashRoutine = null;
    }
}