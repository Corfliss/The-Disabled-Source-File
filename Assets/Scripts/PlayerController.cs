using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed;
    public float jumpForce;
    public GameManager gm;
    private Rigidbody rig;
    
    void Awake()
    {
        rig = GetComponent<Rigidbody>(); //Get the component of Rigidbody
        gm = GameObject.FindGameObjectWithTag("Game Manager").GetComponent<GameManager>();
        transform.position = gm.lastCheckpointPos;
        Time.timeScale = 1.0f; //Set time scale to 1:1 with real world
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        // did we press down the "jump" button?
        if(Input.GetButtonDown("Jump")){
            TryJump();
        }
    }

    void Move () {
        float xInput = Input.GetAxis("Horizontal");
        float zInput = Input.GetAxis("Vertical");

        //Caluclate the movement we need to move in
        Vector3 dir = new Vector3(xInput, 0, zInput);
        gameObject.transform.Translate(dir.normalized * Time.deltaTime * moveSpeed);
    }

    void TryJump () {
        // create 4 ray pointing downwards from the player on each corner of the cube
        Ray ray1 = new Ray(transform.position + new Vector3(0.707f, 0.1f, 0), Vector3.down);
        Ray ray2 = new Ray(transform.position + new Vector3(-0.707f, 0.1f, 0), Vector3.down);
        Ray ray3 = new Ray(transform.position + new Vector3(0, 0.1f, 0.707f), Vector3.down);
        Ray ray4 = new Ray(transform.position + new Vector3(0, 0.1f, -0.707f), Vector3.down);

        // shoot those rays
        bool cast1 = Physics.Raycast(ray1, 0.7f);
        bool cast2 = Physics.Raycast(ray2, 0.7f);
        bool cast3 = Physics.Raycast(ray3, 0.7f);
        bool cast4 = Physics.Raycast(ray4, 0.7f);

        // shoot the raycast
        if(cast1 || cast2 || cast3 || cast4)
            // add force upwards
            rig.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    void OnTriggerEnter (Collider other) {
        //Are we hitting the checkpoint?
        if(other.CompareTag("Fail Plane")) {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
            
}
