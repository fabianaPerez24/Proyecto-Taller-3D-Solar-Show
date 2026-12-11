using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RankingUI : MonoBehaviour
{
    [SerializeField] private TMP_Text textoTitulo;
    [SerializeField] private TMP_Text textoLista;
    [SerializeField] private Button botonNivel1;
    [SerializeField] private Button botonNivel2;
    [SerializeField] private string escenaInicial = "Level_01";
    [SerializeField] private int cantidad = 10;

    [Header("Textos")]
    [SerializeField] private string textoCargando = "Cargando...";
    [SerializeField] private string textoVacio = "Aún no hay tiempos registrados";
    [SerializeField] private string textoSinRanking = "Ranking no disponible";

    private int solicitudActual;

    private void Start()
    {
        if (botonNivel1 != null) botonNivel1.onClick.AddListener(() => Mostrar("Level_01"));
        if (botonNivel2 != null) botonNivel2.onClick.AddListener(() => Mostrar("Level_02"));
        Mostrar(escenaInicial);
    }

    public void Mostrar(string escena)
    {
        GameJoltManager manager = GameJoltManager.Instance;
        IRanking ranking = manager != null ? manager.ObtenerRanking(escena) : null;

        if (ranking == null)
        {
            PonerTexto(textoTitulo, "");
            PonerTexto(textoLista, textoSinRanking);
            return;
        }

        PonerTexto(textoTitulo, ranking.Nombre);
        PonerTexto(textoLista, textoCargando);

        int solicitud = ++solicitudActual;
        ranking.ObtenerTop(cantidad, lista =>
        {
            if (this == null || solicitud != solicitudActual) return;
            Pintar(lista);
        });
    }

    private void Pintar(List<EntradaRanking> lista)
    {
        if (lista == null || lista.Count == 0)
        {
            PonerTexto(textoLista, textoVacio);
            return;
        }

        StringBuilder texto = new StringBuilder();
        for (int i = 0; i < lista.Count; i++)
        {
            EntradaRanking entrada = lista[i];
            if (entrada == null) continue;
            texto.Append(i + 1).Append(". ").Append(entrada.jugador).Append("   ").Append(entrada.TiempoTexto).Append('\n');
        }
        PonerTexto(textoLista, texto.ToString());
    }

    private static void PonerTexto(TMP_Text campo, string valor)
    {
        if (campo != null) campo.text = valor;
    }
}
