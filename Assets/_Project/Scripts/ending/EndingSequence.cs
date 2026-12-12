using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Séquence de fin : écran noir + message, révélation de la pièce avec lumières qui clignotent,
/// écran noir final avec le message, puis bouton RESTART qui relance le jeu.
/// Le son flickerClip démarre dès le chargement de la scène (Awake) et tourne en boucle.
/// </summary>
public sealed class EndingSequence : MonoBehaviour
{
    [SerializeField] EndingScreenUI screen;
    [SerializeField] Light[] roomLights = new Light[0];
    [SerializeField] PlayerInteraction playerInteraction;   // optionnel
    [SerializeField] MonoBehaviour[] lockWhileEnding;        // PlayerMovement, PlayerLook

    [Header("Son")]
    [SerializeField] AudioClip flickerClip;                  // joué dès Awake, en boucle
    [SerializeField, Range(0f, 1f)] float flickerVolume = 1f;

    [Header("Textes")]
    [SerializeField, TextArea(2, 3)] string firstMessage =
        "Congrats, player. You made it till here... but do you really think this is the end?";
    [SerializeField, TextArea(2, 3)] string finalMessage =
        "You can escape the room, but you can't escape your mind.";

    [Header("Timing (secondes)")]
    [SerializeField, Min(0.1f)] float fadeInSeconds = 1.2f;
    [SerializeField, Min(0f)] float firstMessageHold = 4f;
    [SerializeField, Min(0.1f)] float revealSeconds = 1.5f;
    [SerializeField, Min(0.5f)] float flickerSeconds = 5f;
    [SerializeField, Min(0f)] float finalMessageHold = 1.5f;

    [Header("Redémarrage")]
    [SerializeField] string restartSceneName = "WhiteRoom";  // doit être dans Build Settings

    [Header("Test")]
    [SerializeField] bool playOnStart = false;

    bool[] lightWasEnabled;
    AudioSource audioSource;
    bool playing;
    bool restarting;

    void Awake()
    {
        if (!screen)
        {
            Debug.LogError($"{name} : 'screen' (EndingScreenUI) est vide.", this);
            enabled = false;
            return;
        }

        if (roomLights == null) roomLights = new Light[0];

        // On retient l'état de chaque lumière pour le restaurer après le clignotement.
        lightWasEnabled = new bool[roomLights.Length];
        for (int i = 0; i < roomLights.Length; i++)
            lightWasEnabled[i] = roomLights[i] != null && roomLights[i].enabled;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = true;
        audioSource.spatialBlend = 0f;
        audioSource.volume = flickerVolume;

        // Son d'ambiance dès le chargement de la scène.
        if (flickerClip)
        {
            audioSource.clip = flickerClip;
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning($"{name} : 'flickerClip' est vide, aucun son ne sera joué.", this);
        }

        screen.RestartClicked += Restart;
    }

    void OnDestroy()
    {
        if (screen) screen.RestartClicked -= Restart;
    }

    void Start()
    {
        if (playOnStart) Play();
    }

    // Appelez cette méthode depuis votre événement de sortie finale.
    public void Play()
    {
        if (playing || !screen) return;
        playing = true;
        StartCoroutine(Run());
    }

    [ContextMenu("Play Ending")]
    void PlayFromMenu() => Play();

    // ---------- Séquence ----------

    IEnumerator Run()
    {
        LockPlayer();

        // 1. Écran noir et premier message
        screen.SetMessage(firstMessage);
        yield return screen.FadeOverlay(1f, fadeInSeconds);
        yield return screen.FadeMessage(1f, fadeInSeconds);
        yield return new WaitForSecondsRealtime(firstMessageHold);
        yield return screen.FadeMessage(0f, 1f);

        // 2. Révélation de la pièce, lumières qui clignotent
        Coroutine reveal = StartCoroutine(screen.FadeOverlay(0f, revealSeconds));
        yield return StartCoroutine(Flicker(flickerSeconds));
        yield return reveal;

        // 3. Nouvel écran noir avec le message final
        yield return screen.FadeOverlay(1f, 1f);
        screen.SetMessage(finalMessage);
        yield return screen.FadeMessage(1f, 1.5f);
        yield return new WaitForSecondsRealtime(finalMessageHold);

        // 4. Bouton RESTART
        screen.ShowRestartButton(true);
    }

    IEnumerator Flicker(float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            // Allumé ou éteint au hasard, avec des pauses irrégulières
            SetLights(UnityEngine.Random.value > 0.45f);
            float step = UnityEngine.Random.Range(0.03f, 0.3f);
            yield return new WaitForSeconds(step);
            elapsed += step;
        }

        RestoreLights();
    }

    void SetLights(bool on)
    {
        for (int i = 0; i < roomLights.Length; i++)
        {
            if (roomLights[i]) roomLights[i].enabled = on && lightWasEnabled[i];
        }
    }

    void RestoreLights()
    {
        for (int i = 0; i < roomLights.Length; i++)
        {
            if (roomLights[i]) roomLights[i].enabled = lightWasEnabled[i];
        }
    }

    void LockPlayer()
    {
        if (playerInteraction) playerInteraction.Lock();

        if (lockWhileEnding != null)
        {
            foreach (MonoBehaviour behaviour in lockWhileEnding)
                if (behaviour) behaviour.enabled = false;
        }

        // Le curseur doit être visible pour cliquer sur RESTART.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // ---------- Redémarrage ----------

    void Restart()
    {
        if (restarting) return;
        restarting = true;

        Time.timeScale = 1f;
        GameSessionTimer.Reset();
        SceneManager.LoadScene(restartSceneName);
    }
}