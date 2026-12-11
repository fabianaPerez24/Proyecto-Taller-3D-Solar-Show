using System.Collections.Generic;

public class NodoRanking
{
    public EntradaRanking Dato;
    public NodoRanking Izquierdo;
    public NodoRanking Derecho;

    public NodoRanking(EntradaRanking dato)
    {
        Dato = dato;
    }
}

public class ArbolRanking
{
    private NodoRanking raiz;

    public int Cantidad { get; private set; }

    public bool EstaVacio
    {
        get { return raiz == null; }
    }

    public void Insertar(EntradaRanking entrada)
    {
        if (entrada == null) return;
        raiz = Insertar(raiz, entrada);
        Cantidad++;
    }

    private NodoRanking Insertar(NodoRanking nodo, EntradaRanking entrada)
    {
        if (nodo == null) return new NodoRanking(entrada);

        if (entrada.tiempo < nodo.Dato.tiempo)
        {
            nodo.Izquierdo = Insertar(nodo.Izquierdo, entrada);
        }
        else
        {
            nodo.Derecho = Insertar(nodo.Derecho, entrada);
        }
        return nodo;
    }

    public List<EntradaRanking> EnOrden(int limite)
    {
        List<EntradaRanking> resultado = new List<EntradaRanking>();
        if (limite <= 0) return resultado;
        RecorrerEnOrden(raiz, resultado, limite);
        return resultado;
    }

    private void RecorrerEnOrden(NodoRanking nodo, List<EntradaRanking> resultado, int limite)
    {
        if (nodo == null || resultado.Count >= limite) return;
        RecorrerEnOrden(nodo.Izquierdo, resultado, limite);
        if (resultado.Count < limite) resultado.Add(nodo.Dato);
        RecorrerEnOrden(nodo.Derecho, resultado, limite);
    }

    public EntradaRanking Mejor()
    {
        NodoRanking actual = raiz;
        if (actual == null) return null;
        while (actual.Izquierdo != null) actual = actual.Izquierdo;
        return actual.Dato;
    }

    public void Limpiar()
    {
        raiz = null;
        Cantidad = 0;
    }
}
