using System;

namespace Proyecto12.HistorialMultimedia.Domain
{
    public abstract class AccionEdicion
    {
        private string _idOperacion;
        private DateTime _marcaTiempo;
        private long _consumoMemoriaBytes;

        protected AccionEdicion(string idOperacion, DateTime marcaTiempo, long consumoMemoriaBytes)
        {
            IdOperacion = idOperacion;
            MarcaTiempo = marcaTiempo;
            ConsumoMemoriaBytes = consumoMemoriaBytes;
        }

        public string IdOperacion
        {
            get => _idOperacion;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El identificador de operación es obligatorio.", nameof(IdOperacion));
                _idOperacion = value.Trim();
            }
        }

        public DateTime MarcaTiempo
        {
            get => _marcaTiempo;
            private set => _marcaTiempo = value;
        }

        public long ConsumoMemoriaBytes
        {
            get => _consumoMemoriaBytes;
            private set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(ConsumoMemoriaBytes), "El consumo de memoria no puede ser negativo.");
                _consumoMemoriaBytes = value;
            }
        }

        public abstract string TipoAccion { get; }
        public abstract string Descripcion { get; }
        public abstract void Aplicar();
        public abstract void Revertir();
    }
}
