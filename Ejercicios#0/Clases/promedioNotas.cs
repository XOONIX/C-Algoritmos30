using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MiPrograma.Clases
{
    public class promedioNotas
    {
        public static void Ejecutar()
        {
            //            2.Registro de Calificaciones
            //Permita registrar las notas de un grupo de estudiantes.
            //El sistema debe mostrar:
            //•	Promedio general. 
            //•	Nota más alta.
            //•	Nota más baja.
            //•	Cantidad de aprobados.
            //•	Cantidad de reprobados.

            int cantidadNotas, aprobados, reprobados, i;
            float promedio, notaAlta, notaBaja, nota, suma;
            notaAlta = 0;
            notaBaja = 1000;
            aprobados = 0;
            reprobados = 0;
            promedio = 0;
            suma= 0;

            Console.WriteLine("Ingrese el numero de notas a evaluar: ");
            cantidadNotas = int.Parse(Console.ReadLine());

            for (i = 0; i <= cantidadNotas - 1; i++)
            {
                Console.WriteLine("Ingrese una nota: ");
                nota = float.Parse(Console.ReadLine());

                //Contador de nota mas alta y nota mas baja
                if (nota >= notaAlta)
                {
                    notaAlta = nota;
                }
                else { notaAlta = notaAlta; }

                if (nota <= notaBaja)
                {
                    notaBaja = nota;
                }
                else {  }   

                //Aprobados y reprobados
                if (nota > 3.5)
                {
                    aprobados = aprobados + 1;

                }
                else
                {
                    reprobados = reprobados + 1;
                }
                //Calculo del promedio 

                suma = suma + nota;
                promedio = suma / cantidadNotas;

            }
            Console.WriteLine($"El promedio general es de {promedio}");
            Console.WriteLine($"La nota mas alta es de {notaAlta}");
            Console.WriteLine($"La nota mas baja es de {notaBaja} ");
            Console.WriteLine($"La cantidad de aprobados es de {aprobados}");
            Console.WriteLine($"La cantidad de reprobados es de {reprobados}");
        }

    }
}