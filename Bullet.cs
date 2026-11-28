using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 40f;
    public int damage = 1; // 기본 데미지 1 (몸통 2방 = 체력 2)

    void Start()
    {
        // 3초 후 자동 삭제 (허공에 날아간 총알 정리)
        Destroy(gameObject, 3f);
    }

    void Update()
    {
        // 앞으로 직진
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // 부딪힌 대상(머리 또는 몸통)에서 Hitbox 스크립트 찾기
        Hitbox hitbox = other.GetComponent<Hitbox>();
        
        if (hitbox != null)
        {
            hitbox.OnHit(damage); // 데미지 전달
            Destroy(gameObject);  // 총알 삭제
        }
    }
}