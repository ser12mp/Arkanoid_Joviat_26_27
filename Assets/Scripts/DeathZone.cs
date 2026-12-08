using UnityEngine;

/// <summary>
/// Zona de sota la pala. Avisa el GameManager quan hi cau una pilota.
/// (Els power-ups que hi cauen es destrueixen ells mateixos.)
/// </summary>
public class DeathZone : MonoBehaviour
{
    public GameManager gm;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Ball ball = other.GetComponent<Ball>();
        if (ball != null) gm.OnBallLost(ball);
    }
}
