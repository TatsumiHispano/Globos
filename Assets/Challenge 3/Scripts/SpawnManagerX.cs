using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManagerX : MonoBehaviour
{
    public GameObject[] objectPrefabs;
    private float spawnDelay = 2f;
    private float spawnInterval = 1.5f;

    private PlayerControllerX playerControllerScript;

    void Start()
    {
        // Primero obtenemos el script del jugador
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerControllerX>();

        // Luego iniciamos correctamente el spawner
        InvokeRepeating(nameof(SpawnObjects), spawnDelay, spawnInterval);
    }

    void SpawnObjects()
    {
        // Posición aleatoria en el eje Y (entre 5 y 15)
        Vector3 spawnLocation = new Vector3(30, Random.Range(5f, 15f), 0f);
        int index = Random.Range(0, objectPrefabs.Length);

        // Solo genera objetos si el juego sigue activo
        if (!playerControllerScript.gameOver)
        {
            Instantiate(objectPrefabs[index], spawnLocation, objectPrefabs[index].transform.rotation);
        }
    }
}
