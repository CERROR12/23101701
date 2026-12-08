using UnityEngine;

public class EnemyTarget : MonoBehaviour
{
    [Header("체력 설정")]
    public int maxHealth = 2;
    private int currentHealth;
    private bool isDead = false;

    [Header("좌우 이동 설정")]
    public float moveSpeed = 3f;
    public float moveDistance = 3f;
    private bool canMove = false;
    private Vector3 startPos;

    private ShootingRangeManager manager;

    // 매니저가 적을 생성할 때 호출하여 이동 여부와 매니저 참조를 전달
    public void Setup(ShootingRangeManager rangeManager, bool shouldMove)
    {
        manager = rangeManager;
        canMove = shouldMove;
    }

    void Start()
    {
        currentHealth = maxHealth;
        startPos = transform.position;
    }

    void Update()
    {
        if (isDead || !canMove) return;

        // 스폰된 위치의 로컬 좌우 방향(transform.right)을 기준으로 왕복 이동
        float offset = Mathf.PingPong(Time.time * moveSpeed, moveDistance * 2) - moveDistance;
        transform.position = startPos + transform.right * offset;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        // 바닥으로 눕히기 (쓰러지는 애니메이션이 있다면 Animator 트리거로 대체)
        transform.rotation = Quaternion.Euler(90f, transform.eulerAngles.y, transform.eulerAngles.z);

        // 중복 피격 방지
        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }

        // 매니저에게 처치 보고
        if (manager != null)
        {
            manager.OnEnemyKilled();
        }

        // 1초 뒤 시체 오브젝트 삭제 (다음 적과 겹치지 않게 정리)
        Destroy(gameObject, 1.0f);
    }
}