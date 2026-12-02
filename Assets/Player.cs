//using UnityEngine;

//public class Player : MonoBehaviour
//{
//    public float health = 100.0f;

//    public void TakeDamege(int value)
//    {
//        health -= value;
//        if (health < 0)
//        {
//            health = 0;
//        }

//        Debug.Log($"[Player] 피격! -{value} | 남은 Health: {health}");

//        if (health <= 0)
//        {
//            Die();
//        }
//    }

//    void Die()
//    {
//        Debug.Log("[Player] 사망 (Health 0)");
//        Destroy(this.gameObject);
//    }

//    public void OnCollisionEnter2D(Collision2D collision)
//    {
//        Debug.Log($"충돌 진입: {collision.gameObject.name} (Tag: {collision.gameObject.tag})");

//        if (collision.gameObject.CompareTag("Enemy"))
//        {
//            TakeDamege(20);
//            Destroy(collision.gameObject);
//        }
//        else if (collision.gameObject.CompareTag("EnemyBullet"))
//        {
//            EnemyBullet2 bullet = collision.gameObject.GetComponent<EnemyBullet2>();
//            int dmg = bullet != null ? bullet.damage : 10;

//            TakeDamege(dmg);
//            Destroy(collision.gameObject);
//        }
//    }

//    void Start()
//    {
//        Debug.Log($"[Player] 시작 Health: {health}");
//    }

//    void Update()
//    {

//    }
//}
using UnityEngine;

public class Player : MonoBehaviour
{
    public float health = 100.0f;

    public void TakeDamege(int value)
    {
        health -= value;
        if (health < 0)
        {
            health = 0;
        }

        Debug.Log($"[Player] 피격! -{value} | 남은 Health: {health}");

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("[Player] 사망 (Health 0)");
        Destroy(this.gameObject);
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log($"충돌 진입: {collision.gameObject.name} (Tag: {collision.gameObject.tag})");

        EnemyBullet2 bullet = collision.gameObject.GetComponent<EnemyBullet2>();
        if (bullet != null)
        {
            TakeDamege(bullet.damage);
            Destroy(collision.gameObject);
            return;
        }

        Enemy2 enemy = collision.gameObject.GetComponent<Enemy2>();
        if (enemy != null)
        {
            TakeDamege(20);
            Destroy(collision.gameObject);
        }
    }

    void Start()
    {
        Debug.Log($"[Player] 시작 Health: {health}");
    }

    void Update()
    {

    }
}