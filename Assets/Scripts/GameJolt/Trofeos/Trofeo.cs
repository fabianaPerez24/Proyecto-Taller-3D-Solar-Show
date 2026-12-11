using System;
using UnityEngine;

public interface IEvaluable
{
    bool Evaluar(EstadisticasPartida estadisticas);
}

public abstract class Trofeo : IEvaluable
{
    public int Indice { get; private set; }
    public string Nombre { get; private set; }
    public string Descripcion { get; private set; }
    public int IdGameJolt { get; set; }
    public bool Desbloqueado { get; private set; }

    protected Trofeo(int indice, string nombre, string descripcion)
    {
        Indice = indice;
        Nombre = nombre;
        Descripcion = descripcion;
    }

    public abstract bool Evaluar(EstadisticasPartida estadisticas);

    public virtual string Progreso(EstadisticasPartida estadisticas)
    {
        return Desbloqueado ? "1/1" : "0/1";
    }

    public bool IntentarDesbloquear(EstadisticasPartida estadisticas)
    {
        if (Desbloqueado || estadisticas == null) return false;

        bool cumple = false;
        try
        {
            cumple = Evaluar(estadisticas);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Trofeo " + Nombre + ": no se pudo evaluar. " + ex.Message);
        }

        if (cumple) Desbloqueado = true;
        return cumple;
    }

    public void MarcarDesbloqueado()
    {
        Desbloqueado = true;
    }
}

public class TrofeoEvento : Trofeo
{
    private readonly Func<EstadisticasPartida, bool> condicion;

    public TrofeoEvento(int indice, string nombre, string descripcion, Func<EstadisticasPartida, bool> condicion)
        : base(indice, nombre, descripcion)
    {
        this.condicion = condicion;
    }

    public override bool Evaluar(EstadisticasPartida estadisticas)
    {
        return condicion != null && condicion(estadisticas);
    }
}

public class TrofeoContador : Trofeo
{
    private readonly Func<EstadisticasPartida, int> valor;
    private readonly int meta;

    public TrofeoContador(int indice, string nombre, string descripcion, Func<EstadisticasPartida, int> valor, int meta)
        : base(indice, nombre, descripcion)
    {
        this.valor = valor;
        this.meta = Mathf.Max(1, meta);
    }

    public override bool Evaluar(EstadisticasPartida estadisticas)
    {
        return valor != null && valor(estadisticas) >= meta;
    }

    public override string Progreso(EstadisticasPartida estadisticas)
    {
        int actual = 0;
        try
        {
            actual = valor != null && estadisticas != null ? valor(estadisticas) : 0;
        }
        catch (Exception)
        {
            actual = 0;
        }
        if (Desbloqueado) actual = meta;
        return Mathf.Min(actual, meta) + "/" + meta;
    }
}

public class TrofeoTiempo : Trofeo
{
    private readonly string escena;
    private readonly float limiteSegundos;

    public TrofeoTiempo(int indice, string nombre, string descripcion, string escena, float limiteSegundos)
        : base(indice, nombre, descripcion)
    {
        this.escena = escena;
        this.limiteSegundos = limiteSegundos;
    }

    public override bool Evaluar(EstadisticasPartida estadisticas)
    {
        float mejor = estadisticas.MejorTiempo(escena);
        return mejor > 0f && mejor <= limiteSegundos;
    }

    public override string Progreso(EstadisticasPartida estadisticas)
    {
        float mejor = estadisticas != null ? estadisticas.MejorTiempo(escena) : 0f;
        string textoMejor = mejor > 0f ? EntradaRanking.Formatear(mejor) : "--:--.--";
        return textoMejor + " / " + EntradaRanking.Formatear(limiteSegundos);
    }
}
