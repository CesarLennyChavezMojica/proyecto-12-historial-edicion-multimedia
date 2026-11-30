using System;
using System.Collections.Generic;
using Proyecto12.HistorialMultimedia.Domain;

namespace Proyecto12.HistorialMultimedia.Application
{
    public sealed class HistorialLinkedListServicio : IHistorialRepositorio
    {
        private readonly LinkedList<AccionEdicion> _historial;
        private LinkedListNode<AccionEdicion> _cursorActual;
        private long _memoriaTotalBytes;

        public HistorialLinkedListServicio()
        {
            _historial = new LinkedList<AccionEdicion>();
            _cursorActual = null;
            _memoriaTotalBytes = 0;
        }

        public bool PuedeDeshacer => _cursorActual != null;
        public bool PuedeRehacer => (_cursorActual == null && _historial.First != null) ||
                                    (_cursorActual != null && _cursorActual.Next != null);
        public int CantidadAcciones => _historial.Count;
        public long MemoriaTotalBytes => _memoriaTotalBytes;
        public AccionEdicion AccionActual => _cursorActual?.Value;

        public void RegistrarAccion(AccionEdicion accion)
        {
            if (accion == null)
                throw new ArgumentNullException(nameof(accion));

            accion.Aplicar();

            if (_cursorActual == null)
            {
                _historial.Clear();
                var nuevo = _historial.AddFirst(accion);
                _cursorActual = nuevo;
                RecalcularMemoria();
                return;
            }

            while (_cursorActual.Next != null)
            {
                _historial.Remove(_cursorActual.Next);
            }

            _cursorActual = _historial.AddAfter(_cursorActual, accion);
            RecalcularMemoria();
        }

        public bool Deshacer(out AccionEdicion accionRevertida)
        {
            if (_cursorActual == null)
            {
                accionRevertida = null;
                return false;
            }

            accionRevertida = _cursorActual.Value;
            accionRevertida.Revertir();
            _cursorActual = _cursorActual.Previous;
            return true;
        }

        public bool Rehacer(out AccionEdicion accionReaplicada)
        {
            if (_cursorActual == null)
            {
                if (_historial.First == null)
                {
                    accionReaplicada = null;
                    return false;
                }

                _cursorActual = _historial.First;
                accionReaplicada = _cursorActual.Value;
                accionReaplicada.Aplicar();
                return true;
            }

            if (_cursorActual.Next == null)
            {
                accionReaplicada = null;
                return false;
            }

            _cursorActual = _cursorActual.Next;
            accionReaplicada = _cursorActual.Value;
            accionReaplicada.Aplicar();
            return true;
        }

        public bool PurgarAccionPorId(string idOperacion)
        {
            if (string.IsNullOrWhiteSpace(idOperacion))
                return false;

            string objetivo = idOperacion.Trim();
            var nodo = BuscarNodoPorId(objetivo);
            if (nodo == null)
                return false;

            if (_cursorActual == nodo)
                _cursorActual = nodo.Previous;

            _historial.Remove(nodo);
            RecalcularMemoria();
            return true;
        }

        public AccionEdicion BuscarPorId(string idOperacion)
        {
            if (string.IsNullOrWhiteSpace(idOperacion))
                return null;

            return BuscarNodoPorId(idOperacion.Trim())?.Value;
        }

        public IEnumerable<AccionEdicion> ObtenerHistorialCronologico()
        {
            for (var actual = _historial.First; actual != null; actual = actual.Next)
                yield return actual.Value;
        }

        public IEnumerable<AccionEdicion> ObtenerHistorialInverso()
        {
            for (var actual = _historial.Last; actual != null; actual = actual.Previous)
                yield return actual.Value;
        }

        public void LimpiarHistorial()
        {
            _historial.Clear();
            _cursorActual = null;
            _memoriaTotalBytes = 0;
        }

        private LinkedListNode<AccionEdicion> BuscarNodoPorId(string objetivo)
        {
            for (var actual = _historial.First; actual != null; actual = actual.Next)
            {
                if (actual.Value != null &&
                    string.Equals(actual.Value.IdOperacion, objetivo, StringComparison.OrdinalIgnoreCase))
                {
                    return actual;
                }
            }

            return null;
        }

        private void RecalcularMemoria()
        {
            long total = 0;
            for (var actual = _historial.First; actual != null; actual = actual.Next)
            {
                total += actual.Value.ConsumoMemoriaBytes;
            }
            _memoriaTotalBytes = total;
        }
    }
}
