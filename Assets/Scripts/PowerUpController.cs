using System.Text;
using UnityEngine;

/// <summary>
/// Decideix quan cau un power-up i aplica els seus efectes.
/// Els efectes temporals (pala ampliada i pilota perforant) tenen un temporitzador:
/// si es torna a recollir un efecte actiu, el temporitzador torna a començar (no s'acumula).
/// </summary>
public class PowerUpController : MonoBehaviour
{
    [Header("Caiguda")]
    [Range(0f, 1f)] public float dropChance = 0.2f;
    [Tooltip("Pes de cada tipus: MultiBall, ExtraLife, WidePaddle, Piercing.")]
    public int[] dropWeights = { 3, 1, 3, 3 };

    [Header("Multibola")]
    public int extraBalls = 2;
    public int maxBalls = 6;
    public float multiBallSpreadAngle = 30f;

    [Header("Pala ampliada")]
    public float widePaddleMultiplier = 1.5f;
    public float widePaddleDuration = 10f;

    [Header("Pilota perforant")]
    public float piercingDuration = 8f;

    private Player player;
    private BrickManager brickManager;
    private float widePaddleTimeLeft;
    private float piercingTimeLeft;

    public bool IsPiercing => piercingTimeLeft > 0f;

    public void Init(Player paddle, BrickManager bricks)
    {
        player = paddle;
        brickManager = bricks;
    }

    private void Update()
    {
        if (widePaddleTimeLeft > 0f)
        {
            widePaddleTimeLeft -= Time.deltaTime;
            if (widePaddleTimeLeft <= 0f) EndWidePaddle();
        }

        if (piercingTimeLeft > 0f)
        {
            piercingTimeLeft -= Time.deltaTime;
            if (piercingTimeLeft <= 0f) EndPiercing();
        }
    }

    /// <summary>Amb una certa probabilitat, deixa caure un power-up aleatori.</summary>
    public void TryDrop(Vector3 position, Sprite sprite)
    {
        if (sprite == null || Random.value > dropChance) return;
        PowerUp.Spawn(RandomType(), position, sprite);
    }

    public void Apply(PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.MultiBall: SpawnExtraBalls(); break;
            case PowerUpType.ExtraLife: GameManager.Instance.AddLife(); break;
            case PowerUpType.WidePaddle: StartWidePaddle(); break;
            case PowerUpType.Piercing: StartPiercing(); break;
        }
    }

    /// <summary>Cancel·la tots els efectes temporals (en perdre una vida o acabar el nivell).</summary>
    public void ClearAll()
    {
        if (widePaddleTimeLeft > 0f) EndWidePaddle();
        if (piercingTimeLeft > 0f) EndPiercing();
    }

    /// <summary>Text per al marcador amb els efectes actius i el temps restant.</summary>
    public string DescribeActiveEffects()
    {
        StringBuilder text = new StringBuilder();
        if (widePaddleTimeLeft > 0f) text.AppendLine($"Pala ampliada: {Mathf.CeilToInt(widePaddleTimeLeft)}s");
        if (piercingTimeLeft > 0f) text.AppendLine($"Perforant: {Mathf.CeilToInt(piercingTimeLeft)}s");
        if (Ball.Active.Count > 1) text.AppendLine($"Pilotes: {Ball.Active.Count}");
        return text.ToString();
    }

    private void SpawnExtraBalls()
    {
        Ball source = null;
        foreach (Ball ball in Ball.Active)
        {
            if (ball.IsMoving) { source = ball; break; }
        }
        if (source == null) return;

        int toAdd = Mathf.Min(extraBalls, maxBalls - Ball.Active.Count);
        Vector2 baseDirection = source.Direction;
        for (int i = 0; i < toAdd; i++)
        {
            // Repartim les noves pilotes a banda i banda de la direcció original.
            float angle = multiBallSpreadAngle * (i % 2 == 0 ? 1 : -1) * (1 + i / 2);
            Ball clone = Instantiate(source, source.transform.position, Quaternion.identity);
            clone.name = "Ball (extra)";
            clone.Launch(Quaternion.Euler(0f, 0f, angle) * baseDirection);
            clone.SetPiercingLook(IsPiercing);
        }
    }

    private void StartWidePaddle()
    {
        widePaddleTimeLeft = widePaddleDuration;
        player.SetWidthMultiplier(widePaddleMultiplier);
    }

    private void EndWidePaddle()
    {
        widePaddleTimeLeft = 0f;
        player.SetWidthMultiplier(1f);
    }

    private void StartPiercing()
    {
        piercingTimeLeft = piercingDuration;
        SetPiercing(true);
    }

    private void EndPiercing()
    {
        piercingTimeLeft = 0f;
        SetPiercing(false);
    }

    private void SetPiercing(bool piercing)
    {
        brickManager.SetPiercing(piercing);
        foreach (Ball ball in Ball.Active) ball.SetPiercingLook(piercing);
    }

    private PowerUpType RandomType()
    {
        int total = 0;
        foreach (int weight in dropWeights) total += weight;

        int roll = Random.Range(0, total);
        for (int i = 0; i < dropWeights.Length; i++)
        {
            if (roll < dropWeights[i]) return (PowerUpType)i;
            roll -= dropWeights[i];
        }
        return PowerUpType.MultiBall;
    }
}
