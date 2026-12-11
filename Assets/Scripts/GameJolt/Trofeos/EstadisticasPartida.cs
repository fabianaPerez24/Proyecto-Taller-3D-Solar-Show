using System;
using System.Collections.Generic;

[Serializable]
public class RegistroTiempo
{
    public string escena;
    public float tiempo;

    public RegistroTiempo(string escena, float tiempo)
    {
        this.escena = escena;
        this.tiempo = tiempo;
    }
}

[Serializable]
public class EstadisticasPartida
{
    public int turbosUsados;
    public int explosiones;
    public int vueltasSinDano;
    public bool tutorialCompletado;
    public float mejorEnergiaFinal;
    public List<string> nivelesCompletados = new List<string>();
    public List<RegistroTiempo> mejoresTiempos = new List<RegistroTiempo>();

    public bool Completo(string escena)
    {
        return nivelesCompletados != null && nivelesCompletados.Contains(escena);
    }

    public void RegistrarNivel(string escena)
    {
        if (string.IsNullOrEmpty(escena)) return;
        if (nivelesCompletados == null) nivelesCompletados = new List<string>();
        if (!nivelesCompletados.Contains(escena)) nivelesCompletados.Add(escena);
    }

    public float MejorTiempo(string escena)
    {
        if (mejoresTiempos == null) return 0f;
        RegistroTiempo registro = mejoresTiempos.Find(r => r != null && r.escena == escena);
        return registro != null ? registro.tiempo : 0f;
    }

    public bool RegistrarTiempo(string escena, float tiempo)
    {
        if (string.IsNullOrEmpty(escena) || tiempo <= 0f) return false;
        if (mejoresTiempos == null) mejoresTiempos = new List<RegistroTiempo>();

        RegistroTiempo registro = mejoresTiempos.Find(r => r != null && r.escena == escena);
        if (registro == null)
        {
            mejoresTiempos.Add(new RegistroTiempo(escena, tiempo));
            return true;
        }
        if (tiempo < registro.tiempo)
        {
            registro.tiempo = tiempo;
            return true;
        }
        return false;
    }
}
