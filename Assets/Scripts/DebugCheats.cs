using UnityEngine;

/// <summary>
/// Dreceres de prova (només a l'editor i a les builds de desenvolupament):
/// 1-4 deixen caure un power-up damunt la pala i N destrueix tots els bricks del nivell.
/// </summary>
public class DebugCheats : MonoBehaviour
{
    private Player player;

    private void Awake() => player = FindFirstObjectByType<Player>();

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) Drop(PowerUpType.MultiBall);
        if (Input.GetKeyDown(KeyCode.Alpha2)) Drop(PowerUpType.ExtraLife);
        if (Input.GetKeyDown(KeyCode.Alpha3)) Drop(PowerUpType.WidePaddle);
        if (Input.GetKeyDown(KeyCode.Alpha4)) Drop(PowerUpType.Piercing);

        if (Input.GetKeyDown(KeyCode.N))
        {
            foreach (Brick brick in FindObjectsByType<Brick>(FindObjectsSortMode.None)) brick.ForceBreak();
        }
    }

    private void Drop(PowerUpType type)
    {
        Sprite sprite = player.GetComponent<SpriteRenderer>().sprite;
        PowerUp.Spawn(type, player.transform.position + Vector3.up * 2.5f, sprite);
    }
}
