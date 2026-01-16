using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class RotateAround : MonoBehaviour {
 
 public Transform target;
 public float rotateSpeed=2f;
    
    void Update(){
  
  transform.RotateAround(target.position, Vector3.forward, rotateSpeed* Time.deltaTime); // draai om de planeet heen
  
 }
 
 
 
}
