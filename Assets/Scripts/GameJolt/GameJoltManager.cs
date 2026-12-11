using System;
using System.Collections.Generic;
using GameJolt.API;
using GameJolt.API.Objects;
using GameJolt.UI;
using UnityEngine;

public class GameJoltManager : MonoBehaviour
{
    private const string ClaveEstadisticas = "SolarShow_Estadisticas";

    public static GameJoltManager Instance { get; private set; }

    [Header("Rankings (ID de las tablas de puntaje en GameJolt)")]
    [SerializeField] private int tablaNivel1;
    [SerializeField] private int tablaNivel2;
    [SerializeField] private string nombreRankingNivel1 = "Mejor tiempo - Nivel 1";
    [SerializeField] private string nombreRankingNivel2 = "Mejor tiempo - Nivel 2";
    [SerializeField] private string nombreInvitado = "Invitado";

    [Header("Trofeos (ID en GameJolt, en el orden del catálogo)")]
    [SerializeField] private int[] idsTrofeos = new int[CatalogoTrofeos.Cantidad];
    [SerializeField] private int metaTurbos = 25;
    [SerializeField] private float tiempoContrarreloj = 120f;

    private readonly Dictionary<string, IRanking> rankings = new Dictionary<string, IRanking>();
    private bool enviandoPendientes;
    private bool conectadoAntes;
    private GameJoltAPI api;
    private GameJoltUI ui;
    private float siguienteBusqueda;

    public TrofeosManager Trofeos { get; private set; }
    public EstadisticasPartida Estadisticas { get; private set; }

    public event Action<Trofeo> AlDesbloquearTrofeo;

    public bool Disponible
    {
        get
        {
            if (api == null && Time.unscaledTime >= siguienteBusqueda)
            {
                siguienteBusqueda = Time.unscaledTime + 1f;
                api = FindAnyObjectByType<GameJoltAPI>();
                ui = FindAnyObjectByType<GameJoltUI>();
            }
            return api != null;
        }
    }

    private GameJoltUI Ventanas
    {
        get
        {
            if (ui == null && Disponible) ui = FindAnyObjectByType<GameJoltUI>();
            return ui;
        }
    }

    public bool Conectado
    {
        get { return Disponible && api.HasSignedInUser; }
    }

