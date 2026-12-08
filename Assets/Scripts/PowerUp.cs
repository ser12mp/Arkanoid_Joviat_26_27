using System.Collections.Generic;
using TMPro;
using UnityEngine;

public enum PowerUpType
{
    MultiBall,
    ExtraLife,
    WidePaddle,
    Piercing,
}

/// <summary>
/// Càpsula que cau d'un brick destruït. Si la pala la toca s'aplica l'efecte;
/// si cau fora del camp de joc desapareix sense fer res.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PowerUp : MonoBehaviour
{
    private const float FallSpeed = 2.5f;
    private const float DestroyBelowY = -7f;
    private static readonly Vector2 Size = new Vector2(0.9f, 0.38f);

    private static readonly List<PowerUp> active = new List<PowerUp>();

    private Rigidbody2D rb;
    private bool collected;

    public PowerUpType Type { get; private set; }

    public static string Label(PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.MultiBall: return "M";
            case PowerUpType.ExtraLife: return "+1";
            case PowerUpType.WidePaddle: return "W";
            default: return "P";
        }
    }

    public static Color ColorOf(PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.MultiBall: return new Color(0.25f, 0.6f, 1f);
            case PowerUpType.ExtraLife: return new Color(0.3f, 0.9f, 0.35f);
            case PowerUpType.WidePaddle: return new Color(1f, 0.85f, 0.2f);
            default: return new Color(1f, 0.3f, 0.25f);
        }
    }

    /// <summary>Crea el power-up per codi: cos de color, lletra identificativa i física.</summary>
    public static PowerUp Spawn(PowerUpType type, Vector3 position, Sprite bodySprite)
    {
        GameObject root = new GameObject("PowerUp " + type);
        root.transform.position = position;

        GameObject body = new GameObject("Body");
        body.transform.SetParent(root.transform, false);
        SpriteRenderer bodyRenderer = body.AddComponent<SpriteRenderer>();
        bodyRenderer.sprite = bodySprite;
        bodyRenderer.color = ColorOf(type);
        bodyRenderer.sortingOrder = 5;
        Vector2 spriteSize = bodySprite.bounds.size;
        body.transform.localScale = new Vector3(Size.x / spriteSize.x, Size.y / spriteSize.y, 1f);

        GameObject label = new GameObject("Label");
        label.transform.SetParent(root.transform, false);
        TextMeshPro text = label.AddComponent<TextMeshPro>();
        text.text = Label(type);
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.black;
        text.fontStyle = FontStyles.Bold;
        text.enableAutoSizing = true;
        text.fontSizeMin = 0.5f;
        text.fontSizeMax = 4f;
        text.rectTransform.sizeDelta = Size;
        text.sortingOrder = 6;

        BoxCollider2D trigger = root.AddComponent<BoxCollider2D>();
        trigger.size = Size;
        trigger.isTrigger = true;

        Rigidbody2D body2D = root.AddComponent<Rigidbody2D>();
        body2D.bodyType = RigidbodyType2D.Dynamic;
        body2D.gravityScale = 0f;
        body2D.freezeRotation = true;

        PowerUp powerUp = root.AddComponent<PowerUp>();
        powerUp.Type = type;
        return powerUp;
    }

    public static void DestroyAll()
    {
        for (int i = active.Count - 1; i >= 0; i--)
        {
            if (active[i] != null) Destroy(active[i].gameObject);
        }
    }

    private void Awake() => rb = GetComponent<Rigidbody2D>();

    private void OnEnable() => active.Add(this);

    private void OnDisable() => active.Remove(this);

    private void FixedUpdate()
    {
        rb.linearVelocity = Vector2.down * FallSpeed;
        if (transform.position.y < DestroyBelowY) Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        if (other.GetComponent<Player>() != null)
        {
            collected = true;
            GameManager.Instance?.OnPowerUpCollected(Type);
            Destroy(gameObject);
        }
        else if (other.GetComponent<DeathZone>() != null)
        {
            // Ha caigut fora del camp: desapareix sense aplicar l'efecte.
            Destroy(gameObject);
        }
    }
}
