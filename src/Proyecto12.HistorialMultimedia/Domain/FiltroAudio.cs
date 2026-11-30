using System;

namespace Proyecto12.HistorialMultimedia.Domain
{
    public sealed class FiltroAudio : AccionEdicion
    {
        public FiltroAudio(
            string idOperacion,
            DateTime marcaTiempo,
            long consumoMemoriaBytes,
            string nombreFiltro,
            double gananciaDb)
            : base(idOperacion, marcaTiempo, consumoMemoriaBytes)
        {
            if (string.IsNullOrWhiteSpace(nombreFiltro))
                throw new ArgumentException("El nombre del filtro de audio es obligatorio.", nameof(nombreFiltro));

            NombreFiltro = nombreFiltro.Trim();
            GananciaDb = gananciaDb;
        }

        public string NombreFiltro { get; }
        public double GananciaDb { get; }
        public bool EstaAplicada { get; private set; }

        public override string TipoAccion => "Filtro de Audio";

        public override string Descripcion =>
            $"{NombreFiltro} ({GananciaDb:+0.#;-0.#;0} dB)";

        public override void Aplicar()
        {
            EstaAplicada = true;
        }

        public override void Revertir()
        {
            EstaAplicada = false;
        }
    }
}
