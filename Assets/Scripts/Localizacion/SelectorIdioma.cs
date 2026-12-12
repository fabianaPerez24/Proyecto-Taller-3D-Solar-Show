using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class SelectorIdioma : MonoBehaviour
{
    private const string ClaveGuardado = "SolarShow_Idioma";

    private bool listo;

    private IEnumerator Start()
    {
        Button boton = GetComponent<Button>();
        if (boton != null) boton.onClick.AddListener(() => CambiarIdioma());

        yield return LocalizationSettings.InitializationOperation;
        listo = true;

        try
        {
            string guardado = PlayerPrefs.GetString(ClaveGuardado, "");
            if (string.IsNullOrEmpty(guardado)) yield break;

            Locale idioma = LocalizationSettings.AvailableLocales.Locales.Find(l => l != null && l.Identifier.Code == guardado);
            if (idioma != null && idioma != LocalizationSettings.SelectedLocale) LocalizationSettings.SelectedLocale = idioma;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("SelectorIdioma: no se pudo cargar el idioma guardado. " + ex.Message);
        }
    }

    public void CambiarIdioma()
    {
        if (!listo) return;

        try
        {
            List<Locale> idiomas = LocalizationSettings.AvailableLocales.Locales;
            if (idiomas == null || idiomas.Count == 0) return;

            int actual = idiomas.IndexOf(LocalizationSettings.SelectedLocale);
            Locale siguiente = idiomas[(actual + 1) % idiomas.Count];
            LocalizationSettings.SelectedLocale = siguiente;

            PlayerPrefs.SetString(ClaveGuardado, siguiente.Identifier.Code);
            PlayerPrefs.Save();
        }
        catch (Exception ex)
        {
            Debug.LogWarning("SelectorIdioma: no se pudo cambiar el idioma. " + ex.Message);
        }
    }
}
