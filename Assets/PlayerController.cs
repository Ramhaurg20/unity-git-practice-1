//using UnityEngine;
//using System.Collections;

//public class PlayerController : MonoBehaviour
//{
//    public float speed = 10f;    //public 외부 공용, private 비공개
//    public GameObject Bulletprefab;  // 권한 타입 변수이름
//    public float BulletSpeed = 100f;   // f == 타입

//    //int[] scores = new int[5];

//    void Start()
//    {
//        //for (int i = 1; i <= scores.Length; i++) 
//        //    scores[i-1] = i*10;                         //for 문

//        //Debug.Log(scores[0]); 
//        //Debug.Log(scores[1]); 
//        //Debug.Log(scores[2]); 
//        //Debug.Log(scores[3]); 
//        //Debug.Log(scores[4]);

//        //bool a = true;
//        //bool b = false;
//        //gameObject.SetActive(a || b);
//        //Vector2 newPos = transform.position;
//        //newPos.x = newPos.x + 5;
//        //transform.position = newPos;
//        /* transform.position = Vector3.one; */ // (1,1,1)의 좌표
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        float x = Input.GetAxisRaw("Horizontal");
//        float y = Input.GetAxisRaw("Vertical");

//        Vector3 direction = new Vector3(x, y, 0);
//        transform.position += direction.normalized * speed * Time.deltaTime;

//        if(Input.GetKeyDown(KeyCode.Space))
//        {
//            //StartCoroutine(ShootEffect());

//            for (int i = 0; i < 3; i++)
//            {
//                GameObject Bullet = Instantiate(Bulletprefab);     //class --> 객체를 만드는 애  instantiate --> (그걸)실체화 시키는 애
//                Vector3 bulletPos = transform.position;   //뒤에 트랜스폼.포지션 == 플레이어의 위치
//                bulletPos.y += 0.4f * i;
//                Bullet.transform.position = bulletPos;
//                Bullet.GetComponent<Rigidbody2D>().AddForce(Vector2.up * BulletSpeed);     //너무 어려우니 AI한테 물어보기
//            }

//        }



//    }
//}

using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public float speed = 6f;
    public int power = 1; // 1: 한 발, 2: 두 발, 3 이상: 궁극기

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

    int[] scores = new int[5];

    // 반동 효과 변수
    public Transform playerSprite;
    public float recoilAmount = 0.2f;
    public float recoilSpeed = 10f;

    private Animator anim;
    private Vector3 defaultScale;
    private bool isShooting = false;

    void Awake()
    {
        defaultScale = transform.localScale;

        anim = GetComponent<Animator>();
        if (anim == null && playerSprite != null)
        {
            anim = playerSprite.GetComponent<Animator>();
        }
        if (anim == null)
        {
            anim = GetComponentInChildren<Animator>();
        }
    }

    void Start()
    {
        for (int i = 1; i < scores.Length; i++)
            scores[i - 1] = (i + 1) * 10;

        Debug.Log(scores[0]);
        Debug.Log(scores[1]);
        Debug.Log(scores[2]);
        Debug.Log(scores[3]);
        Debug.Log(scores[4]);
    }

    void Update()
    {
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
            {
                StartCoroutine(ShootEffect());
            }
            StartCoroutine(RecoilEffect());
            FireByPower();
        }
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
                    GameObject prefabToUse = UltimateBulletPrefab != null ? UltimateBulletPrefab : BulletPrefab;
                    float spd = UltimateBulletPrefab != null ? UltimateBulletSpeed : BulletSpeed;
                    SpawnBullet(prefabToUse, basePos, spd);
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
        {
            rb.AddForce(Vector2.up * forceSpeed);
        }
    }

    private void UpdateAnimationInput(float x)
    {
        if (anim == null) return;

        int animInput = 0;
        if (x < 0f)
        {
            animInput = -1;
        }
        else if (x > 0f)
        {
            animInput = 1;
        }

        anim.SetInteger("input", animInput);
    }

    IEnumerator ShootEffect()
    {
        isShooting = true;

        transform.localScale = new Vector3(
            defaultScale.x * 0.9f,
            defaultScale.y * 1.2f,
            defaultScale.z
        );

        yield return new WaitForSeconds(0.1f);

        transform.localScale = defaultScale;
        isShooting = false;
    }

    IEnumerator RecoilEffect()
    {
        if (playerSprite == null)
            yield break;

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