//using UnityEngine;

//public class Bullet : MonoBehaviour
//{
//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {
//        Invoke("DestroySelf", 2.0f);     //2초뒤에 'DestroySelf'을 실행해라
//    }

//    void DestroySelf()
//    {
//        Destroy(gameObject);
//    }


//    // Update is called once per frame
//    void Update()
//    {

//    }
//}

using UnityEngine;

public class Bullet : MonoBehaviour
{
    void Start()
    {
        Invoke("DestroySelf", 2.0f);
    }

    void DestroySelf()
    {
        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("충돌 상대: " + collision.gameObject.name);

        Enemy1 enemy1 = collision.gameObject.GetComponent<Enemy1>();
        if (enemy1 != null)
        {
            enemy1.PlayHitFlash();
            Destroy(gameObject);
            return;
        }

        Enemy enemy = collision.gameObject.GetComponent<Enemy>();
        if (enemy != null)
        {
            Destroy(gameObject);
        }
    }
}