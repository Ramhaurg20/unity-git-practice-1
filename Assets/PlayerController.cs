using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float speed = 6f;
    public int power = 1; // 1: 한 발, 2: 두 발, 3 이상: 궁극기
    public int maxPower = 3;
    public int score = 0;

    [Header("점수 및 UI")]
    public float passiveScorePerSecond = 10f; // 초당 10점
    public TextMeshProUGUI scoreText;

    [Header("체력(라이프) 및 게임오버 UI")]
    public int maxLives = 3;
    public int currentLives = 3;
    public float invulnerableDuration = 1.0f; // 피격 후 무적 시간
    public GameObject[] lifeIcons;            // 상단 체력 아이콘 3개 (순서대로 연결)
    public GameObject gameOverPanel;          // 게임오버 UI 패널 (처음엔 비활성화)

    [Header("파워 지속 시간 설정")]
    public float powerDuration = 15f; // 파워 유지 시간(초)

    [Header("이동 범위 제한")]
    public float minX = -2.2f;
    public float maxX = 2.2f;
    public float minY = -4.2f;
    public float maxY = 4.2f;

    [Header("일반 총알 설정")]
    public GameObject BulletPrefab;
    public float BulletSpeed = 100f;
    public float twinBulletOffsetX = 0.25f; // 파워 2일 때 좌우 간격
    public float bulletSpawnOffsetY = 0.5f; // 플레이어와 겹치지 않게 앞에서 생성

    [Header("궁극기 총알 설정")]
    public GameObject UltimateBulletPrefab;
    public float UltimateBulletSpeed = 140f;
    public float tripleSpreadOffsetX = 0.35f; // UltimateBulletPrefab 없을 때 3발 확산 간격

    [Header("필살기(Boom) 설정")]
    public int boomCount = 0;
    public int maxBoom = 3;
    public float boomCooldown = 3f;
    public float boomEffectDuration = 1.0f;
    public GameObject boomEffect; // 처음엔 비활성화

    private float nextBoomTime = 0f;
    private bool isBoomActive = false;
    private bool isInvulnerable = false;
    private bool isGameOver = false;
    private float scoreAccumulator = 0f;
    private Coroutine powerTimerRoutine;

    int[] scores = new int[5];

    // 반동 효과 변수
    public Transform playerSprite;
    public float recoilAmount = 0.2f;
    public float recoilSpeed = 10f;

    private Animator anim;
    private SpriteRenderer sr;
    private Vector3 defaultScale;
    private bool isShooting = false;

    void Awake()
    {
        defaultScale = transform.localScale;
        Time.timeScale = 1f;

        anim = GetComponent<Animator>();
        if (anim == null && playerSprite != null)
            anim = playerSprite.GetComponent<Animator>();
        if (anim == null)
            anim = GetComponentInChildren<Animator>();

        sr = GetComponent<SpriteRenderer>();
        if (sr == null && playerSprite != null)
            sr = playerSprite.GetComponent<SpriteRenderer>();
        if (sr == null)
            sr = GetComponentInChildren<SpriteRenderer>();
    }

    void Start()
    {
        for (int i = 1; i < scores.Length; i++)
            scores[i - 1] = (i + 1) * 10;

        currentLives = maxLives;
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateLifeUI();
        UpdateScoreUI();
    }

    void Update()
    {
        if (isGameOver) return;

        scoreAccumulator += passiveScorePerSecond * Time.deltaTime;
        if (scoreAccumulator >= 1f)
        {
            int gained = Mathf.FloorToInt(scoreAccumulator);
            scoreAccumulator -= gained;
            AddScore(gained);
        }

        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        UpdateAnimationInput(x);

        Vector3 direction = new Vector3(x, y, 0);
        Vector3 nextPos = transform.position + direction.normalized * speed * Time.deltaTime;
        nextPos.x = Mathf.Clamp(nextPos.x, minX, maxX);
        nextPos.y = Mathf.Clamp(nextPos.y, minY, maxY);
        transform.position = nextPos;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!isShooting)
                StartCoroutine(ShootEffect());
            StartCoroutine(RecoilEffect());
            FireByPower();
        }

        if (Input.GetKeyDown(KeyCode.G) || Input.GetMouseButtonDown(1))
        {
            TryUseBoom();
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = score.ToString("N0");
    }

    private void UpdateLifeUI()
    {
        if (lifeIcons == null) return;

        for (int i = 0; i < lifeIcons.Length; i++)
        {
            if (lifeIcons[i] != null)
                lifeIcons[i].SetActive(i < currentLives);
        }
    }

    public void TakeDamage(int damage = 1)
    {
        if (isGameOver || isInvulnerable) return;

        currentLives = Mathf.Max(0, currentLives - damage);
        UpdateLifeUI();
        Debug.Log($"[Player] 피격! 남은 체력={currentLives}");

        if (currentLives <= 0)
        {
            GameOver();
            return;
        }

        StartCoroutine(InvulnerableRoutine());
    }

    private IEnumerator InvulnerableRoutine()
    {
        isInvulnerable = true;
        float elapsed = 0f;

        while (elapsed < invulnerableDuration)
        {
            if (sr != null)
                sr.enabled = !sr.enabled;

            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }

        if (sr != null)
            sr.enabled = true;

        isInvulnerable = false;
    }

    private void GameOver()
    {
        isGameOver = true;
        if (sr != null)
            sr.enabled = true;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
        Debug.Log("[GameOver] 체력 소진으로 게임 종료");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isGameOver) return;

        Item item = collision.GetComponent<Item>();
        if (item == null)
            item = collision.GetComponentInParent<Item>();

        if (item != null)
        {
            Debug.Log($"[Item] type={item.type}, beforePower={power}, tag={collision.tag}");

            switch (item.type)
            {
                case Item.ItemType.Coin:
                    AddScore(1000);
                    break;

                case Item.ItemType.Power:
                    if (power < maxPower)
                        power++;
                    else
                        AddScore(500);

                    RefreshPowerTimer();
                    Debug.Log($"[Power] afterPower={power}, duration={powerDuration}s");
                    break;

                case Item.ItemType.Boom:
                    TriggerBoomImmediately();
                    break;
            }

            Destroy(item.gameObject);
            return;
        }

        if (collision.CompareTag("EnemyBullet"))
        {
            Destroy(collision.gameObject);
            TakeDamage(1);
        }
        else if (collision.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isGameOver) return;

        if (collision.gameObject.CompareTag("EnemyBullet"))
        {
            Destroy(collision.gameObject);
            TakeDamage(1);
        }
        else if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
    }

    private void RefreshPowerTimer()
    {
        if (powerTimerRoutine != null)
            StopCoroutine(powerTimerRoutine);

        powerTimerRoutine = StartCoroutine(PowerDurationRoutine());
    }

    private IEnumerator PowerDurationRoutine()
    {
        yield return new WaitForSeconds(powerDuration);

        power = 1;
        powerTimerRoutine = null;
        Debug.Log("[Power] 지속 시간 종료 -> power=1");
    }

    private void TriggerBoomImmediately()
    {
        if (isBoomActive)
        {
            Debug.Log("[Boom] 이미 활성화 중이라 스킵됨");
            return;
        }

        isBoomActive = true;
        nextBoomTime = Time.time + boomCooldown;

        if (boomEffect != null)
            boomEffect.SetActive(true);

        int hitCount = 0;

        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in enemies)
        {
            if (enemy == null) continue;
            enemy.OnHit(1000);
            hitCount++;
        }

        GameObject[] taggedEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemyObj in taggedEnemies)
        {
            if (enemyObj == null) continue;
            if (enemyObj.GetComponent<Enemy>() == null)
            {
                enemyObj.SendMessage("OnHit", 1000, SendMessageOptions.DontRequireReceiver);
                hitCount++;
            }
        }

        GameObject[] enemyBullets = GameObject.FindGameObjectsWithTag("EnemyBullet");
        foreach (GameObject bullet in enemyBullets)
        {
            if (bullet != null)
                Destroy(bullet);
        }

        Debug.Log($"[Boom] hitEnemies={hitCount}, bullets={enemyBullets.Length}");

        CancelInvoke(nameof(DisableBoomEffect));
        Invoke(nameof(DisableBoomEffect), boomEffectDuration);
    }

    public void TryUseBoom()
    {
        if (isBoomActive || boomCount <= 0 || Time.time < nextBoomTime) return;

        boomCount--;
        TriggerBoomImmediately();
    }

    private void DisableBoomEffect()
    {
        if (boomEffect != null)
            boomEffect.SetActive(false);

        isBoomActive = false;
    }

    private void FireByPower()
    {
        Vector3 basePos = transform.position + Vector3.up * bulletSpawnOffsetY;

        switch (power)
        {
            case 1:
                SpawnBullet(BulletPrefab, basePos, BulletSpeed);
                break;

            case 2:
                Vector3 leftPos = basePos + Vector3.left * twinBulletOffsetX;
                Vector3 rightPos = basePos + Vector3.right * twinBulletOffsetX;
                SpawnBullet(BulletPrefab, leftPos, BulletSpeed);
                SpawnBullet(BulletPrefab, rightPos, BulletSpeed);
                break;

            default:
                if (power >= 3)
                {
                    if (UltimateBulletPrefab != null)
                    {
                        SpawnBullet(UltimateBulletPrefab, basePos, UltimateBulletSpeed);
                    }
                    else
                    {
                        SpawnBullet(BulletPrefab, basePos, BulletSpeed);
                        SpawnBullet(BulletPrefab, basePos + Vector3.left * tripleSpreadOffsetX, BulletSpeed);
                        SpawnBullet(BulletPrefab, basePos + Vector3.right * tripleSpreadOffsetX, BulletSpeed);
                    }
                }
                break;
        }
    }

    private void SpawnBullet(GameObject prefab, Vector3 pos, float forceSpeed)
    {
        if (prefab == null) return;

        GameObject bullet = Instantiate(prefab, pos, Quaternion.identity);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.AddForce(Vector2.up * forceSpeed);
    }

    private void UpdateAnimationInput(float x)
    {
        if (anim == null) return;

        int animInput = 0;
        if (x < 0f) animInput = -1;
        else if (x > 0f) animInput = 1;

        anim.SetInteger("input", animInput);
    }

    IEnumerator ShootEffect()
    {
        isShooting = true;
        transform.localScale = new Vector3(defaultScale.x * 0.9f, defaultScale.y * 1.2f, defaultScale.z);
        yield return new WaitForSeconds(0.1f);
        transform.localScale = defaultScale;
        isShooting = false;
    }

    IEnumerator RecoilEffect()
    {
        if (playerSprite == null) yield break;

        Vector3 originalPosition = playerSprite.localPosition;
        playerSprite.localPosition = originalPosition + Vector3.up * recoilAmount;
        yield return new WaitForSeconds(0.1f);

        while (Vector3.Distance(playerSprite.localPosition, originalPosition) > 0.03f)
        {
            playerSprite.localPosition = Vector3.Lerp(
                playerSprite.localPosition,
                originalPosition,
                recoilSpeed * Time.deltaTime
            );
            yield return null;
        }

        playerSprite.localPosition = originalPosition;
    }
}