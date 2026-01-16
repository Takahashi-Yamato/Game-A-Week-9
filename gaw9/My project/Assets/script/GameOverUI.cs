using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public Text resultText;

    void Start()
    {
        resultText.text =
            "CLEAR : " + GameData.clearCount + " ‰ñ";
    }

    public void Retry()
    {
        SceneManager.LoadScene("SampleScene"); // ƒƒCƒ“ƒQ[ƒ€
    }
}
