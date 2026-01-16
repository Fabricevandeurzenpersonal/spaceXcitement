using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class oscillator : MonoBehaviour
{
    Vector3 startingPosition; // Startpositie van het object
    [SerializeField] Vector3 movementVector; // Beweging vector
    [SerializeField] [Range(0, 1)] float movementFactor; // Beweging factor (tussen 0 en 1)
    [SerializeField] float period = 7f; // Periode van de oscillatie

    void Start()
    {
        startingPosition = transform.position; // Zet de startpositie
    }

    // Update wordt één keer per frame aangeroepen
    void Update()
    {
        if (period <= Mathf.Epsilon) { return; } // Voorkom deling door nul
        const float tau = Mathf.PI * 2; // Tau is gelijk aan 2*PI (ongeveer 6.28)
        float cycles = Time.time / period; // Hoeveel cycli zijn verstreken

        float rawSinWave = Mathf.Sin(cycles * tau); // Sinusgolf berekening (-1 tot 1)

        movementFactor = (rawSinWave + 1f) / 2f; // Aanpassen van sinusgolf van (-1 tot 1) naar (0 tot 1)

        Vector3 offset = movementVector * movementFactor; // Bereken de offset
        transform.position = startingPosition + offset; // Verplaats het object
    }
}
