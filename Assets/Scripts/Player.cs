using UnityEngine;

/// <summary>
/// Pala del jugador. Es mou amb un Rigidbody2D cinemàtic perquè la física
/// conegui la seva posició, i calcula la seva velocitat per influir en el rebot.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    public float speed = 10f;
    public KeyCode keyLeft = KeyCode.A;
    public KeyCode keyRight = KeyCode.D;

    public GameObject border_right;
    public GameObject border_left;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector3 baseScale;
    private Collider2D leftWall;
    private Collider2D rightWall;

    /// <summary>Velocitat real de la pala en l'últim pas de física.</summary>
    public Vector2 Velocity { get; private set; }

    public float HalfWidth => spriteRenderer.sprite.bounds.extents.x * Mathf.Abs(transform.localScale.x);

    public bool InputEnabled { get; set; } = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseScale = transform.localScale;

        if (border_left != null) leftWall = border_left.GetComponent<Collider2D>();
        if (border_right != null) rightWall = border_right.GetComponent<Collider2D>();
    }

    private void FixedUpdate()
    {
        float input = 0f;
        if (InputEnabled)
        {
            if (Input.GetKey(keyRight) || Input.GetKey(KeyCode.RightArrow)) input += 1f;
            if (Input.GetKey(keyLeft) || Input.GetKey(KeyCode.LeftArrow)) input -= 1f;
        }

        Vector2 position = rb.position;
        float targetX = ClampX(position.x + input * speed * Time.fixedDeltaTime);

        Velocity = new Vector2((targetX - position.x) / Time.fixedDeltaTime, 0f);
        rb.MovePosition(new Vector2(targetX, position.y));
    }

    /// <summary>Canvia l'amplada de la pala (1 = mida original). L'escala també amplia el col·lisionador.</summary>
    public void SetWidthMultiplier(float multiplier)
    {
        transform.localScale = new Vector3(baseScale.x * multiplier, baseScale.y, baseScale.z);

        // Si en créixer la pala queda dins d'una paret, la recol·loquem.
        Vector2 position = rb.position;
        position.x = ClampX(position.x);
        rb.position = position;
        transform.position = position;
    }

    private float ClampX(float x)
    {
        float min = leftWall != null ? leftWall.bounds.max.x + HalfWidth : float.MinValue;
        float max = rightWall != null ? rightWall.bounds.min.x - HalfWidth : float.MaxValue;
        return min > max ? (min + max) / 2f : Mathf.Clamp(x, min, max);
    }
}
