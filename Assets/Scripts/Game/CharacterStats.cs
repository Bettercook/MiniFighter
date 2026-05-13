using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    [Header("基础属性")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("伤害数值")]
    public int normalAttackDmg = 10;
    public int skill1Dmg = 20;
    public int skill2Dmg = 30;

    private bool isDead = false;
    private GamePanel panel;

    void Start()
    {
        currentHealth = maxHealth;
        panel = FindObjectOfType<GamePanel>();
        UpdateHPUI();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);
        UpdateHPUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHPUI()
    {
        if (panel == null) return;

        if (gameObject.name == "Player")
            panel.PlayerUpdateHP(maxHealth, currentHealth);
        else if (gameObject.name == "Enemy")
            panel.EnemyUpdateHP(maxHealth, currentHealth);
    }

    void Die()
    {
        isDead = true;

        // 停止运动
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
            rb.velocity = Vector3.zero;

        // 禁用控制器
        PlayerController playerCtrl = GetComponent<PlayerController>();
        if (playerCtrl != null)
            playerCtrl.enabled = false;

        AIController aiCtrl = GetComponent<AIController>();
        if (aiCtrl != null)
            aiCtrl.enabled = false;

        if (gameObject.name == "Player")
        {
            // 玩家死了 → 弹出失败面板
            UIManager.Instance.ShowPanel<LosePanel>();
        }
        else if (gameObject.name == "Enemy")
        {
            // AI死了 → 弹出胜利面板
            UIManager.Instance.ShowPanel<WinPanel>();
        }
    }
}