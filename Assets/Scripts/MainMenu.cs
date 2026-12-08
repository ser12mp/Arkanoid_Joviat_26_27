using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Menú principal: mostra el rècord i permet començar una partida nova.
/// </summary>
public class MainMenu : MonoBehaviour
{
    public TextMeshProUGUI bestScoreText;

    private void Start()
    {
        bestScoreText.text = "Rècord: " + GameSession.BestScore;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)) Play();
    }

    // Botó "Jugar"
    public void Play()
    {
        AudioManager.Play(Sfx.Click);
        GameSession.StartNewGame();
        SceneManager.LoadScene(GameManager.GameSceneName);
    }

    // Botó "Sortir"
    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
