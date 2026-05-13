using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamePanel : BasePanel
{
    //时间
    public Text labTime;
    //玩家血条控件的宽
    public float PhpW = 400;
    //玩家血条
    public Image imgPlayerHp;
    //敌人血条控件的宽
    public float EhpW = 400;
    //敌人血条
    public Image imgEnemyHp;


    [Header("技能CD遮罩")]
    public Image skill1CDMask;
    public Image skill2CDMask;

    [HideInInspector]
    public float nowTime = 0;

    private int time;
    public override void Init()
    {
        // 初始清空CD遮罩
        skill1CDMask.fillAmount = 0;
        skill2CDMask.fillAmount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        //通过帧间隔时间进行累加 会比较准确
        nowTime += Time.deltaTime;

        time = (int)nowTime;
        labTime.text = "";

        if (time / 3600 > 0)
        {
            labTime.text += time / 3600 + "时";
        }
        if (time % 3600 / 60 > 0 || labTime.text != "")
        {
            labTime.text += time % 3600 / 60 + "分";
        }
        labTime.text += time % 60 + "秒";

    }

    /// <summary>
    /// 玩家更新血条的方法
    /// </summary>
    /// <param name="maxHP"></param>
    /// <param name="HP"></param>
    public void PlayerUpdateHP(int maxHP, int HP)
    {
        (imgPlayerHp.transform as RectTransform).sizeDelta = new Vector2((float)HP / maxHP * PhpW, 50);
    }

    /// <summary>
    /// 敌人更新血条的方法
    /// </summary>
    /// <param name="maxHP"></param>
    /// <param name="HP"></param>
    public void EnemyUpdateHP(int maxHP, int HP)
    {
        (imgEnemyHp.transform as RectTransform).sizeDelta = new Vector2((float)HP / maxHP * EhpW, 50);
    }

    // 更新技能CD UI
    public void UpdateSkillCDUI(float skill1Now, float skill1Max, float skill2Now, float skill2Max)
    {
        skill1CDMask.fillAmount = skill1Now / skill1Max;
        skill2CDMask.fillAmount = skill2Now / skill2Max;
    }
}

