using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("체력 설정")]
    public float health = 50.0f;

    [Header("점수 설정")]
    public int scoreValue = 50; // Enemy1: 50, Enemy2: 100, Enemy3: 300

    [Header("피격 스프라이트 교체 설정")]
    public Sprite hitSprite;              // 맞았을 때 바뀔 스프라이트 (Enemy A Hit / Enemy B Hit)
    public float flashDuration = 0.08f;   // 피격 스프라이트 유지 시간(초)

    [Header("아이템 드랍 설정")]
    public GameObject itemCoin;
    public GameObject itemPower;
    public GameObject itemBoom;
    [Range(0f, 1f)] public float dropChance = 0.5f;   // 전체 드랍 확률 (0.5 = 50%)
    [Range(0f, 1f)] public float coinWeight = 0.6f;   // 코인 비율
    [Range(0f, 1f)] public float powerWeight = 0.25f; // 파워 비율 (나머지는 Boom)

    protected SpriteRenderer sr;
    protected Sprite normalSprite;
    private Coroutine flashRoutine;
    private bool isDead = false;

    protected virtual void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr == null)
        {
            sr = GetComponentInChildren<SpriteRenderer>();
        }

        if (sr != null)
        {
            normalSprite = sr.sprite;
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

        if (sr != null)
        {
            sr.sprite = normalSprite;
        }
        flashRoutine = null;
    }

    public void OnHit(int value)
    {
        TakeDamage(value);
    }

    protected virtual void TakeDamage(int value)
    {
        if (isDead) return;

        health -= value;
        PlayHitFlash();

        if (health <= 0)
        {
            Die();
        }
    }

    public float GetHealth()
    {
        return health;
    }

    protected virtual void Die()
    {
        if (isDead) return;
        isDead = true;

        AddScoreToPlayer();
        DropItem();
        Destroy(this.gameObject);
    }

    private void AddScoreToPlayer()
    {
        PlayerController player = FindAnyObjectByType<PlayerController>();
        if (player != null)
        {
            player.AddScore(scoreValue);
        }
    }

    protected virtual void DropItem()
    {
        if (Random.value > dropChance) return;

        float roll = Random.value;
        GameObject prefabToSpawn = null;

        if (roll < coinWeight)
        {
            prefabToSpawn = itemCoin;
        }
        else if (roll < coinWeight + powerWeight)
        {
            prefabToSpawn = itemPower;
        }
        else
        {
            prefabToSpawn = itemBoom;
        }

        if (prefabToSpawn != null)
        {
            Instantiate(prefabToSpawn, transform.position, Quaternion.identity);
        }
    }

    public virtual void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.gameObject.CompareTag("Bullet"))
        {
            TakeDamage(10);
            coll.gameObject.SetActive(false);
        }
    }

    public virtual void move()
    {
    }
}