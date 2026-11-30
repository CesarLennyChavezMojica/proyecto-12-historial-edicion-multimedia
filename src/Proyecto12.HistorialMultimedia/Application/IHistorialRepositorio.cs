using System;
using System.Collections.Generic;
using Proyecto12.HistorialMultimedia.Domain;

namespace Proyecto12.HistorialMultimedia.Application
{
    public interface IHistorialRepositorio
    {
        bool PuedeDeshacer { get; }
        bool PuedeRehacer { get; }
        int CantidadAcciones { get; }
        long MemoriaTotalBytes { get; }
        AccionEdicion AccionActual { get; }

        void RegistrarAccion(AccionEdicion accion);
        bool Deshacer(out AccionEdicion accionRevertida);
        bool Rehacer(out AccionEdicion accionReaplicada);
        bool PurgarAccionPorId(string idOperacion);
        AccionEdicion BuscarPorId(string idOperacion);
        IEnumerable<AccionEdicion> ObtenerHistorialCronologico();
        IEnumerable<AccionEdicion> ObtenerHistorialInverso();
        void LimpiarHistorial();
    }
}
