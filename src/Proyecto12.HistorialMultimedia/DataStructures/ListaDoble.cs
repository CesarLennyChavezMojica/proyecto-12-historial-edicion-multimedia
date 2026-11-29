using System;
using System.Collections.Generic;

namespace Proyecto12.HistorialMultimedia.DataStructures
{
    public sealed class ListaDoble<T>
    {
        public NodoDoble<T> Cabeza { get; private set; }
        public NodoDoble<T> Cola { get; private set; }
        public NodoDoble<T> CursorActual { get; private set; }
        public int Contador { get; private set; }

        public bool PuedeDeshacer => CursorActual != null;
        public bool PuedeRehacer => (CursorActual == null && Cabeza != null) ||
                                    (CursorActual != null && CursorActual.Siguiente != null);

        public void AgregarYTruncarFuturo(T elemento)
        {
            if (elemento == null)
                throw new ArgumentNullException(nameof(elemento));

            if (CursorActual == null)
            {
                Limpiar();
                var nuevo = new NodoDoble<T>(elemento);
                Cabeza = nuevo;
                Cola = nuevo;
                CursorActual = nuevo;
                Contador = 1;
                return;
            }

            // Truncar rama futura si el cursor no está en la cola
            if (CursorActual.Siguiente != null)
            {
                var actual = CursorActual.Siguiente;
                while (actual != null)
                {
                    var siguiente = actual.Siguiente;
                    actual.Anterior = null;
                    actual.Siguiente = null;
                    Contador--;
                    actual = siguiente;
                }
                CursorActual.Siguiente = null;
                Cola = CursorActual;
            }

            var nodoNuevo = new NodoDoble<T>(elemento, anterior: CursorActual, siguiente: null);
            CursorActual.Siguiente = nodoNuevo;
            Cola = nodoNuevo;
            CursorActual = nodoNuevo;
            Contador++;
        }

        public bool MoverAtras(out T valorActual)
        {
            if (CursorActual == null)
            {
                valorActual = default;
                return false;
            }

            valorActual = CursorActual.Valor;
            CursorActual = CursorActual.Anterior;
            return true;
        }

        public bool MoverAdelante(out T valorActual)
        {
            if (CursorActual == null)
            {
                if (Cabeza == null)
                {
                    valorActual = default;
                    return false;
                }

                CursorActual = Cabeza;
                valorActual = CursorActual.Valor;
                return true;
            }

            if (CursorActual.Siguiente == null)
            {
                valorActual = default;
                return false;
            }

            CursorActual = CursorActual.Siguiente;
            valorActual = CursorActual.Valor;
            return true;
        }

        public bool EliminarNodo(NodoDoble<T> nodo)
        {
            if (nodo == null || Contador == 0)
                return false;

            if (CursorActual == nodo)
                CursorActual = nodo.Anterior;

            if (nodo.Anterior != null)
                nodo.Anterior.Siguiente = nodo.Siguiente;
            else
                Cabeza = nodo.Siguiente;

            if (nodo.Siguiente != null)
                nodo.Siguiente.Anterior = nodo.Anterior;
            else
                Cola = nodo.Anterior;

            nodo.Anterior = null;
            nodo.Siguiente = null;
            Contador--;

            if (Contador == 0)
            {
                Cabeza = null;
                Cola = null;
                CursorActual = null;
            }

            return true;
        }

        public NodoDoble<T> BuscarPrimero(Func<T, bool> predicado)
        {
            if (predicado == null)
                throw new ArgumentNullException(nameof(predicado));

            for (var actual = Cabeza; actual != null; actual = actual.Siguiente)
            {
                if (predicado(actual.Valor))
                    return actual;
            }

            return null;
        }

        public IEnumerable<T> RecorrerAdelante()
        {
            for (var actual = Cabeza; actual != null; actual = actual.Siguiente)
                yield return actual.Valor;
        }

        public IEnumerable<T> RecorrerAtras()
        {
            for (var actual = Cola; actual != null; actual = actual.Anterior)
                yield return actual.Valor;
        }

        public void Limpiar()
        {
            var actual = Cabeza;
            while (actual != null)
            {
                var siguiente = actual.Siguiente;
                actual.Anterior = null;
                actual.Siguiente = null;
                actual = siguiente;
            }

            Cabeza = null;
            Cola = null;
            CursorActual = null;
            Contador = 0;
        }
    }
}
