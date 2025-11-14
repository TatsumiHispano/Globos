using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerControllerX : MonoBehaviour
{
  [Header("Estado del juego")]
    public bool gameOver = false;

    [Header("Fuerzas del globo")]
    public float floatForce = 5f;
    private float gravityModifier = 1.5f;
    private Rigidbody playerRb;

    [Header("Efectos")]
    public ParticleSystem explosionParticle;
    public ParticleSystem fireworksParticle;

    [Header("Audio")]
    private AudioSource playerAudio;
    public AudioClip moneySound;
    public AudioClip explodeSound;

    [Header("Movimiento")]
    public float moveSpeed = 2f;

    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        playerAudio = GetComponent<AudioSource>();

        Physics.gravity *= gravityModifier;

        // Evitar que se mueva o rote fuera del eje X/Y
        playerRb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;
    }

    void Update()
    {
        if (!gameOver)
        {
            // Movimiento automático hacia la derecha
            transform.Translate(Vector3.right * moveSpeed * Time.deltaTime, Space.World);

            // Sube al presionar espacio
            if (Input.GetKey(KeyCode.Space))
            {
                playerRb.AddForce(Vector3.up * floatForce);
            }
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        // Si el globo choca con una bomba
        if (other.gameObject.CompareTag("Bomb"))
        {
            explosionParticle.Play();
            playerAudio.PlayOneShot(explodeSound, 1.0f);
            gameOver = true;
            Debug.Log("💥 Game Over!");
            Destroy(other.gameObject);

            //Reiniciar la escena después de 2 segundos
            Invoke(nameof(RestartScene), 2f);
        }
        // 💰 Si choca con dinero
        else if (other.gameObject.CompareTag("Money"))
        {
            fireworksParticle.Play();
            playerAudio.PlayOneShot(moneySound, 1.0f);
            Destroy(other.gameObject);
        }
    }

    // 🔄 Método para recargar la escena actual
    void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}
