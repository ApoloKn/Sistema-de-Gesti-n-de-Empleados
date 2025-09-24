namespace Sistema_de_Gestión_de_Empleados.models
{
    public static class Administration
    {
    public static Employee CrearEmpleado()
        {
            Console.WriteLine("Ingrese nombre del empleado:");
            string? nombre = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nombre)) nombre = "SinNombre";
            Console.WriteLine("Ingrese apellido del empleado:");
            string? apellido = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(apellido)) apellido = "SinApellido";
            Console.WriteLine("Ingrese edad del empleado:");
            string? edadStr = Console.ReadLine();
            int edad = 0;
            if (!string.IsNullOrWhiteSpace(edadStr)) int.TryParse(edadStr, out edad);
            Console.WriteLine("Ingrese posición del empleado:");
            string? posicion = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(posicion)) posicion = "SinPosicion";
            // Agrega más datos según tu clase Employee
            return new Employee { Nombre = nombre, Apellido = apellido, Edad = edad, Posicion = posicion };
        }

    public static Customer CrearCliente()
        {
            Console.WriteLine("Ingrese nombre del cliente:");
            string? nombre = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nombre)) nombre = "SinNombre";
            Console.WriteLine("Ingrese apellido del cliente:");
            string? apellido = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(apellido)) apellido = "SinApellido";
            Console.WriteLine("Ingrese email del cliente:");
            string? email = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(email)) email = "SinEmail";
            // Agrega más datos según tu clase Customer
            return new Customer { Nombre = nombre, Apellido = apellido, Email = email, Telefono = "" };
        }

        public static void MostrarTitulo(string titulo)
        {
            Console.WriteLine("==== " + titulo + " ====");
        }

        public static void MostrarPie(string pie)
        {
            Console.WriteLine("---- " + pie + " ----");
        }

        public static void MostrarSeparador()
        {
            Console.WriteLine("----------------------------");
        }
    }
}