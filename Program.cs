using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica_4___String__y_funciones_de_texto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Crear un programa que resuma textos de mas de 35 letras.
            string textoLargo = "C# es un lenguaje de programación moderno, orientado a objetos y seguro que permite desarrollar una amplia variedad de aplicaciones.";
            if (textoLargo.Length > 35)
            {
                string resumen = textoLargo.Substring(0, 35) + "...";
                Console.WriteLine($"Resumen: {resumen}");
            }
            else
            {
                Console.WriteLine($"Texto completo: {textoLargo}");
            }
            // El resumen no debe tener ninguna palabra cortada
            int ultimoEspacio = textoLargo.LastIndexOf(' ', 35);
            if (ultimoEspacio > 0)
            {
                string resumenSinCortar = textoLargo.Substring(0, ultimoEspacio) + "...";
                Console.WriteLine($"Resumen sin cortar: {resumenSinCortar}");
            }
            //Si el texto ha sido resumido debe mostrar al final del texto 3 puntos suspensivos...
            else
            {
                Console.WriteLine($"Texto completo: {textoLargo}");
            }
            //La lógica debe estar separada de todas las funciones
            //de impresión de consola en una clase específica.


            //Crear un programa que cuente la cantidad de palabras en una cadena de texto.
            string textoParaContar = "Este es un ejemplo para contar la cantidad de palabras.";
            string[] palabrasContar = textoParaContar.Split(' ');
            int cantidadPalabras = palabrasContar.Length;
            Console.WriteLine($"Cantidad de palabras: {cantidadPalabras}");

            //Crear un programa que reemplace todas las apariciones de una palabra en una cadena de texto por otra palabra.
            string textoReemplazo = "El gato está en el tejado. El gato es muy juguetón.";
            string textoModificadoReemplazo = textoReemplazo.Replace("gato", "perro");
            Console.WriteLine($"Texto modificado: {textoModificadoReemplazo}");

            // El resumen no debe tener ninguna palabra cortada

        }
    }
}
