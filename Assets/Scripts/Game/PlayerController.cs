using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("移动跳跃")]
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    [Header("技能CD")]
    public float skill1CD = 3f;
    public float skill2CD = 5f;
    private float skill1Timer;
    private float skill2Timer;

    [Header("子弹预制体")]
    public GameObject bullet1;
    public GameObject bullet2;

    // 就只用这一个方向变量 1右 -1左
    public int faceDir = 1;

    // 下蹲相关
    private bool isCrouch = false;
    private Vector3 standScale;
    public Vector3 crouchScale = new Vector3(1, 0.7f, 1);

    private Rigidbody rb;
    private CharacterStats stats;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        stats = GetComponent<CharacterStats>();
        standScale = transform.localScale; // 记录站立原始大小


        rb.freezeRotation = true;
        rb.useGravity = true;
    }

    void Update()
    {
        // 死了就不执行任何操作
        if (stats.currentHealth <= 0) return;

        GroundCheck();
        UpdateCD();
        SetFaceDir();
        Move();
        CrouchLogic();
        Jump();
        AttackInput();
        UpdateCDUI();
    }

    // 地面检测
    void GroundCheck()
    {
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.2f);
    }

    // 更新CD时间
    void UpdateCD()
    {
        skill1Timer = Mathf.Max(0, skill1Timer - Time.deltaTime);
        skill2Timer = Mathf.Max(0, skill2Timer - Time.deltaTime);
    }

    // 修改变量
    void SetFaceDir()
    {
        if (Input.GetKeyDown(KeyCode.A)) faceDir = -1;
        if (Input.GetKeyDown(KeyCode.D)) faceDir = 1;
    }

    // 左右移动
    void Move()
    {
        float h = Input.GetAxisRaw("Horizontal");
        transform.Translate(Vector3.right * h * moveSpeed * Time.deltaTime);
    }

    // 下蹲逻辑【重点：不动碰撞器，只改视觉】
    void CrouchLogic()
    {
        // 只有在地面 才能蹲下
        if (Input.GetKeyDown(KeyCode.S) && isGrounded && !isCrouch)
        {
            isCrouch = true;
            transform.localScale = crouchScale;
        }

        // 松开S恢复站立
        if (Input.GetKeyUp(KeyCode.S) && isCrouch)
        {
            isCrouch = false;
            transform.localScale = standScale;
        }
    }

    // 跳跃
    void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && !isCrouch)
        {
            rb.velocity = new Vector3(0, jumpForce, 0);
        }
    }

    // 所有按键输入
    void AttackInput()
    {
        // 普攻 J
        if (Input.GetKeyDown(KeyCode.J)) MeleeAttack();

        // 技能1 K 圆球子弹
        if (Input.GetKeyDown(KeyCode.K) && skill1Timer <= 0)
        {
            FireBullet(1);
            skill1Timer = skill1CD;
        }

        // 技能2 L 方块子弹
        if (Input.GetKeyDown(KeyCode.L) && skill2Timer <= 0)
        {
            FireBullet(2);
            skill2Timer = skill2CD;
        }
    }

    // 近战攻击
    void MeleeAttack()
    {
        Vector3 attackPos = transform.position + Vector3.right * faceDir * 1.5f;
        Collider[] hits = Physics.OverlapBox(attackPos, new Vector3(2, 2, 2));
        foreach (var h in hits)
        {
            if (h.CompareTag("AI"))
            {
                h.GetComponent<CharacterStats>().TakeDamage(stats.normalAttackDmg);
            }
        }
    }

    // 发射子弹
    void FireBullet(int type)
    {
        GameObject prefab = type == 1 ? bullet1 : bullet2;
        if (prefab == null) return;

        Vector3 spawnPos = transform.position + Vector3.right * faceDir;
        GameObject b = Instantiate(prefab, spawnPos, Quaternion.identity);

        Bullet bul = b.GetComponent<Bullet>();
        bul.SetDir(Vector3.right * faceDir);
        bul.damage = type == 1 ? stats.skill1Dmg : stats.skill2Dmg;
    }

    // 同步CD到UI
    void UpdateCDUI()
    {
        GamePanel ui = UIManager.Instance.GetPanel<GamePanel>();
        if (ui != null)
        {
            ui.UpdateSkillCDUI(skill1Timer, skill1CD, skill2Timer, skill2CD);
        }
    }
}