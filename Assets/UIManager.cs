using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text livesText;

    [Header("End Panel")]
    [SerializeField] private GameObject endGamePanel;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text finalTimeText;
    [SerializeField] private TMP_Text finalScoreText;

    private bool panelShown;

    void Start()
    {
        int totalCollectables = GameObject.FindGameObjectsWithTag("coletavel").Length;
        GameController.Init(totalCollectables);

        if (endGamePanel == null)
            endGamePanel = FindInScene("EndGamePanel");

        if (endGamePanel != null)
            endGamePanel.SetActive(false);
        else
            Debug.LogWarning("UIManager: EndGamePanel nao encontrado na cena.");

        panelShown = false;
    }

    void Update()
    {
        GameController.UpdateTimer(Time.deltaTime);
        UpdateHUD();

        if (!panelShown && GameController.gameOver)
            ShowEndPanel();
    }

    private void UpdateHUD()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {GameController.Score}";

        if (timerText != null)
        {
            float t = GameController.TimeRemaining;
            timerText.text = $"{Mathf.FloorToInt(t / 60):00}:{Mathf.FloorToInt(t % 60):00}";
        }

        if (livesText != null)
            livesText.text = $"Vidas: {GameController.Lives}";
    }

    private void ShowEndPanel()
    {
        panelShown = true;

        if (endGamePanel != null)
            endGamePanel.SetActive(true);

        if (resultText != null)
            resultText.text = GameController.Won ? "VOCÊ VENCEU!" : "GAME OVER";

        if (finalTimeText != null)
        {
            float e = GameController.ElapsedTime;
            finalTimeText.text = $"Tempo: {Mathf.FloorToInt(e / 60):00}:{Mathf.FloorToInt(e % 60):00}";
        }

        if (finalScoreText != null)
            finalScoreText.text = $"Coletáveis: {GameController.Score}";
    }

    public void RestartGame() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    public void GoToMenu() => SceneManager.LoadScene(0);

    private GameObject FindInScene(string objectName)
    {
        foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            foreach (var child in root.GetComponentsInChildren<Transform>(true))
                if (child.name == objectName)
                    return child.gameObject;
        return null;
    }
}
