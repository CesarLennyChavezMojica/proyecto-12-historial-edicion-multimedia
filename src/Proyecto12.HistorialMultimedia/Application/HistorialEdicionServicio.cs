using System;
using System.Collections.Generic;
using Proyecto12.HistorialMultimedia.DataStructures;
using Proyecto12.HistorialMultimedia.Domain;

namespace Proyecto12.HistorialMultimedia.Application
{
    public sealed class HistorialEdicionServicio : IHistorialRepositorio
    {
        private readonly ListaDoble<AccionEdicion> _historial;
        private long _memoriaTotalBytes;

        public HistorialEdicionServicio()
        {
            _historial = new ListaDoble<AccionEdicion>();
            _memoriaTotalBytes = 0;
        }

        public bool PuedeDeshacer => _historial.PuedeDeshacer;
        public bool PuedeRehacer => _historial.PuedeRehacer;
        public int CantidadAcciones => _historial.Contador;
        public long MemoriaTotalBytes => _memoriaTotalBytes;
        public AccionEdicion AccionActual => _historial.CursorActual?.Valor;

        public void RegistrarAccion(AccionEdicion accion)
        {
            if (accion == null)
                throw new ArgumentNullException(nameof(accion));

            accion.Aplicar();
            _historial.AgregarYTruncarFuturo(accion);
            RecalcularMemoria();
        }

        public bool Deshacer(out AccionEdicion accionRevertida)
        {
            if (!_historial.MoverAtras(out accionRevertida))
            {
                accionRevertida = null;
                return false;
            }

            accionRevertida.Revertir();
            return true;
        }

        public bool Rehacer(out AccionEdicion accionReaplicada)
        {
            if (!_historial.MoverAdelante(out accionReaplicada))
            {
                accionReaplicada = null;
                return false;
            }

            accionReaplicada.Aplicar();
            return true;
        }

        public bool PurgarAccionPorId(string idOperacion)
        {
            if (string.IsNullOrWhiteSpace(idOperacion))
                return false;

            string objetivo = idOperacion.Trim();
            var nodo = _historial.BuscarPrimero(a =>
                string.Equals(a.IdOperacion, objetivo, StringComparison.OrdinalIgnoreCase));

            if (nodo == null)
                return false;

            bool eliminado = _historial.EliminarNodo(nodo);
            if (eliminado)
                RecalcularMemoria();

            return eliminado;
        }

        public AccionEdicion BuscarPorId(string idOperacion)
        {
            if (string.IsNullOrWhiteSpace(idOperacion))
                return null;

            string objetivo = idOperacion.Trim();
            var nodo = _historial.BuscarPrimero(a =>
                string.Equals(a.IdOperacion, objetivo, StringComparison.OrdinalIgnoreCase));

            return nodo?.Valor;
        }

        public IEnumerable<AccionEdicion> ObtenerHistorialCronologico()
        {
            return _historial.RecorrerAdelante();
        }

        public IEnumerable<AccionEdicion> ObtenerHistorialInverso()
        {
            return _historial.RecorrerAtras();
        }

        public void LimpiarHistorial()
        {
            _historial.Limpiar();
            _memoriaTotalBytes = 0;
        }

        private void RecalcularMemoria()
        {
            long total = 0;
            foreach (var accion in _historial.RecorrerAdelante())
            {
                total += accion.ConsumoMemoriaBytes;
            }
            _memoriaTotalBytes = total;
        }
    }
}
