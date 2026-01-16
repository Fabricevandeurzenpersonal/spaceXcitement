using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Quitaplication : MonoBehaviour
{
    
    void Update()
    { //sluit app
        if(Input.GetKeyDown(KeyCode.Escape)){
            Debug.Log("escape hit");
            Application.Quit();
        }
    }
}
