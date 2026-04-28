using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class ListaEnlazadaS
    {
        private NodoS primero;
        private NodoS ultimo;

        public ListaEnlazadaS()
        {
            primero = null;
            ultimo = null;
        }
        private void InsertarInicio(Carro c)
        {
            NodoS nuevo = new NodoS(c);
            if (primero == null)
            {
                primero = ultimo = nuevo;
            }
            else
            {
                nuevo.Siguiente = primero;
                primero.Anterior = nuevo;
                primero = nuevo;
            }
        }

        private void InsertarFinal(Carro c)
        {
            NodoS nuevo = new NodoS(c);
            if (primero == null)
            {
                primero = ultimo = nuevo;
            }
            else
            {
                ultimo.Siguiente = nuevo;
                nuevo.Anterior = ultimo;
                ultimo = nuevo;
            }


        }

        public void AgregaDosCarros(string marca1, int puertas1, double cc1, string marca2, int puertas2, double cc2)
        {
            InsertarInicio(new Carro(marca1, puertas1, cc1));
            InsertarFinal(new Carro(marca2, puertas2, cc2));
        }


        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            NodoS actual = primero;
            while (actual != null)
            {
                sb.AppendLine($"Marca: {actual.Dato.Marca}, CC: {actual.Dato.CcMotor}");
                actual = actual.Siguiente;
            }
            return sb.ToString();
        }

        public ListaEnlazadaS ListaSegunPuerta(int min, int max)
        {
            ListaEnlazadaS nuevaLista = new ListaEnlazadaS();
            NodoS actual = primero;
            while (actual != null)
            {
                if (actual.Dato.Puertas >= min && actual.Dato.Puertas <= max)
                {
                    nuevaLista.InsertarFinal(actual.Dato);
                }
                actual = actual.Siguiente;
            }
            return nuevaLista;
        }


        public void QuitaPenultimoCarro()
        {
            if (primero == null) return; // Lista vacía

            if (primero == ultimo) // Solo hay un nodo
            {
                primero = ultimo = null;
            }
            else if (ultimo.Anterior == primero) // Solo hay dos nodos (el penúltimo es el primero)
            {
                primero = ultimo;
                ultimo.Anterior = null;
            }
            else // Caso general: 3 o más nodos
            {
                NodoS penultimo = ultimo.Anterior;
                NodoS antepenultimo = penultimo.Anterior;

                antepenultimo.Siguiente = ultimo;
                ultimo.Anterior = antepenultimo;
            }
        }


        public ListaEnlazadaS MezclaParImpar(ListaEnlazadaS segunda)
        {
            ListaEnlazadaS resultado = new ListaEnlazadaS();

            // 1. Elementos con posición impar de la lista original (1, 3, 5...)
            NodoS actual1 = this.primero;
            int contador = 1;
            while (actual1 != null)
            {
                if (contador % 2 != 0)
                    resultado.InsertarFinal(actual1.Dato);
                actual1 = actual1.Siguiente;
                contador++;
            }
            return resultado;
        }
        

    }
}
