using UnityEngine;
using UnityEngine.UI;

public class BotonGameJolt : MonoBehaviour
{
    public enum Accion
    {
        IniciarSesion,
        Rankings,
        Trofeos
    }

    [SerializeField] private Accion accion;

    private void Start()
    {
        Button boton = GetComponent<Button>();
        if (boton == null) return;

        boton.onClick.AddListener(() =>
        {
            GameJoltManager manager = GameJoltManager.Instance;
            if (manager == null) return;

            switch (accion)
            {
                case Accion.IniciarSesion:
                    manager.MostrarInicioSesion();
                    break;
                case Accion.Rankings:
                    manager.MostrarRankings();
                    break;
                case Accion.Trofeos:
                    manager.MostrarTrofeos();
                    break;
            }
        });
    }
}
