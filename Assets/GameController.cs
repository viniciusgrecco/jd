using UnityEngine;

public static class GameController
{
    private static int collectableCount;
    private static int score;
    private static float timeRemaining;
    private static float elapsedTime;
    private static int lives;
    private static bool isRunning;

    public static int Score => score;
    public static float TimeRemaining => timeRemaining;
    public static float ElapsedTime => elapsedTime;
    public static int Lives => lives;
    public static bool IsRunning => isRunning;

    public static bool gameOver => collectableCount <= 0 || timeRemaining <= 0f || lives <= 0;
    public static bool Won => collectableCount <= 0 && lives > 0 && timeRemaining > 0f;

    public static void Init(int totalCollectables, float timeLimit = 60f, int startLives = 3)
    {
        collectableCount = Mathf.Max(0, totalCollectables);
        score = 0;
        timeRemaining = timeLimit;
        elapsedTime = 0f;
        lives = startLives;
        isRunning = true;
    }

    public static void UpdateTimer(float delta)
    {
        if (!isRunning) return;
        elapsedTime += delta;
        timeRemaining = Mathf.Max(0f, timeRemaining - delta);
        if (gameOver) isRunning = false;
    }

    public static void Collect()
    {
        if (collectableCount <= 0) return;
        collectableCount--;
        score++;
        timeRemaining += 10f; // cada coletável bônus de 10 segundos
    }

    public static void LoseLife()
    {
        if (lives > 0) lives--;
    }
}
