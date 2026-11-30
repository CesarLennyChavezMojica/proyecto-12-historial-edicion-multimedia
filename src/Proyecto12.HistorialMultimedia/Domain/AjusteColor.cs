using System;

namespace Proyecto12.HistorialMultimedia.Domain
{
    public sealed class AjusteColor : AccionEdicion
    {
        public AjusteColor(
            string idOperacion,
            DateTime marcaTiempo,
            long consumoMemoriaBytes,
            double brillo,
            double contraste,
            double saturacion)
            : base(idOperacion, marcaTiempo, consumoMemoriaBytes)
        {
            Brillo = brillo;
            Contraste = contraste;
            Saturacion = saturacion;
        }

        public double Brillo { get; }
        public double Contraste { get; }
        public double Saturacion { get; }
        public bool EstaAplicada { get; private set; }

        public override string TipoAccion => "Ajuste de Color";

        public override string Descripcion =>
            $"Brillo: {Brillo:+0.##;-0.##;0}, Contraste: {Contraste:+0.##;-0.##;0}, Saturación: {Saturacion:+0.##;-0.##;0}";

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
