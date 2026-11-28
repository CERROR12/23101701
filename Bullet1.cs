using UnityEngine;

public class Bullet1 : MonoBehaviour
{
    public int baseDamage = 1;

    void OnTriggerEnter(Collider other)
    {
        // 적의 머리 또는 몸통 Hitbox에 맞았는지 확인
        Hitbox hitBox = other.GetComponent<Hitbox>();
        if (hitBox != null)
        {
            hitBox.OnHit(baseDamage);
            Destroy(gameObject);
            return;
        }

        // 총 본체나 플레이어가 아닌 벽/바닥에 부딪히면 삭제
        if (!other.CompareTag("Player") && other.GetComponentInParent<SimpleShoot>() == null)
        {
            Destroy(gameObject);
        }
    }
}