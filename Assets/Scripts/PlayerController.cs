using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5.0f;
    private InputAction moveAction;
    
    Rigidbody2D rb;

    float elapsedTime = 0.0f;  //累計時間

    float score = 0.0f;                     //スコア
    public float scoreMultiplier = 100.0f;  //スコア倍率
    public TextMeshProUGUI scoreText;       //スコアUI
    public TextMeshProUGUI highScoreText;   //ハイスコアUI

    public GameObject explosionPrefab;  //爆発プレハブ
    public Button restartButton;        //リスタートボタン

    public AudioClip gameOverClip;      //ゲームオーバー音
    public AudioClip HiscoreSE;      //ハイスコア音

    public GameObject Borders; //ボーダー
    private Animator animator;
 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator= GetComponent<Animator>();

        //初期化時にboosterFrameオブジェクトを非アクティブ
     

        //リスタートボタンの非表示
        restartButton.gameObject.SetActive(false);

        //ハイスコアUIを非表示
        highScoreText.gameObject.SetActive(false);

        //InputSystemのMoveアクションを取得
        moveAction = InputSystem.actions.FindAction("Move");
       
    }

    // Update is called once per frame
    void Update()
    {
       // UpdateScore();

        MovePlayer();

       

        

    }

   
    

    void UpdateScore() {
        elapsedTime += Time.deltaTime;
        score = elapsedTime * scoreMultiplier;
        score = Mathf.FloorToInt(score);
        Debug.Log("経過時間" + score);

        //スコアの更新
        scoreText.text = "Score:" + score;

    }
    
    void MovePlayer()
    {
        //移動量の取得（-1.0f~1.0f）
        Vector2 moveInput = moveAction.ReadValue<Vector2>();

        //移動量の計算
        Vector2 moveValue = moveInput * moveSpeed * Time.deltaTime;

        //プレイヤーの位置に移動量を加算
        transform.position = (Vector2)transform.position + moveValue;

        animator.SetFloat("Vertical", moveInput.y);
        animator.SetFloat("Horizontal", moveInput.x);

     
    }


   


    

    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        // Player オブジェクトが削除される。
        Destroy(gameObject);
        Destroy(Borders);
        // 爆発プレハブの生成
        Instantiate(
        explosionPrefab, // 生成するプレハブ
        transform.position, // 座標
        transform.rotation // 角度
        );

        //リスタートボタンの表示
        restartButton.gameObject.SetActive(true);

        //ハイスコア更新
        UpdateHighScore();

        //音の簡易再生
        AudioSource.PlayClipAtPoint(gameOverClip, Camera.main.transform.position);
    }

    //シーンを再読み込みする
    public void ReloadScene()
    {
        //引数のシーンをロードする
        //今回はアクティブな「Game」シーンが読み込まれる。
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void UpdateHighScore()
    {
        //現在保存されているスコアの確認
        string saveStr = "Score";
        int highScore = 0;

        //Scoreという文字列で値が保存されているかチェック
        if(PlayerPrefs.HasKey(saveStr))
        {
            //存在するならその値を highScoreに保持
            highScore = PlayerPrefs.GetInt(saveStr);
        }

        //今回のスコアを保持しているスコアより大きければハイスコア処理を行う
        int currentScore=Mathf.FloorToInt(score);
        if(currentScore>highScore)
        {
            //ハイスコアを今回のスコアで上書き
            highScore = currentScore;

            //スコアの保存（float → int に変換）
            PlayerPrefs.SetInt(saveStr, highScore);
            PlayerPrefs.Save();

            AudioSource.PlayClipAtPoint(HiscoreSE, Camera.main.transform.position);

        }
        //ハイスコアの表示
        highScoreText.gameObject.SetActive(true);
        highScoreText.text = "High Score:" + highScore;
    }
}
