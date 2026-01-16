using UnityEngine;
using UnityEngine.SceneManagement;

public class CollisionHandeler : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 0.5f; // Vertraag de lading van het level met een halve seconde
    [SerializeField] AudioClip succes; // Audioclip voor succes
    [SerializeField] AudioClip crash; // Audioclip voor crash

    [SerializeField] ParticleSystem succesParticles; // Deeltjes effect voor succes
    [SerializeField] ParticleSystem crashParticles; // Deeltjes effect voor crash

    AudioSource audioSource; // Bron van het geluid
    bool isTransitioning = false; // Of we momenteel in een overgang zijn
    bool collisionDisable = false; // Of botsingen uitgeschakeld zijn

    void Start()
    {
        audioSource = GetComponent<AudioSource>(); // Haal de AudioSource component op
    }

    void Update()
    {
        RespondToDebugKeys(); // Reageer op debug toetsen
    }

    void RespondToDebugKeys()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            LoadNextLevel(); // Laad het volgende level
        }
        else if (Input.GetKeyDown(KeyCode.C))
        {
            collisionDisable = !collisionDisable; // Schakel botsingen aan/uit
        }
    }

    void OnCollisionEnter(Collision other)
    {
        if (isTransitioning || collisionDisable) { return; } // Als we in overgang zijn of botsingen uitgeschakeld zijn, doe dan niets

        switch (other.gameObject.tag)
        {
            case "Friendly":
                Debug.Log("Dit object is vriendelijk");
                break;
            case "Finish":
                StartSuccesSequence(); // Start de succes sequence
                break;
            default:
                StartCrashSequence(); // Start de crash sequence
                break;
        }
    }

    void StartCrashSequence()
    {
        isTransitioning = true; // We zijn nu in een overgang
        audioSource.Stop(); // Stop huidig geluid
        audioSource.PlayOneShot(crash); // Speel crash geluid
        crashParticles.Play(); // Speel crash deeltjes effect
        GetComponent<Mvnt>().enabled = false; // Schakel de beweging component uit
        Invoke("ReloadLevel", levelLoadDelay); // Herlaad het level na een vertraging
    }

    void StartSuccesSequence()
    {
        isTransitioning = true; // We zijn nu in een overgang
        audioSource.Stop(); // Stop huidig geluid
        audioSource.PlayOneShot(succes); // Speel succes geluid
        succesParticles.Play(); // Speel succes deeltjes effect
        GetComponent<Mvnt>().enabled = false; // Schakel de beweging component uit
        Invoke("LoadNextLevel", levelLoadDelay); // Laad het volgende level na een vertraging
    }

    void LoadNextLevel()
    {
        int currentsceneIndex = SceneManager.GetActiveScene().buildIndex; // Huidige scene index
        int NextSceneIndex = currentsceneIndex + 1; // Volgende scene index
        if (NextSceneIndex == SceneManager.sceneCountInBuildSettings)
        {
            NextSceneIndex = 0; // Als we aan het einde zijn, ga dan terug naar de eerste scene
        }
        SceneManager.LoadScene(NextSceneIndex); // Laad de volgende scene
    }

    void ReloadLevel()
    {
        int currentsceneIndex = SceneManager.GetActiveScene().buildIndex; // Huidige scene index
        SceneManager.LoadScene(currentsceneIndex); // Herlaad de huidige scene
    }
}
