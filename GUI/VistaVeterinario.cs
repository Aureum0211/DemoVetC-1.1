using BLL;
using ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI
{
    public class VistaVeterinario
    {
        ServicioPropietario servicio;
        public VistaVeterinario()
        {
            servicio = new ServicioPropietario();
        }

        public void Menu()
        {
            int op;
            do
            {
                Console.Clear();
                Console.SetCursorPosition(10, 5); Console.Write("GESTION DE VETERINARIOS");

                Console.SetCursorPosition(10, 8); Console.Write("1. Agregar Nuevo Veterinario");
                Console.SetCursorPosition(10, 9); Console.Write("2. Consulta General de Veterinarios");

                Console.SetCursorPosition(10, 11); Console.Write("0. Salir");

                Console.SetCursorPosition(10, 13); Console.Write("digite una opcion: ");
                Console.SetCursorPosition(28, 13); op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1:
                        Agregar();
                        break;
                    case 2:
                        Consultar();
                        break;


                }

            } while (op != 0);



        }

        private void Consultar()
        {
            Console.Clear();
            Console.SetCursorPosition(10, 5); Console.Write("LISTADO DE VETERINARIOS");

            var lista = servicio.Consultar();

            Console.SetCursorPosition(10, 7); Console.Write("ID");
            Console.SetCursorPosition(15, 7); Console.Write("NOMBRES");
            Console.SetCursorPosition(30, 7); Console.Write("TELEFONO");

            int fila = 8;
            foreach (var item in lista)
            {
                Console.SetCursorPosition(10, fila); Console.Write(item.Id);
                Console.SetCursorPosition(15, fila); Console.Write(item.Nombres);
                Console.SetCursorPosition(30, fila); Console.Write(item.Telefono);
                fila++;
            }
            Console.ReadKey();
        }

        private void Agregar()
        {
            Propietario veterinario = new Propietario();
            Console.Clear();
            Console.SetCursorPosition(10, 5); Console.Write("AGREGAR DE VETERINARIO");
            Console.SetCursorPosition(10, 8); Console.Write("ID: ");
            Console.SetCursorPosition(10, 9); Console.Write("NOMBRES: ");
            Console.SetCursorPosition(10, 10); Console.Write("TELEFONO: ");

            Console.SetCursorPosition(15, 8); veterinario.Id = int.Parse(Console.ReadLine());
            Console.SetCursorPosition(20, 9); veterinario.Nombres = Console.ReadLine();
            Console.SetCursorPosition(20, 10); veterinario.Telefono = Console.ReadLine();

            var mensaje = servicio.Guardar(veterinario);

            Console.Clear();
            Console.SetCursorPosition(10, 5); Console.Write(mensaje);
            Console.ReadKey();
        }

    }
}
