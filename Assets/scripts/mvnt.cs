using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Mvnt : MonoBehaviour
{
    [SerializeField] float mainThrust = 1000f; // Hoofd stuwkracht
    [SerializeField] float rotationThrust = 100f; // Rotatiestuwkracht
    [SerializeField] AudioClip mainEngine; // Audioclip voor de hoofdmotor

    [SerializeField] ParticleSystem boostParticles; // Deeltjes effect voor boost

    Rigidbody myRigidbody; // Rigidbody component
    AudioSource audioSource; // Bron van het geluid

    // Start wordt één keer aangeroepen voordat de update loop begint
    void Start()
    {
        audioSource = GetComponent<AudioSource>(); // Haal de AudioSource component op
        myRigidbody = GetComponent<Rigidbody>(); // Haal de Rigidbody component op
    }

    // Update wordt één keer per frame aangeroepen
    void Update()
    {
        ProcessThrust(); // Verwerk stuwkracht input
        ProcessRotation(); // Verwerk rotatie input
    }

    void ProcessThrust()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            StartThrusting(); // Start stuwkracht
        }
        else
        {
            StopThrusting(); // Stop stuwkracht
        }
    }

    void StopThrusting()
    {
        audioSource.Stop(); // Stop het afspelen van geluid
        boostParticles.Stop(); // Stop de boost deeltjes
    }

    void StartThrusting()
    {
        myRigidbody.AddRelativeForce(Vector3.up * mainThrust * Time.deltaTime); // Voeg relatieve kracht toe naar boven
        if (!audioSource.isPlaying)
        {
            audioSource.PlayOneShot(mainEngine); // Speel het hoofdmotor geluid af
        }
        if (!boostParticles.isPlaying)
        {
            boostParticles.Play(); // Speel de boost deeltjes af
        }
    }

    void ProcessRotation()
    {
        if (Input.GetKey(KeyCode.A))
        {
            TurnLeft(); // Draai naar links
        }
        else if (Input.GetKey(KeyCode.D))
        {
            transform.Rotate(-Vector3.forward * rotationThrust * Time.deltaTime); // Draai naar rechts
        }
    }

    void TurnLeft()
    {
        transform.Rotate(Vector3.forward * rotationThrust * Time.deltaTime); // Draai naar links
    }

    void ApplyRotation(float rotationThisFrame)
    {
        myRigidbody.freezeRotation = true; // Bevries rotatie zodat we handmatig kunnen roteren
        transform.Rotate(Vector3.forward * rotationThisFrame * Time.deltaTime); // Roteer het object
        myRigidbody.freezeRotation = false; // Hef de bevriezing van de rotatie op zodat het fysica systeem het over kan nemen
    }
}
