using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class TitleScene : MonoBehaviour
{
    public TextMeshProUGUI titleText;
    public float fadeSpeed = 2.0f;
    //Actionを保持
    private InputAction action;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Attackアクションを取得
        action = InputSystem.actions.FindAction("Attack");

    }

    // Update is called once per frame
    void Update()
    {
        //押された瞬間    
        if (action.WasPressedThisFrame() == true)
        {
            //Gameシーンをロードする（Titleシーンを破棄）
            SceneManager.LoadScene("Game");

        }


        //色を点滅させる
        //PingPongは0.0fから第二引数(今回は1.0ｆ)までの数値を行ったりきたりする
        Color c = titleText.color;
        c.a = Mathf.PingPong(Time.time * fadeSpeed, 1.0f);
        titleText.color = c;
    }
}
