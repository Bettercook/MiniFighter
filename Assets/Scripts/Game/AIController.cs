using UnityEngine;

public class AIController : MonoBehaviour
{
    [Header("AI设置")]
    public float moveSpeed = 3f;
    public float attackRange = 2f;
    public float skill1CD = 4f;
    public float skill2CD = 6f;

    private float skill1Timer = 0;
    private float skill2Timer = 0;
    private float attackTimer = 0;
    public float attackInterval = 2f;

    private Transform player;
    private CharacterStats stats;

    void Start()
    {
        player = GameObject.Find("Player").transform;
        stats = GetComponent<CharacterStats>();
        Debug.Log("AI控制器启动成功");
    }

    void Update()
    {
        if (stats.currentHealth <= 0 || player == null)
            return;

        // CD刷新
        skill1Timer = Mathf.Max(0, skill1Timer - Time.deltaTime);
        skill2Timer = Mathf.Max(0, skill2Timer - Time.deltaTime);
        attackTimer = Mathf.Max(0, attackTimer - Time.deltaTime);

        float distance = Vector3.Distance(transform.position, player.position);

        // 智能逻辑：远了追，近了打
        if (distance > attackRange)
            ChasePlayer();
        else
            AIAttack();
    }

    // 修复：AI永远朝玩家移动，不瞎走
    void ChasePlayer()
    {
        Vector3 dir = (player.position - transform.position).normalized;
        transform.Translate(new Vector3(dir.x, 0, 0) * moveSpeed * Time.deltaTime);
    }

    // AI攻击逻辑
    void AIAttack()
    {
        if (skill2Timer <= 0)
        {
            Attack(stats.skill2Dmg);
            skill2Timer = skill2CD;
        }
        else if (skill1Timer <= 0)
        {
            Attack(stats.skill1Dmg);
            skill1Timer = skill1CD;
        }
        else if (attackTimer <= 0)
        {
            Attack(stats.normalAttackDmg);
            attackTimer = attackInterval;
        }
    }

    // AI攻击判定
    void Attack(int dmg)
    {
        Collider[] hits = Physics.OverlapBox(transform.position + Vector3.left * 1.5f, new Vector3(2, 2, 2));
        foreach (var h in hits)
        {
            if (h.CompareTag("Player"))
            {
                h.GetComponent<CharacterStats>().TakeDamage(dmg);
                Debug.Log("AI击中玩家！");
            }
        }
    }
}