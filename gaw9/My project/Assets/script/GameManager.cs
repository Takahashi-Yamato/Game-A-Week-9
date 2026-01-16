using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public NoteVisual[] notes;
    public float playInterval = 0.6f;

    List<int> sequence = new List<int>();
    int inputIndex = 0;
    bool isPlayerTurn = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        StartGame();
    }

    void StartGame()
    {
        sequence.Clear();
        StartNextRound();
    }

    void StartNextRound()
    {
        inputIndex = 0;
        isPlayerTurn = false;

        // ⭐ ここが最重要：1音だけ追加
        sequence.Add(Random.Range(0, notes.Length));

        StartCoroutine(PlaySequence());
    }

    IEnumerator PlaySequence()
    {
        yield return new WaitForSeconds(1f);

        foreach (int index in sequence)
        {
            notes[index].PlayNote();
            yield return new WaitForSeconds(playInterval);
        }

        // ⭐ 再生が終わるまで入力禁止
        isPlayerTurn = true;
    }

    public void OnPlayerInput(int noteIndex)
    {
        if (!isPlayerTurn) return;

        notes[noteIndex].PlayNote();

        // 正解チェック
        if (sequence[inputIndex] == noteIndex)
        {
            inputIndex++;

            // 全部成功
            if (inputIndex >= sequence.Count)
            {
                Invoke(nameof(StartNextRound), 1f);
            }
        }
        else
        {
            GameOver();
        }
    }

    void GameOver()
    {
        Debug.Log("Game Over!");

        // 今まで成功した回数
        GameData.clearCount = sequence.Count - 1;

        SceneManager.LoadScene("GameOverScene");
    }

}
