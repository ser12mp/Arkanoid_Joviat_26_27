using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Construeix la graella de bricks de cada nivell. Com més alt és el nivell,
/// més files hi ha i més bricks resistents apareixen (sobretot a les files de dalt).
/// La posició del BrickManager marca el centre de la fila superior.
/// </summary>
public class BrickManager : MonoBehaviour
{
    public GameObject brickPrefab;

    [Min(1)] public int columns = 9;
    [Min(0f)] public float spacing = 0.12f;

    [Header("Progressió")]
    [Min(1)] public int firstLevelRows = 4;
    [Min(1)] public int maxRows = 7;
    [Tooltip("Probabilitat de bricks de 2 impactes al nivell 1 i increment per nivell.")]
    [Range(0f, 1f)] public float resistantChanceBase = 0.15f;
    [Range(0f, 1f)] public float resistantChancePerLevel = 0.08f;
    [Range(0f, 1f)] public float maxChancePerType = 0.4f;

    private readonly List<Brick> bricks = new List<Brick>();

    public int RowsForLevel(int level) => Mathf.Min(firstLevelRows + (level - 1), maxRows);

    /// <summary>Crea els bricks del nivell i en retorna la quantitat.</summary>
    public int BuildLevel(int level)
    {
        bricks.Clear();

        if (brickPrefab == null)
        {
            Debug.LogError("Cal assignar el prefab del brick al BrickManager.", this);
            return 0;
        }

        SpriteRenderer brickRenderer = brickPrefab.GetComponent<SpriteRenderer>();
        if (brickRenderer == null || brickRenderer.sprite == null)
        {
            Debug.LogError("El prefab del brick ha de tenir un SpriteRenderer amb un sprite.", this);
            return 0;
        }

        int rows = RowsForLevel(level);

        // La mida del brick inclou l'escala del prefab.
        Vector3 brickSize = Vector3.Scale(brickRenderer.sprite.bounds.size, brickPrefab.transform.localScale);
        float stepX = Mathf.Abs(brickSize.x) + spacing;
        float stepY = Mathf.Abs(brickSize.y) + spacing;
        float startX = -(columns - 1) * stepX / 2f;

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                GameObject brickObject = Instantiate(brickPrefab, transform);
                brickObject.transform.localPosition = new Vector3(startX + column * stepX, -row * stepY, 0f);

                Brick brick = brickObject.GetComponent<Brick>();
                brick.Setup(RollResistance(level, row, rows));
                bricks.Add(brick);
            }
        }

        return bricks.Count;
    }

    public void SetPiercing(bool piercing)
    {
        foreach (Brick brick in bricks)
        {
            if (brick != null) brick.SetPiercing(piercing);
        }
    }

    /// <summary>
    /// Tria la resistència d'un brick. Les probabilitats creixen amb el nivell
    /// i les files superiors tenen més opcions de ser resistents.
    /// </summary>
    private int RollResistance(int level, int row, int rows)
    {
        float rowFactor = rows > 1 ? Mathf.Lerp(1.5f, 0.5f, (float)row / (rows - 1)) : 1f;

        float chance3 = Mathf.Min(resistantChancePerLevel * (level - 1), maxChancePerType) * rowFactor;
        float chance2 = Mathf.Min(resistantChanceBase + resistantChancePerLevel * (level - 1), maxChancePerType) * rowFactor;

        float roll = Random.value;
        if (roll < chance3) return 3;
        if (roll < chance3 + chance2) return 2;
        return 1;
    }
}
