using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoadButton : MonoBehaviour
{
    public void ReloadScene()
    {

        //引数のシーンをロードする
        //今回は「Game」シーンを開いているので
        //「Game」シーンが読み込まれる
        SceneManager.LoadScene
            (SceneManager.GetActiveScene().name);


    }
}
