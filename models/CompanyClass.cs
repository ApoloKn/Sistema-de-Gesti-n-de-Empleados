namespace Sistema_de_Gestión_de_Empleados.models
{
    public class companyClass
    {
        public required string Nombre { get; set; }
        public required string Direccion { get; set; }
        public List<employeeClass> ListaDeEmpleados { get; set; } = new List<employeeClass>();
        public List<Customer> ListaClientes { get; set; } = new List<Customer>();

        // Agregar empleado
        public void AgregarEmpleado(employeeClass empleado)
        {
            ListaDeEmpleados.Add(empleado);
        }

        // Eliminar empleado por nombre y apellido
        public bool EliminarEmpleado(string nombre, string apellido)
        {
            var empleado = ListaDeEmpleados.FirstOrDefault(e => e.Nombre == nombre && e.Apellido == apellido);
            if (empleado != null)
            {
                ListaDeEmpleados.Remove(empleado);
                return true;
            }
            return false;
        }

        // Eliminar empleado por número de identificación
        public bool EliminarEmpleadoPorIdentificacion(string numeroDeIdentificacion)
        {
            var empleado = ListaDeEmpleados.FirstOrDefault(e => e.NumeroDeIdentificacion == numeroDeIdentificacion);
            if (empleado != null)
            {
                ListaDeEmpleados.Remove(empleado);
                return true;
            }
            return false;
        }

        // Mostrar todos los empleados
        public void MostrarTodosLosEmpleados()
        {
            foreach (var empleado in ListaDeEmpleados)
            {
                empleado.MostrarInformacion();
                Console.WriteLine("--------------------");
            }
        }

        // Actualizar empleado por número de identificación
        public bool ActualizarEmpleado(string numeroDeIdentificacion, employeeClass datosActualizados)
        {
            var empleado = ListaDeEmpleados.FirstOrDefault(e => e.NumeroDeIdentificacion == numeroDeIdentificacion);
            if (empleado != null)
            {
                empleado.Nombre = datosActualizados.Nombre;
                empleado.Apellido = datosActualizados.Apellido;
                empleado.Edad = datosActualizados.Edad;
                empleado.Posicion = datosActualizados.Posicion;
                empleado.Salario = datosActualizados.Salario;
                return true;
            }
            return false;
        }

        // Buscar empleado por número de documento
        public employeeClass? BuscarEmpleado(string numeroDeIdentificacion)
        {
            return ListaDeEmpleados.FirstOrDefault(e => e.NumeroDeIdentificacion == numeroDeIdentificacion);
        }

        // Mostrar empleados por cargo
        public void MostrarEmpleadosPorCargo(string cargo)
        {
            var empleadosPorCargo = ListaDeEmpleados.Where(e => e.Posicion == cargo);
            foreach (var empleado in empleadosPorCargo)
            {
                empleado.MostrarInformacion();
                Console.WriteLine("--------------------");
            }
        }

        // Agregar cliente
        public void AgregarCliente(Customer cliente)
        {
            ListaClientes.Add(cliente);
        }

        // Eliminar cliente por nombre y apellido
        public bool EliminarCliente(string nombre, string apellido)
        {
            var cliente = ListaClientes.FirstOrDefault(c => c.Nombre == nombre && c.Apellido == apellido);
            if (cliente != null)
            {
                ListaClientes.Remove(cliente);
                return true;
            }
            return false;
        }

        // Mostrar todos los clientes
        public void MostrarTodosLosClientes()
        {
            foreach (var cliente in ListaClientes)
            {
                cliente.MostrarInformacion();
                Console.WriteLine("--------------------");
            }
        }
    }
}