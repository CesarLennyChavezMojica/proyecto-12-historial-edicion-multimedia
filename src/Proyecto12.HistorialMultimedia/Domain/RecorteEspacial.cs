using System;

namespace Proyecto12.HistorialMultimedia.Domain
{
    public sealed class RecorteEspacial : AccionEdicion
    {
        public RecorteEspacial(
            string idOperacion,
            DateTime marcaTiempo,
            long consumoMemoriaBytes,
            int x,
            int y,
            int ancho,
            int alto)
            : base(idOperacion, marcaTiempo, consumoMemoriaBytes)
        {
            if (ancho <= 0)
                throw new ArgumentOutOfRangeException(nameof(ancho), "El ancho del recorte debe ser mayor que cero.");
            if (alto <= 0)
                throw new ArgumentOutOfRangeException(nameof(alto), "El alto del recorte debe ser mayor que cero.");

            X = x;
            Y = y;
            Ancho = ancho;
            Alto = alto;
        }

        public int X { get; }
        public int Y { get; }
        public int Ancho { get; }
        public int Alto { get; }
        public bool EstaAplicada { get; private set; }

        public override string TipoAccion => "Recorte Espacial";

        public override string Descripcion =>
            $"Área ({X}, {Y}) - {Ancho}x{Alto} px";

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
