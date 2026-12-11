using System;
using System.Collections.Generic;
using UnityEngine;

public interface IRanking
{
    string Nombre { get; }
    void Registrar(EntradaRanking entrada);
    void ObtenerTop(int cantidad, Action<List<EntradaRanking>> alTerminar);
}

public abstract class RankingBase : IRanking
{
    protected readonly ArbolRanking arbol = new ArbolRanking();
    private readonly string nombre;

    protected RankingBase(string nombre)
    {
        this.nombre = nombre;
    }

    public string Nombre
    {
        get { return nombre; }
    }

    public abstract void Registrar(EntradaRanking entrada);

    public abstract void ObtenerTop(int cantidad, Action<List<EntradaRanking>> alTerminar);

    protected static void Entregar(Action<List<EntradaRanking>> alTerminar, List<EntradaRanking> lista)
    {
        if (alTerminar == null) return;
        try
        {
            alTerminar(lista ?? new List<EntradaRanking>());
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Ranking: error al mostrar resultados. " + ex.Message);
        }
    }
}

public class RankingLocal : RankingBase
{
    private const int MaximoGuardado = 50;
    private readonly string claveGuardado;

    public RankingLocal(string nombre, string claveGuardado) : base(nombre)
    {
        this.claveGuardado = claveGuardado;
        Cargar();
    }

    public override void Registrar(EntradaRanking entrada)
    {
        if (entrada == null || entrada.tiempo <= 0f) return;
        arbol.Insertar(entrada);
        Guardar();
    }

    public override void ObtenerTop(int cantidad, Action<List<EntradaRanking>> alTerminar)
    {
        Entregar(alTerminar, arbol.EnOrden(cantidad));
    }

    private void Guardar()
    {
        try
        {
            ListaGuardada datos = new ListaGuardada();
            datos.entradas = arbol.EnOrden(MaximoGuardado);
            PlayerPrefs.SetString(claveGuardado, JsonUtility.ToJson(datos));
            PlayerPrefs.Save();
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Ranking: no se pudo guardar " + Nombre + ". " + ex.Message);
        }
    }

    private void Cargar()
    {
        try
        {
            string json = PlayerPrefs.GetString(claveGuardado, "");
            if (string.IsNullOrEmpty(json)) return;

            ListaGuardada datos = JsonUtility.FromJson<ListaGuardada>(json);
            if (datos == null || datos.entradas == null) return;

            arbol.Limpiar();
            datos.entradas.ForEach(e => arbol.Insertar(e));
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Ranking: no se pudo cargar " + Nombre + ". " + ex.Message);
        }
    }

    [Serializable]
    private class ListaGuardada
    {
        public List<EntradaRanking> entradas = new List<EntradaRanking>();
    }
}

public class RankingGameJolt : RankingBase
{
    private readonly int tablaId;
    private readonly RankingLocal respaldo;

    public RankingGameJolt(string nombre, int tablaId, RankingLocal respaldo) : base(nombre)
    {
        this.tablaId = tablaId;
        this.respaldo = respaldo;
    }

    public override void Registrar(EntradaRanking entrada)
    {
        if (entrada == null) return;
        if (respaldo != null) respaldo.Registrar(entrada);

        GameJoltManager manager = GameJoltManager.Instance;
        if (manager != null && tablaId > 0) manager.EnviarPuntaje(tablaId, entrada);
    }

    public override void ObtenerTop(int cantidad, Action<List<EntradaRanking>> alTerminar)
    {
        GameJoltManager manager = GameJoltManager.Instance;
        if (manager == null || tablaId <= 0 || !manager.Disponible)
        {
            UsarRespaldo(cantidad, alTerminar);
            return;
        }

        manager.ObtenerPuntajes(tablaId, cantidad, (exito, entradas) =>
        {
            if (!exito || entradas == null)
            {
                UsarRespaldo(cantidad, alTerminar);
                return;
            }

            arbol.Limpiar();
            entradas.ForEach(e => arbol.Insertar(e));
            Entregar(alTerminar, arbol.EnOrden(cantidad));
        });
    }

    private void UsarRespaldo(int cantidad, Action<List<EntradaRanking>> alTerminar)
    {
        if (respaldo != null) respaldo.ObtenerTop(cantidad, alTerminar);
        else Entregar(alTerminar, new List<EntradaRanking>());
    }
}
