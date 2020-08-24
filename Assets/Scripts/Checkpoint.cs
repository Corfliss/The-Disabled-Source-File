using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour {
    
    private GameManager gm;

    void Start() {
        gm = GameObject.FindGameObjectWithTag("Game Manager").GetComponent<GameManager>();
    }
    void OnTriggerEnter (Collider other) {
        if(other.CompareTag("Player")){
            gm.lastCheckpointPos = transform.position;
        }
    }
}
