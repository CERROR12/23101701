using UnityEngine;

public class Hitbox : MonoBehaviour
{
    [Tooltip("머리는 2, 몸통은 1로 설정")]
    public int damageMultiplier = 1;

    private EnemyTarget enemyTarget;

    void Start()
    {
        enemyTarget = GetComponentInParent<EnemyTarget>();
    }

    public void OnHit(int baseDamage)
    {
        if (enemyTarget != null)
        {
            enemyTarget.TakeDamage(baseDamage * damageMultiplier);
        }
    }
}