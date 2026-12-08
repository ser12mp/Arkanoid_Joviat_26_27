/// <summary>
/// Regles de puntuació del joc (explicades també al README).
/// </summary>
public static class ScoreRules
{
    /// <summary>Impacte en un brick resistent que encara no es trenca.</summary>
    public const int ImpactPoints = 10;

    /// <summary>Punts per cada punt de resistència del brick destruït (es multiplica pel nivell).</summary>
    public const int DestroyPointsPerResistance = 50;

    /// <summary>Recollir qualsevol power-up.</summary>
    public const int PowerUpPoints = 25;

    /// <summary>Bonus en completar un nivell (es multiplica pel nivell).</summary>
    public const int LevelClearBonus = 500;

    public static int BrickDestroyed(int resistance, int level) => DestroyPointsPerResistance * resistance * level;

    public static int LevelCleared(int level) => LevelClearBonus * level;
}
