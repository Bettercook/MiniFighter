using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LosePanel : BasePanel
{
    public Button btnBack;
    public Button btnQuit;
    public override void Init()
    {
        //返回开始界面
        btnBack.onClick.AddListener(()=>
        {
            UIManager.Instance.HidePanel<GamePanel>(false);
            UIManager.Instance.HidePanel<LosePanel>(false);
            //取消暂停
            Time.timeScale = 1;
            //切换场景
            SceneManager.LoadScene("BeginScene");
        });

        //退出游戏
        btnQuit.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }
}
