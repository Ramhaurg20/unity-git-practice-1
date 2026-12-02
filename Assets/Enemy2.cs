using System.Collections;
using UnityEngine;

public class Enemy2 : Enemy
{
    private enum State
    {
        Enter,      // 상단으로 진입
        AimAndFire, // 잠깐 멈춰서 저격 발사
        DiveDown,   // 아래로 빠른 돌격
        RetreatUp   // 유턴해서 위로 복귀(이탈)
    }

    [Header("구간 및 속도 설정")]
    public float enterSpeed = 3.5f;        // 진입 속도
    public float stopY = 3.2f;             // 멈춰서 저격할 Y 위치
    public float aimDelay = 0.5f;          // 멈춘 뒤 쏘기 전 조준 시간(예고)
    public float postFireDelay = 0.25f;    // 발사 후 돌격 전 잠깐 딜레이

    [Header("돌격 및 복귀 설정")]
    public float diveSpeed = 8.5f;         // 아래로 돌진 속도
    public float turnY = -2.2f;            // 유턴할 하단 Y 위치 (너무 낮지 않게 조절)
    public float retreatSpeed = 7.0f;      // 위로 치고 올라가는 속도
    public float destroyTopY = 6.5f;       // 화면 위로 완전히 벗어나면 삭제할 Y 위치

    [Header("저격 탄환 설정")]
    public GameObject bulletPrefab;        // Enemy Bullet 2 프리팹
    public Transform firePoint;            // 발사 위치
    public float bulletSpeed = 12f;        // 저격탄 속도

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
                if (transform.position.y <= turnY)
                {
                    currentState = State.RetreatUp;
                    // 위로 올라갈 때 기체 스프라이트를 180도 뒤집고 싶다면 아래 주석 해제
                    // transform.rotation = Quaternion.Euler(0f, 0f, 180f);
                }
                break;

            case State.RetreatUp:
                if (transform.position.y >= destroyTopY)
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
                targetVelocity = Vector2.zero; // 저격 순간 정지
                break;

            case State.DiveDown:
                targetVelocity = Vector2.down * diveSpeed;
                break;

            case State.RetreatUp:
                targetVelocity = Vector2.up * retreatSpeed;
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