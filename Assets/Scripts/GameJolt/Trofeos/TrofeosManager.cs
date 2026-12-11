using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TrofeosManager
{
    private const string ClaveGuardado = "SolarShow_Trofeos";

    private readonly LinkedList<Trofeo> trofeos = new LinkedList<Trofeo>();
    private readonly Queue<int> pendientes = new Queue<int>();

    public event Action<Trofeo> AlDesbloquear;

    public IEnumerable<Trofeo> Trofeos
    {
        get { return trofeos; }
    }

    public int Total
    {
        get { return trofeos.Count; }
    }

    public int TotalDesbloqueados
    {
        get { return trofeos.Count(t => t.Desbloqueado); }
    }

    public int CantidadPendientes
    {
        get { return pendientes.Count; }
    }

    public void Agregar(Trofeo trofeo)
    {
        if (trofeo != null) trofeos.AddLast(trofeo);
    }

    public void Evaluar(EstadisticasPartida estadisticas)
    {
        LinkedListNode<Trofeo> nodo = trofeos.First;
        while (nodo != null)
        {
            Trofeo trofeo = nodo.Value;
            if (trofeo != null && trofeo.IntentarDesbloquear(estadisticas))
            {
                if (trofeo.IdGameJolt > 0) pendientes.Enqueue(trofeo.IdGameJolt);
                Avisar(trofeo);
            }
            nodo = nodo.Next;
        }
    }

    public bool HayPendientes()
    {
        return pendientes.Count > 0;
    }

    public int SacarPendiente()
    {
        return pendientes.Count > 0 ? pendientes.Dequeue() : 0;
    }

    public void DevolverPendiente(int idGameJolt)
    {
        if (idGameJolt > 0 && !pendientes.Contains(idGameJolt)) pendientes.Enqueue(idGameJolt);
    }

    public void ReencolarDesbloqueados()
    {
        foreach (Trofeo trofeo in trofeos.Where(t => t.Desbloqueado && t.IdGameJolt > 0))
        {
            DevolverPendiente(trofeo.IdGameJolt);
        }
    }

    private void Avisar(Trofeo trofeo)
    {
        if (AlDesbloquear == null) return;
        try
        {
            AlDesbloquear(trofeo);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Trofeos: error al avisar el desbloqueo. " + ex.Message);
        }
    }

    public void Guardar()
    {
        try
        {
            DatosTrofeos datos = new DatosTrofeos();
            datos.desbloqueados = trofeos.Where(t => t.Desbloqueado).Select(t => t.Indice).ToList();
            datos.pendientes = pendientes.ToList();
            PlayerPrefs.SetString(ClaveGuardado, JsonUtility.ToJson(datos));
            PlayerPrefs.Save();
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Trofeos: no se pudo guardar. " + ex.Message);
        }
    }

    public void Cargar()
    {
        try
        {
            string json = PlayerPrefs.GetString(ClaveGuardado, "");
            if (string.IsNullOrEmpty(json)) return;

            DatosTrofeos datos = JsonUtility.FromJson<DatosTrofeos>(json);
            if (datos == null) return;

            if (datos.desbloqueados != null)
            {
                foreach (Trofeo trofeo in trofeos.Where(t => datos.desbloqueados.Contains(t.Indice)))
                {
                    trofeo.MarcarDesbloqueado();
                }
            }

            if (datos.pendientes != null)
            {
                datos.pendientes.ForEach(id => DevolverPendiente(id));
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Trofeos: no se pudo cargar el progreso. " + ex.Message);
        }
    }

    [Serializable]
    private class DatosTrofeos
    {
        public List<int> desbloqueados = new List<int>();
        public List<int> pendientes = new List<int>();
    }
}
