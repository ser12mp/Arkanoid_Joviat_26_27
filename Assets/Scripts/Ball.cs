using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Moviment de la pilota: velocitat constant, sortida cap avall amb inclinació,
/// rebot controlat per la pala i protecció contra trajectòries gairebé horitzontals.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Ball : MonoBehaviour
{
    private static readonly List<Ball> active = new List<Ball>();

    /// <summary>Totes les pilotes que hi ha ara mateix a l'escena.</summary>
    public static IReadOnlyList<Ball> Active => active;

    [Header("Velocitat (unitats/segon)")]
    [SerializeField] private float baseSpeed = 7f;
    [SerializeField] private float speedPerLevel = 0.4f;
    [SerializeField] private float maxSpeed = 10f;

    [Header("Sortida (graus respecte de la vertical)")]
    [SerializeField] private float launchAngleMin = 12f;
    [SerializeField] private float launchAngleMax = 28f;

    [Header("Rebot amb la pala")]
    [Tooltip("Graus que s'afegeixen per cada unitat/segon de velocitat de la pala.")]
    [SerializeField] private float paddleVelocityInfluence = 1.5f;
    [Tooltip("Graus que s'afegeixen si la pilota toca l'extrem de la pala.")]
    [SerializeField] private float hitOffsetInfluence = 15f;
    [Tooltip("Angle màxim de rebot respecte de la vertical.")]
    [SerializeField] private float maxBounceAngle = 60f;

    [Header("Trajectòries jugables")]
    [Tooltip("Angle mínim respecte de l'horitzontal: evita trajectòries gairebé horitzontals.")]
    [SerializeField] private float minAngleFromHorizontal = 20f;

    [Header("Aspecte")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color piercingColor = new Color(1f, 0.35f, 0.25f);

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private float speed;

    public bool IsMoving { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        spriteRenderer = GetComponent<SpriteRenderer>();
        // Una pilota clonada durant l'efecte perforant no ha d'heretar-ne el color.
        SetPiercingLook(false);

        speed = Mathf.Min(baseSpeed + speedPerLevel * (GameSession.Level - 1), maxSpeed);
    }

    private void OnEnable()
    {
        // Les pilotes no xoquen entre elles (multibola).
        Collider2D ownCollider = GetComponent<Collider2D>();
        foreach (Ball other in active)
        {
            Physics2D.IgnoreCollision(ownCollider, other.GetComponent<Collider2D>());
        }
        active.Add(this);
    }

    private void OnDisable() => active.Remove(this);

    /// <summary>Direcció de sortida: cap avall, amb una inclinació aleatòria cap a un costat.</summary>
    public Vector2 RandomLaunchDirection()
    {
        float angle = Random.Range(launchAngleMin, launchAngleMax) * (Random.value < 0.5f ? -1f : 1f);
        return DirectionFromVertical(angle, goingUp: false);
    }

    public void Launch(Vector2 direction)
    {
        IsMoving = true;
        rb.linearVelocity = KeepPlayable(direction.normalized) * speed;
    }

    public void Stop()
    {
        IsMoving = false;
        rb.linearVelocity = Vector2.zero;
    }

    public void PlaceAt(Vector3 position)
    {
        Stop();
        rb.position = position;
        transform.position = position;
    }

    /// <summary>Direcció actual del moviment (o cap avall si està aturada).</summary>
    public Vector2 Direction => rb.linearVelocity.sqrMagnitude > 0.0001f ? rb.linearVelocity.normalized : Vector2.down;

    public void SetPiercingLook(bool piercing)
    {
        if (spriteRenderer != null) spriteRenderer.color = piercing ? piercingColor : normalColor;
    }

    private void FixedUpdate()
    {
        if (!IsMoving) return;

        // Mantenim la velocitat constant i una trajectòria jugable després de cada rebot.
        rb.linearVelocity = KeepPlayable(Direction) * speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Player player = collision.collider.GetComponent<Player>();
        if (player != null)
        {
            BounceOffPaddle(player);
            AudioManager.Play(Sfx.PaddleHit);
        }
        else if (collision.collider.GetComponent<Brick>() == null)
        {
            // Els bricks ja reprodueixen el seu propi so.
            AudioManager.Play(Sfx.WallHit);
        }
    }

    /// <summary>
    /// Partim del rebot físic i el modifiquem lleugerament segons el moviment
    /// de la pala i el punt d'impacte, limitant l'angle final.
    /// </summary>
    private void BounceOffPaddle(Player player)
    {
        // Si la pilota toca el lateral de la pala per sota, no la forcem cap amunt.
        if (transform.position.y < player.transform.position.y) return;

        Vector2 v = rb.linearVelocity;
        float currentAngle = Mathf.Atan2(v.x, Mathf.Abs(v.y)) * Mathf.Rad2Deg;

        float offset = Mathf.Clamp((transform.position.x - player.transform.position.x) / player.HalfWidth, -1f, 1f);
        float newAngle = currentAngle
                         + player.Velocity.x * paddleVelocityInfluence
                         + offset * hitOffsetInfluence;
        newAngle = Mathf.Clamp(newAngle, -maxBounceAngle, maxBounceAngle);

        rb.linearVelocity = KeepPlayable(DirectionFromVertical(newAngle, goingUp: true)) * speed;
    }

    private Vector2 KeepPlayable(Vector2 dir)
    {
        float minY = Mathf.Sin(minAngleFromHorizontal * Mathf.Deg2Rad);
        if (Mathf.Abs(dir.y) >= minY) return dir;

        float signY = dir.y > 0f ? 1f : -1f;
        float signX = dir.x >= 0f ? 1f : -1f;
        float cos = Mathf.Cos(minAngleFromHorizontal * Mathf.Deg2Rad);
        return new Vector2(signX * cos, signY * minY);
    }

    private static Vector2 DirectionFromVertical(float degrees, bool goingUp)
    {
        float rad = degrees * Mathf.Deg2Rad;
        return new Vector2(Mathf.Sin(rad), (goingUp ? 1f : -1f) * Mathf.Cos(rad));
    }
}
