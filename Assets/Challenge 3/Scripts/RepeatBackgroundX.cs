using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RepeatBackgroundX : MonoBehaviour
{
    private Vector3 startPos;
    private float repeatWidth;
    [Range(0f, 1f)]
    public float repeatThreshold = 0.5f; //porcentaje del ancho visible antes de reiniciar (0.5 = 50%)

    void Start()
    {
        startPos = transform.position;
        repeatWidth = GetComponent<BoxCollider>().size.x; // usamos el ancho total
    }

    void Update()
    {
        // Si el fondo se movió más del porcentaje definido, reiniciar
        if (transform.position.x < startPos.x - repeatWidth * repeatThreshold)
        {
            transform.position = startPos;
        }
    }

 
}


