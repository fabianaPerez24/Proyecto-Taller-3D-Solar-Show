public static class CatalogoTrofeos
{
    public const int Cantidad = 10;

    public static TrofeosManager Crear(int[] idsGameJolt, int metaTurbos, float limiteContrarreloj)
    {
        TrofeosManager manager = new TrofeosManager();

        manager.Agregar(new TrofeoEvento(0, "Piloto en formación", "Completa el tutorial", e => e.tutorialCompletado));
        manager.Agregar(new TrofeoEvento(1, "Primera órbita", "Termina el Nivel 1", e => e.Completo("Level_01")));
        manager.Agregar(new TrofeoEvento(2, "Más allá del sol", "Termina el Nivel 2", e => e.Completo("Level_02")));
        manager.Agregar(new TrofeoEvento(3, "Devorador vencido", "Escapa del Devorador en el nivel final", e => e.Completo("Level_Boss")));
        manager.Agregar(new TrofeoContador(4, "Adicto al turbo", "Usa el turbo " + metaTurbos + " veces", e => e.turbosUsados, metaTurbos));
        manager.Agregar(new TrofeoContador(5, "Vuelta limpia", "Completa una vuelta sin recibir daño", e => e.vueltasSinDano, 1));
        manager.Agregar(new TrofeoEvento(6, "Tanque lleno", "Termina un nivel con más del 50% de energía", e => e.mejorEnergiaFinal > 50f));
        manager.Agregar(new TrofeoTiempo(7, "Contrarreloj", "Termina el Nivel 1 en menos de " + EntradaRanking.Formatear(limiteContrarreloj), "Level_01", limiteContrarreloj));
        manager.Agregar(new TrofeoContador(8, "Polvo de estrellas", "Explota por primera vez", e => e.explosiones, 1));
        manager.Agregar(new TrofeoEvento(9, "Leyenda solar", "Completa el tutorial y todos los niveles", e => e.tutorialCompletado && e.Completo("Level_01") && e.Completo("Level_02") && e.Completo("Level_Boss")));

        int indice = 0;
        foreach (Trofeo trofeo in manager.Trofeos)
        {
            if (idsGameJolt != null && indice < idsGameJolt.Length) trofeo.IdGameJolt = idsGameJolt[indice];
            indice++;
        }

        return manager;
    }
}