    public string NombreJugador
    {
        get
        {
            if (Conectado && api.CurrentUser != null) return api.CurrentUser.Name;
            return nombreInvitado;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        try
        {
            Estadisticas = CargarEstadisticas();
            CrearTrofeos();
            Trofeos.Cargar();
            CrearRankings();
        }
        catch (Exception ex)
        {
            Debug.LogWarning("GameJolt: error al iniciar. " + ex.Message);
            if (Estadisticas == null) Estadisticas = new EstadisticasPartida();
            if (Trofeos == null) Trofeos = new TrofeosManager();
        }
    }

    private void Update()
    {
        bool conectado = Conectado;
        if (conectado && !conectadoAntes)
        {
            Trofeos.ReencolarDesbloqueados();
            ProcesarPendientes();
        }
        conectadoAntes = conectado;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void OnApplicationQuit()
    {
        GuardarTodo();
    }

    private void CrearTrofeos()
    {
        Trofeos = CatalogoTrofeos.Crear(idsTrofeos, metaTurbos, tiempoContrarreloj);
        Trofeos.AlDesbloquear += trofeo =>
        {
            if (AlDesbloquearTrofeo != null) AlDesbloquearTrofeo(trofeo);
        };
    }

    private void CrearRankings()
    {
        rankings.Clear();
        rankings.Add("Level_01", new RankingGameJolt(nombreRankingNivel1, tablaNivel1, new RankingLocal(nombreRankingNivel1, "SolarShow_Ranking_Level_01")));
        rankings.Add("Level_02", new RankingGameJolt(nombreRankingNivel2, tablaNivel2, new RankingLocal(nombreRankingNivel2, "SolarShow_Ranking_Level_02")));
    }

    public IRanking ObtenerRanking(string escena)
    {
        IRanking ranking;
        if (!string.IsNullOrEmpty(escena) && rankings.TryGetValue(escena, out ranking)) return ranking;
        return null;
    }

    public void MostrarInicioSesion()
    {
        try
        {
            if (Ventanas != null) Ventanas.ShowSignIn();
        }
        catch (Exception ex)
        {
            Debug.LogWarning("GameJolt: no se pudo abrir el inicio de sesión. " + ex.Message);
        }
    }

    public void MostrarRankings()
    {
        try
        {
            if (Ventanas == null) return;
            List<int> tablas = new List<int>();
            if (tablaNivel1 > 0) tablas.Add(tablaNivel1);
            if (tablaNivel2 > 0) tablas.Add(tablaNivel2);

            if (tablas.Count > 0) Ventanas.ShowLeaderboards(exito => { }, tablas[0], tablas.ToArray());
            else Ventanas.ShowLeaderboards();
        }
        catch (Exception ex)
        {
            Debug.LogWarning("GameJolt: no se pudieron abrir los rankings. " + ex.Message);
        }
    }

    public void MostrarTrofeos()
    {
        try
        {
            if (Ventanas == null) return;

            if (Conectado)
            {
                Ventanas.ShowTrophies();
                return;
            }

            Ventanas.ShowSignIn(exito =>
            {
                if (exito && Ventanas != null) Ventanas.ShowTrophies();
            });
        }
        catch (Exception ex)
        {
            Debug.LogWarning("GameJolt: no se pudieron abrir los trofeos. " + ex.Message);
        }
    }

    public void NotificarCambios()
    {
        try
        {
            Trofeos.Evaluar(Estadisticas);
            GuardarTodo();
            ProcesarPendientes();
        }
        catch (Exception ex)
        {
            Debug.LogWarning("GameJolt: error al revisar los trofeos. " + ex.Message);
        }
    }

    public void RegistrarTiempo(string escena, float tiempo)
    {
        try
        {
            Estadisticas.RegistrarTiempo(escena, tiempo);
            IRanking ranking = ObtenerRanking(escena);
            if (ranking != null) ranking.Registrar(new EntradaRanking(NombreJugador, tiempo));
        }
        catch (Exception ex)
        {
            Debug.LogWarning("GameJolt: no se pudo registrar el tiempo. " + ex.Message);
        }
    }

    private void ProcesarPendientes()
    {
        if (!Conectado || enviandoPendientes || Trofeos == null || !Trofeos.HayPendientes()) return;
        enviandoPendientes = true;
        EnviarSiguiente(Trofeos.CantidadPendientes);
    }

    private void EnviarSiguiente(int restantes)
    {
        if (!Conectado || restantes <= 0 || !Trofeos.HayPendientes())
        {
            Trofeos.Guardar();
            enviandoPendientes = false;
            return;
        }

        int id = Trofeos.SacarPendiente();
        try
        {
            Trophies.TryUnlock(id, resultado =>
            {
                if (resultado == TryUnlockResult.Failure)
                {
                    Trofeos.DevolverPendiente(id);
                    Trofeos.Guardar();
                    enviandoPendientes = false;
                    return;
                }
                EnviarSiguiente(restantes - 1);
            });
        }
        catch (Exception ex)
        {
            Debug.LogWarning("GameJolt: no se pudo enviar el trofeo. " + ex.Message);
            Trofeos.DevolverPendiente(id);
            enviandoPendientes = false;
        }
    }

    public void EnviarPuntaje(int tablaId, EntradaRanking entrada)
    {
        if (!Disponible || entrada == null || tablaId <= 0) return;

        try
        {
            Action<bool> alTerminar = exito =>
            {
                if (!exito) Debug.LogWarning("GameJolt: no se pudo subir el puntaje.");
            };

            if (Conectado) Scores.Add(entrada.Milisegundos, entrada.TiempoTexto, tablaId, "", alTerminar);
            else Scores.Add(entrada.Milisegundos, entrada.TiempoTexto, entrada.jugador, tablaId, "", alTerminar);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("GameJolt: error al subir el puntaje. " + ex.Message);
        }
    }

    public void ObtenerPuntajes(int tablaId, int limite, Action<bool, List<EntradaRanking>> alTerminar)
    {
        if (!Disponible)
        {
            if (alTerminar != null) alTerminar(false, null);
            return;
        }

        try
        {
            Scores.Get(puntajes =>
            {
                if (puntajes == null)
                {
                    if (alTerminar != null) alTerminar(false, null);
                    return;
                }

                List<EntradaRanking> entradas = new List<EntradaRanking>();
                foreach (Score puntaje in puntajes)
                {
                    if (puntaje == null) continue;
                    entradas.Add(new EntradaRanking(puntaje.PlayerName, puntaje.Value / 1000f));
                }
                if (alTerminar != null) alTerminar(true, entradas);
            }, tablaId, limite);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("GameJolt: error al pedir los puntajes. " + ex.Message);
            if (alTerminar != null) alTerminar(false, null);
        }
    }

    private EstadisticasPartida CargarEstadisticas()
    {
        try
        {
            string json = PlayerPrefs.GetString(ClaveEstadisticas, "");
            if (!string.IsNullOrEmpty(json))
            {
                EstadisticasPartida cargadas = JsonUtility.FromJson<EstadisticasPartida>(json);
                if (cargadas != null) return cargadas;
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("GameJolt: no se pudieron cargar las estadísticas. " + ex.Message);
        }
        return new EstadisticasPartida();
    }

    private void GuardarTodo()
    {
        try
        {
            if (Estadisticas != null) PlayerPrefs.SetString(ClaveEstadisticas, JsonUtility.ToJson(Estadisticas));
            if (Trofeos != null) Trofeos.Guardar();
            PlayerPrefs.Save();
        }
        catch (Exception ex)
        {
            Debug.LogWarning("GameJolt: no se pudo guardar el progreso. " + ex.Message);
        }
    }

    public void BorrarProgreso()
    {
        try
        {
            PlayerPrefs.DeleteKey(ClaveEstadisticas);
            PlayerPrefs.DeleteKey("SolarShow_Trofeos");
            PlayerPrefs.DeleteKey("SolarShow_Ranking_Level_01");
            PlayerPrefs.DeleteKey("SolarShow_Ranking_Level_02");
            PlayerPrefs.Save();
            Estadisticas = new EstadisticasPartida();
            CrearTrofeos();
            CrearRankings();
        }
        catch (Exception ex)
        {
            Debug.LogWarning("GameJolt: no se pudo borrar el progreso. " + ex.Message);
        }
    }
}
