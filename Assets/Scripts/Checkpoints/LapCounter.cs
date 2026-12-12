using System;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;

public class LapCounter : MonoBehaviour
{
    public TMP_Text Laptext;

    private string prefijo = "Vuelta";
    private int vueltas;

    void Awake()
    {
        Laptext = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        try
        {
            LocalizationSettings.SelectedLocaleChanged += AlCambiarIdioma;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("LapCounter: " + ex.Message);
        }
        CargarPrefijo();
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
        CargarPrefijo();
    }

    private void CargarPrefijo()
    {
        try
        {
            AsyncOperationHandle<string> operacion = LocalizationSettings.StringDatabase.GetLocalizedStringAsync("Idioma", "Juego_Vuelta");
            operacion.Completed += resultado =>
            {
                if (this == null) return;
                if (resultado.Status == AsyncOperationStatus.Succeeded && !string.IsNullOrEmpty(resultado.Result))
                {
                    prefijo = resultado.Result;
                    UpdateText(vueltas);
                }
            };
        }
        catch (Exception ex)
        {
            Debug.LogWarning("LapCounter: no se pudo traducir el contador. " + ex.Message);
        }
    }

    public void UpdateText(int value)
    {
        vueltas = value;
        if (Laptext != null) Laptext.text = prefijo + ": " + value;
    }
}
