using System;
using UnityEngine;

[Serializable]
public class EntradaRanking
{
    public string jugador;
    public float tiempo;
    public string fecha;

    public EntradaRanking()
    {
    }

    public EntradaRanking(string jugador, float tiempo)
    {
        this.jugador = string.IsNullOrEmpty(jugador) ? "Invitado" : jugador;
        this.tiempo = Mathf.Max(0f, tiempo);
        fecha = DateTime.Now.ToString("yyyy-MM-dd");
    }

    public string TiempoTexto
    {
        get { return Formatear(tiempo); }
    }

    public int Milisegundos
    {
        get { return Mathf.RoundToInt(tiempo * 1000f); }
    }

    public static string Formatear(float segundos)
    {
        if (segundos < 0f || float.IsNaN(segundos) || float.IsInfinity(segundos)) segundos = 0f;
        int minutos = (int)(segundos / 60f);
        float resto = segundos - minutos * 60f;
        return minutos.ToString("00") + ":" + resto.ToString("00.00", System.Globalization.CultureInfo.InvariantCulture);
    }
}
