using System;

namespace CuentaJovenApp
{
    // Clase Persona
    class Persona
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }

        public Persona(string nombre, int edad)
        {
            Nombre = nombre;
            Edad = edad;
        }
    }

    // Clase Cuenta
    class Cuenta
    {
        public Persona Titular { get; set; }
        public double Cantidad { get; set; }

        public Cuenta(Persona titular, double cantidad)
        {
            Titular = titular;
            Cantidad = cantidad;
        }

        public void Ingresar(double cantidad)
        {
            if (cantidad > 0)
            {
                Cantidad += cantidad;
            }
        }

        public virtual void Retirar(double cantidad)
        {
            if (cantidad > 0)
            {
                Cantidad -= cantidad;
            }
        }

        public virtual void Mostrar()
        {
            Console.WriteLine("=== CUENTA ===");
            Console.WriteLine("Titular: " + Titular.Nombre);
            Console.WriteLine("Edad: " + Titular.Edad);
            Console.WriteLine("Saldo: $" + Cantidad);
        }
    }

    // Clase CuentaJoven
    class CuentaJoven : Cuenta
    {
        private double bonificacion;

        public CuentaJoven(Persona titular, double cantidad, double bonificacion)
            : base(titular, cantidad)
        {
            this.bonificacion = bonificacion;
        }

        public double Bonificacion
        {
            get { return bonificacion; }
            set { bonificacion = value; }
        }

        // Verifica si el titular es válido
        public bool EsTitularValido()
        {
            return Titular.Edad >= 18 && Titular.Edad < 25;
        }

        // Sobrescribe retirar
        public override void Retirar(double cantidad)
        {
            if (EsTitularValido())
            {
                base.Retirar(cantidad);
                Console.WriteLine("Retiro realizado correctamente.");
            }
            else
            {
                Console.WriteLine("No se puede retirar dinero. El titular no es válido.");
            }
        }

        // Sobrescribe mostrar
        public override void Mostrar()
        {
            Console.WriteLine("=== CUENTA JOVEN ===");
            Console.WriteLine("Titular: " + Titular.Nombre);
            Console.WriteLine("Edad: " + Titular.Edad);
            Console.WriteLine("Saldo: $" + Cantidad);
            Console.WriteLine("Bonificación: " + bonificacion + "%");
        }
    }

    // Programa principal
    class Program
    {
        static void Main(string[] args)
        {
            Persona persona1 = new Persona("Carlos", 22);

            CuentaJoven cuenta = new CuentaJoven(persona1, 1000, 15);

            cuenta.Mostrar();

            Console.WriteLine("\nIntentando retirar $200...");
            cuenta.Retirar(200);

            Console.WriteLine("\nEstado final de la cuenta:");
            cuenta.Mostrar();

            Console.ReadKey();
        }
    }
}
