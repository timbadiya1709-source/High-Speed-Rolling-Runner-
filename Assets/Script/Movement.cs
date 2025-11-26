using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Movement : MonoBehaviour
{
    Rigidbody rb;
    float xvalue;
    float zvalue;
    public float Speed;
    public AudioClip hitclip;
    public AudioSource audioSource;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        audioSource = GetComponent<AudioSource>();
    }
    void Update()
    {
        xvalue = Input.GetAxis("Horizontal");
        zvalue = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(xvalue,0f,zvalue);
        transform.Translate(movement * Speed *Time.deltaTime );

         if (Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }
    }
    void RestartGame()
    {
        
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    private void OnCollisionEnter(Collision collision)
    {
        // Check if the collision is with the player
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            // Destroy the player
            Destroy(gameObject);
            audioSource.Play();
            RestartGame();

        }
        if (collision.gameObject.CompareTag("Finish"))
        {
            // Destroy the player
            Destroy(gameObject);
            audioSource.Play();
            RestartGame();

        }
    }

}
