using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RastreadorCarrera : MonoBehaviour
{
    private static readonly HashSet<string> EscenasDeJuego = new HashSet<string> { "Tutorial", "Level_01", "Level_02", "Level_Boss" };
    private static readonly HashSet<string> EscenasConRanking = new HashSet<string> { "Level_01", "Level_02" };

    [SerializeField] private float caidaDeEnergiaPorDano = 1.5f;
    [SerializeField] private float velocidadParaIniciarCronometro = 1f;
    [SerializeField] private float esperaEntreTurbos = 1f;

    private GameJoltManager manager;
    private string escena = "";
    private Turbo turbo;
    private Mov mov;
    private ControlDeVida vida;
    private EndLevel fin;

    private bool teniaJugador;
    private bool termino;
    private bool turboAnterior;
    private bool danoEnVuelta;
    private bool cronometroActivo;
    private float tiempo;
    private float energiaAnterior = 100f;
    private float ultimoTurbo = -10f;
    private int vueltasAnteriores;

    public float TiempoActual
    {
        get { return tiempo; }
    }

    private void Awake()
    {
        manager = GetComponent<GameJoltManager>();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
    }

    private void Start()
    {
        Reiniciar(SceneManager.GetActiveScene().name);
    }

    private void AlCargarEscena(Scene nuevaEscena, LoadSceneMode modo)
    {
        if (modo == LoadSceneMode.Single) Reiniciar(nuevaEscena.name);
    }

    private void Reiniciar(string nombreEscena)
    {
        escena = nombreEscena;
        turbo = null;
        mov = null;
        vida = null;
        fin = null;
        teniaJugador = false;
        termino = false;
        turboAnterior = false;
        danoEnVuelta = false;
        cronometroActivo = false;
        tiempo = 0f;
        energiaAnterior = 100f;
        vueltasAnteriores = 0;
    }

    private void Update()
    {
        if (manager == null || termino || !EscenasDeJuego.Contains(escena)) return;

        try
        {
            Rastrear();
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Rastreador: " + ex.Message);
        }
    }

    private void Rastrear()
    {
        if (fin == null) fin = FindAnyObjectByType<EndLevel>();

        if (turbo == null)
        {
            if (teniaJugador)
            {
                termino = true;
                manager.Estadisticas.explosiones++;
                manager.NotificarCambios();
                return;
            }
            if (!BuscarJugador()) return;
        }

        bool hayCambios = false;

        if (!cronometroActivo && mov != null && mov.rb != null && mov.rb.linearVelocity.magnitude > velocidadParaIniciarCronometro)
        {
            cronometroActivo = true;
        }
        if (cronometroActivo) tiempo += Time.deltaTime;

        bool turboActivo = turbo.TurboActive;
        if (turboActivo && !turboAnterior && Time.time - ultimoTurbo >= esperaEntreTurbos)
        {
            ultimoTurbo = Time.time;
            manager.Estadisticas.turbosUsados++;
            hayCambios = true;
        }
        turboAnterior = turboActivo;

        float energia = turbo.CurrentEnergy;
        if (energia < energiaAnterior - caidaDeEnergiaPorDano) danoEnVuelta = true;
        if (vida != null && vida.GetDamage) danoEnVuelta = true;

        ListaDeCheckpoints checkpoints = ListaDeCheckpoints.Instance;
        if (checkpoints != null && checkpoints.laps > vueltasAnteriores)
        {
            if (!danoEnVuelta)
            {
                manager.Estadisticas.vueltasSinDano++;
                hayCambios = true;
            }
            danoEnVuelta = false;
            vueltasAnteriores = checkpoints.laps;
        }

        if (fin != null && fin.ChangeLevel)
        {
            termino = true;
            TerminarNivel(energiaAnterior);
            hayCambios = true;
        }

        energiaAnterior = energia;

        if (hayCambios) manager.NotificarCambios();
    }

    private bool BuscarJugador()
    {
        GameObject jugador = GameObject.FindWithTag("Player");
        if (jugador == null) return false;

        turbo = jugador.GetComponent<Turbo>();
        if (turbo == null) return false;

        mov = jugador.GetComponent<Mov>();
        vida = jugador.GetComponent<ControlDeVida>();
        teniaJugador = true;
        energiaAnterior = turbo.CurrentEnergy;
        return true;
    }

    private void TerminarNivel(float energiaFinal)
    {
        EstadisticasPartida estadisticas = manager.Estadisticas;

        if (escena == "Tutorial")
        {
            estadisticas.tutorialCompletado = true;
            return;
        }

        estadisticas.RegistrarNivel(escena);
        estadisticas.mejorEnergiaFinal = Mathf.Max(estadisticas.mejorEnergiaFinal, energiaFinal);

        if (EscenasConRanking.Contains(escena) && tiempo > 0f)
        {
            manager.RegistrarTiempo(escena, tiempo);
        }
    }
}
