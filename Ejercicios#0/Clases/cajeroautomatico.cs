using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiPrograma.Clases
{
    public class cajeroAutomatico1
    {
        public static void Ejecutar()
        {
            //            1.Sistema de Cajero Automático
            //Desarrolle un programa que simule un cajero automático.El usuario inicia con un saldo de $1.500.000 y mediante un menú podrá:
            //•	Consultar saldo. 
            //•	Retirar dinero(validando saldo suficiente). 
            //•	Depositar dinero. 
            //•	Transferir dinero(descontando una comisión del 1 %). 
            //•	Salir.

            float deposito, transferencia, retiro, comision, totalDescontar, saldo;
            int eleccion;
            saldo = 1500000;
            while (true)
            {
                Console.WriteLine("\n --- Bienvenido al Cajero Automático ---");
                Console.WriteLine($"Su saldo actual es: ${saldo} \n");
                Console.WriteLine("Que Te gustaria hacer hoy, elige el numero dependiendo de la funcion que necesites: \n 1.Consultar saldo.\n 2.Retirar dinero.\n 3.Depositar dinero.\n 4.Transferir dinero (- 1%).\n 5.Salir. \n ");
                eleccion = int.Parse(Console.ReadLine());
                switch (eleccion)
                {
                    case 1:
                        Console.WriteLine($"Su saldo es de {saldo}");
                        break;
                    case 2:
                        Console.WriteLine("Cuanto dinero desea retirar");
                        retiro = float.Parse(Console.ReadLine());
                        if (retiro < saldo)
                        {
                            saldo = saldo - retiro;
                            Console.WriteLine($"Su saldo en cuenta es de {saldo}, su dinero retirado es de {retiro}");
                        }
                        else { Console.WriteLine("Saldo insuficiente"); }
                        break;
                    case 3:
                        Console.WriteLine("Cuanto dinero desea agregar");
                        deposito = float.Parse(Console.ReadLine());
                        saldo = saldo + deposito;
                        Console.WriteLine($"Dinero agregado con exito, su nuevo saldo es de {saldo}");
                        break;
                    case 4:
                        Console.WriteLine("Ingrese la cantidad de dinero a transferir (se generará un cobro del 1% por comisión): ");
                        transferencia = float.Parse(Console.ReadLine());

                        comision = transferencia * 0.01f;
                        totalDescontar = transferencia + comision;

                        if (totalDescontar <= saldo)
                        {
                            saldo = saldo - totalDescontar;
                            Console.WriteLine($"Transferencia exitosa por: ${transferencia}.");
                            Console.WriteLine($"Comision del 1%: ${comision}. Total descontado: ${totalDescontar}.");
                            Console.WriteLine($"Su nuevo saldo es de: ${saldo}");
                        }
                        else
                        {
                            Console.WriteLine("Saldo insuficiente para realizar la transferencia más la comisión del 1%.");
                        }
                        break;
                    case 5:
                        Console.WriteLine("Gracias, vuelve pronto");
                        return;
                        break;
                    default:
                        Console.WriteLine(" \n Ingrese un valor valido \n ");
                        break;
                }
            }
        }
    }
}