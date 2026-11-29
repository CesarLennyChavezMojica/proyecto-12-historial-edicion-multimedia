namespace Proyecto12.HistorialMultimedia.DataStructures
{
    public sealed class NodoDoble<T>
    {
        public NodoDoble(T valor, NodoDoble<T> anterior = null, NodoDoble<T> siguiente = null)
        {
            Valor = valor;
            Anterior = anterior;
            Siguiente = siguiente;
        }

        public T Valor { get; set; }
        public NodoDoble<T> Anterior { get; set; }
        public NodoDoble<T> Siguiente { get; set; }
    }
}
