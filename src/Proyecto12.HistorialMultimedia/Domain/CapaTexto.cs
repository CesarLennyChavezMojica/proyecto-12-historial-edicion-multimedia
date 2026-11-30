using System;

namespace Proyecto12.HistorialMultimedia.Domain
{
    public sealed class CapaTexto : AccionEdicion
    {
        public CapaTexto(
            string idOperacion,
            DateTime marcaTiempo,
            long consumoMemoriaBytes,
            string texto,
            int posX,
            int posY,
            double tamanoFuente)
            : base(idOperacion, marcaTiempo, consumoMemoriaBytes)
        {
            if (string.IsNullOrWhiteSpace(texto))
                throw new ArgumentException("El contenido de texto de la capa es obligatorio.", nameof(texto));
            if (tamanoFuente <= 0)
                throw new ArgumentOutOfRangeException(nameof(tamanoFuente), "El tamaño de fuente debe ser mayor que cero.");

            Texto = texto.Trim();
            PosX = posX;
            PosY = posY;
            TamanoFuente = tamanoFuente;
        }

        public string Texto { get; }
        public int PosX { get; }
        public int PosY { get; }
        public double TamanoFuente { get; }
        public bool EstaAplicada { get; private set; }

        public override string TipoAccion => "Capa de Texto";

        public override string Descripcion =>
            $"\"{Texto}\" en ({PosX}, {PosY}) [{TamanoFuente:0.#} pt]";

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
