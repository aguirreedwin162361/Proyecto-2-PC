using System;

namespace JuegoTablero
{
    class Login
    {
        private string usuario = "Pensamiento";
        private string contraseña = "Juego123!";

        public void IniciarSesion()
        {
            string u;
            string p;

            do
            {
                Console.Clear();

                Console.Write("Usuario: ");
                u = Console.ReadLine();

                Console.Write("Contraseña: ");
                p = LeerPassword();

                if (u != usuario || p != contraseña)
                {
                    Console.WriteLine("Datos incorrectos");
                    Console.ReadKey();
                }

            } while (u != usuario || p != contraseña);

            Console.WriteLine("Acceso permitido");
            Console.ReadKey();
        }

        private string LeerContrasña()
        {
            string acceso = "";

            ConsoleKeyInfo tecla;

            do
            {
                tecla = Console.ReadKey(true);

                if (tecla.Key != ConsoleKey.Enter)
                {
                    acceso += tecla.KeyChar;

                    Console.Write("*");
                }

            } while (tecla.Key != ConsoleKey.Enter);

            Console.WriteLine();

            return acceso;
        }
    }
}