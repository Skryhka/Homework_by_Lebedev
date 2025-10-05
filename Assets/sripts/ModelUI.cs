using TMPro;
using UnityEngine;
using UnityEngine.UI;

using static GameResult;

public class InputControler : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputCount;

    [SerializeField] private TMP_InputField inputCountWin;

    [SerializeField] private TMP_InputField inputCountDraw;

    [SerializeField] private TMP_Text countResultTMP;

    [SerializeField] private TMP_Text resultTMP;

    [SerializeField] private Button rollButton;

    [SerializeField] private GameControler gameControler;

    
    private void Awake()
    {
        inputCount.onEndEdit.AddListener(OnInputCount);
        inputCountWin.onEndEdit.AddListener(OnInputCountWin);
        inputCountDraw.onEndEdit.AddListener(OnInputCountDraw);
        rollButton.onClick.AddListener(gameControler.CreateCubes);
        GameControler.CheckDiceCountResults += pointsLine => countResultTMP.text = pointsLine;
        GameControler.CheckDiceResult += UpdateUI;
    }

    private void OnInputCount(string text)
    {
        if (int.TryParse(text, out var value))
            gameControler.CountOfBones = value;
        else
            inputCount.text = string.Empty;
    }

    private void OnInputCountWin(string text)
    {
        if (int.TryParse(text, out var value))
            gameControler.CountOfWin = value;
        else
            inputCount.text = string.Empty;
    }

    private void OnInputCountDraw(string text)
    {
        if (int.TryParse(text, out var value))
            gameControler.CountOfDraw = value;
        else
            inputCount.text = string.Empty;
    }

    private void UpdateUI(GameResult result)
    {
        switch (result)
        {
            case GameResult.Win:
                resultTMP.text = "You win!!";
                break;

            case GameResult.Draw:
                resultTMP.text = "Draw:/";
                break;

            case GameResult.Lose:
                resultTMP.text = "You lose:(";
                break;
        }
    }
}
