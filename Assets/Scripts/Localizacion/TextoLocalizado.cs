using System;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;

[RequireComponent(typeof(TMP_Text))]
public class TextoLocalizado : MonoBehaviour
{
    [SerializeField] private string tabla = "Idioma";
    [SerializeField] private string clave = "";

    private TMP_Text texto;

    private void Awake()
    {
        texto = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        try
        {
            LocalizationSettings.SelectedLocaleChanged += AlCambiarIdioma;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("TextoLocalizado: " + ex.Message);
        }
        Refrescar();
    }

    private void OnDisable()
    {
        try
        {
            LocalizationSettings.SelectedLocaleChanged -= AlCambiarIdioma;
        }
        catch (Exception)
        {
        }
    }

    private void AlCambiarIdioma(Locale idioma)
    {
        Refrescar();
    }

    public void Refrescar()
    {
        if (texto == null || string.IsNullOrEmpty(clave)) return;

        try
        {
            AsyncOperationHandle<string> operacion = LocalizationSettings.StringDatabase.GetLocalizedStringAsync(tabla, clave);
            operacion.Completed += resultado =>
            {
                if (this == null || texto == null) return;
                if (resultado.Status == AsyncOperationStatus.Succeeded && !string.IsNullOrEmpty(resultado.Result))
                {
                    texto.text = resultado.Result;
                }
            };
        }
        catch (Exception ex)
        {
            Debug.LogWarning("TextoLocalizado: no se pudo traducir '" + clave + "'. " + ex.Message);
        }
    }
}
