using System;
using UnityEngine;

public class FallDetection : MonoBehaviour
{
    [SerializeField] private float distanciaDetras = 10f;
    [SerializeField] private float energiaPerdida = 10f;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        try
        {
            ListaDeCheckpoints lista = ListaDeCheckpoints.Instance;
            GameObject ultimo = lista != null ? lista.GetLastCheckpoint() : null;
            if (ultimo == null) return;

            Transform checkpoint = ultimo.transform;
            other.transform.position = checkpoint.position - checkpoint.forward * distanciaDetras;
            other.transform.forward = checkpoint.forward;

            ControlDeVida vida = other.GetComponent<ControlDeVida>();
            if (vida != null) vida.GetDamage = true;

            Turbo turbo = other.GetComponent<Turbo>();
            if (turbo != null) turbo.GestionarEnergia(energiaPerdida);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("FallDetection: no se pudo reaparecer al jugador. " + ex.Message);
        }
    }
}
