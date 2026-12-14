using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("체력 설정")]
    public float health = 50.0f;

    [Header("피격 스프라이트 교체 설정")]
    public Sprite hitSprite;              // 맞았을 때 바뀔 스프라이트 (Enemy A Hit / Enemy B Hit)
    public float flashDuration = 0.08f;   // 피격 스프라이트 유지 시간(초)

    protected SpriteRenderer sr;
    protected Sprite normalSprite;
    private Coroutine flashRoutine;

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

    void TakeDamage(int value)
    {
        health -= value;
        if (health <= 0)
        {
            Die();
        }
    }

    public float GetHealth()
    {
        return health;
    }

    void Die()
    {
        Destroy(this.gameObject);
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