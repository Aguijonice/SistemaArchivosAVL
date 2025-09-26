using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaArchivosAVL
{
    public enum TipoNodo
    {
        Carpeta,
        Archivo
    }

    public class NodoArchivo : IComparable<NodoArchivo>
    {
        public string Nombre { get; set; }
        public TipoNodo Tipo { get; set; }
        public List<NodoArchivo> Hijos { get; set; }
        public NodoArchivo Padre { get; set; }
        public int Altura { get; set; }
        public NodoArchivo Izquierdo { get; set; }
        public NodoArchivo Derecho { get; set; }

        public NodoArchivo(string nombre, TipoNodo tipo)
        {
            Nombre = nombre;
            Tipo = tipo;
            Hijos = new List<NodoArchivo>();
            Altura = 1;
        }

        public int CompareTo(NodoArchivo other)
        {
            return string.Compare(this.Nombre, other.Nombre, StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return $"{Nombre} ({Tipo})";
        }
    }

    public class ArbolAVLSistemaArchivos
    {
        private NodoArchivo raiz;
        public NodoArchivo Raiz => raiz;

        private int Altura(NodoArchivo nodo) => nodo?.Altura ?? 0;

        private int Balance(NodoArchivo nodo) => nodo == null ? 0 : Altura(nodo.Izquierdo) - Altura(nodo.Derecho);

        private NodoArchivo RotarDerecha(NodoArchivo y)
        {
            var x = y.Izquierdo;
            var T2 = x.Derecho;

            x.Derecho = y;
            y.Izquierdo = T2;

            y.Altura = Math.Max(Altura(y.Izquierdo), Altura(y.Derecho)) + 1;
            x.Altura = Math.Max(Altura(x.Izquierdo), Altura(x.Derecho)) + 1;

            return x;
        }

        private NodoArchivo RotarIzquierda(NodoArchivo x)
        {
            var y = x.Derecho;
            var T2 = y.Izquierdo;

            y.Izquierdo = x;
            x.Derecho = T2;

            x.Altura = Math.Max(Altura(x.Izquierdo), Altura(x.Derecho)) + 1;
            y.Altura = Math.Max(Altura(y.Izquierdo), Altura(y.Derecho)) + 1;

            return y;
        }

        public void Insertar(string nombre, TipoNodo tipo, NodoArchivo padre = null)
        {
            raiz = InsertarRec(raiz, nombre, tipo, padre);
        }

        private NodoArchivo InsertarRec(NodoArchivo nodo, string nombre, TipoNodo tipo, NodoArchivo padre)
        {
            if (nodo == null)
            {
                var nuevoNodo = new NodoArchivo(nombre, tipo) { Padre = padre };
                if (padre != null) padre.Hijos.Add(nuevoNodo);
                return nuevoNodo;
            }

            int comparacion = string.Compare(nombre, nodo.Nombre, StringComparison.OrdinalIgnoreCase);

            if (comparacion < 0)
                nodo.Izquierdo = InsertarRec(nodo.Izquierdo, nombre, tipo, padre);
            else if (comparacion > 0)
                nodo.Derecho = InsertarRec(nodo.Derecho, nombre, tipo, padre);
            else
                return nodo;

            nodo.Altura = 1 + Math.Max(Altura(nodo.Izquierdo), Altura(nodo.Derecho));
            int balance = Balance(nodo);

            if (balance > 1 && string.Compare(nombre, nodo.Izquierdo.Nombre, StringComparison.OrdinalIgnoreCase) < 0)
                return RotarDerecha(nodo);

            if (balance < -1 && string.Compare(nombre, nodo.Derecho.Nombre, StringComparison.OrdinalIgnoreCase) > 0)
                return RotarIzquierda(nodo);

            if (balance > 1 && string.Compare(nombre, nodo.Izquierdo.Nombre, StringComparison.OrdinalIgnoreCase) > 0)
            {
                nodo.Izquierdo = RotarIzquierda(nodo.Izquierdo);
                return RotarDerecha(nodo);
            }

            if (balance < -1 && string.Compare(nombre, nodo.Derecho.Nombre, StringComparison.OrdinalIgnoreCase) < 0)
            {
                nodo.Derecho = RotarDerecha(nodo.Derecho);
                return RotarIzquierda(nodo);
            }

            return nodo;
        }

        public List<string> RecorridoPreorden()
        {
            var resultado = new List<string>();
            PreordenRec(raiz, resultado);
            return resultado;
        }

        private void PreordenRec(NodoArchivo nodo, List<string> resultado)
        {
            if (nodo != null)
            {
                resultado.Add(nodo.ToString());
                PreordenRec(nodo.Izquierdo, resultado);
                PreordenRec(nodo.Derecho, resultado);
            }
        }

        public List<string> RecorridoPostorden()
        {
            var resultado = new List<string>();
            PostordenRec(raiz, resultado);
            return resultado;
        }

        private void PostordenRec(NodoArchivo nodo, List<string> resultado)
        {
            if (nodo != null)
            {
                PostordenRec(nodo.Izquierdo, resultado);
                PostordenRec(nodo.Derecho, resultado);
                resultado.Add(nodo.ToString());
            }
        }

        public NodoArchivo Buscar(string nombre) => BuscarRec(raiz, nombre);

        private NodoArchivo BuscarRec(NodoArchivo nodo, string nombre)
        {
            if (nodo == null) return null;

            int comparacion = string.Compare(nombre, nodo.Nombre, StringComparison.OrdinalIgnoreCase);
            if (comparacion == 0) return nodo;
            return comparacion < 0 ? BuscarRec(nodo.Izquierdo, nombre) : BuscarRec(nodo.Derecho, nombre);
        }

        public string ObtenerRutaAbsoluta(NodoArchivo nodo)
        {
            if (nodo == null) return string.Empty;

            var elementosRuta = new Stack<string>();
            var actual = nodo;

            while (actual != null)
            {
                elementosRuta.Push(actual.Nombre);
                actual = actual.Padre;
            }

            return "/" + string.Join("/", elementosRuta);
        }

        public int ContarNodos() => ContarNodosRec(raiz);

        private int ContarNodosRec(NodoArchivo nodo) => nodo == null ? 0 : 1 + ContarNodosRec(nodo.Izquierdo) + ContarNodosRec(nodo.Derecho);
    }
}