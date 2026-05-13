using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage = 20;
    public float speed = 8f;
    private Vector3 dir;

    void Start()
    {
        Destroy(gameObject, 3f); // 3秒自动销毁
    }

    void Update()
    {
        transform.Translate(dir * speed * Time.deltaTime);
    }

    public void SetDir(Vector3 d)
    {
        dir = d;
    }

    void OnCollisionEnter(Collision col)
    {
        // 打到玩家/敌人扣血
        if (col.gameObject.CompareTag("Player") || col.gameObject.CompareTag("AI"))
        {
            CharacterStats stats = col.gameObject.GetComponent<CharacterStats>();
            stats?.TakeDamage(damage);
        }
        Destroy(gameObject);
    }
}