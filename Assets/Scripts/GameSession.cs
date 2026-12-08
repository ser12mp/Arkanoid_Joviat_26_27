using UnityEngine;

/// <summary>
/// Estat de la partida que s'ha de conservar entre escenes (puntuació, vides i nivell)
/// i el rècord, que es guarda a PlayerPrefs perquè es conservi en tancar el joc.
/// </summary>
public static class GameSession
{
    public const int StartingLives = 3;
    public const int StartingLevel = 1;

    private const string BestScoreKey = "Arkanoid.BestScore";

    public static int Score { get; private set; }
    public static int Lives { get; private set; }
    public static int Level { get; private set; }

    /// <summary>Hi ha una partida en curs (s'ha començat i encara no s'ha acabat).</summary>
    public static bool IsRunning { get; private set; }

    /// <summary>S'ha superat el rècord anterior durant aquesta partida.</summary>
    public static bool NewRecord { get; private set; }

    public static int BestScore => PlayerPrefs.GetInt(BestScoreKey, 0);

    // Si l'editor té el "domain reload" desactivat, les variables estàtiques
    // no es reinicien en tornar a prémer Play: ho fem a mà.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        IsRunning = false;
        Score = 0;
        Lives = StartingLives;
        Level = StartingLevel;
        NewRecord = false;
    }

    public static void StartNewGame()
    {
        Score = 0;
        Lives = StartingLives;
        Level = StartingLevel;
        NewRecord = false;
        IsRunning = true;
    }

    public static void AddScore(int points)
    {
        if (points <= 0) return;

        Score += points;
        if (Score > BestScore)
        {
            PlayerPrefs.SetInt(BestScoreKey, Score);
            PlayerPrefs.Save();
            NewRecord = true;
        }
    }

    public static void AddLife() => Lives++;

    public static void LoseLife() => Lives = Mathf.Max(0, Lives - 1);

    public static void AdvanceLevel() => Level++;

    public static void EndGame()
    {
        IsRunning = false;
        PlayerPrefs.Save();
    }
}
