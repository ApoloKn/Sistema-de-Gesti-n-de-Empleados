
using Sistema_de_Gestión_de_Empleados.models;
using System;

class Program
{
    static void Main(string[] args)
    {
    companyClass empresa = new companyClass {
            Nombre = "Mi Empresa",
            Direccion = "Dirección de ejemplo"
        };
        bool salir = false;
        while (!salir)
        {
            Console.Clear();
            MostrarBanner();
            Console.WriteLine("\nSeleccione una opción:");
            Console.WriteLine("1. Gestión de Empleados");
            Console.WriteLine("2. Gestión de Clientes");
            Console.WriteLine("3. Métodos Avanzados");
            Console.WriteLine("4. Salir");
            Console.Write("\nOpción: ");
            string opcion = Console.ReadLine() ?? "";

            switch (opcion)
            {
                case "1":
                    MenuEmpleados(empresa);
                    break;
                case "2":
                    MenuClientes(empresa);
                    break;
                case "3":
                    MenuAvanzado(empresa);
                    break;
                case "4":
                    Console.Clear();
                    Administration.MostrarPie("Fin del proceso");
                    salir = true;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nOpción no válida. Intente de nuevo.");
                    Console.ResetColor();
                    EsperarUsuario();
                    break;
            }
        }
    static void MenuEmpleados(companyClass empresa)
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear();
            Administration.MostrarTitulo("Gestión de Empleados");
            Console.WriteLine("1. Agregar Empleado");
            Console.WriteLine("2. Eliminar Empleado por Nombre y Apellido");
            Console.WriteLine("3. Eliminar Empleado por Identificación");
            Console.WriteLine("4. Mostrar Todos los Empleados");
            Console.WriteLine("5. Actualizar Empleado");
            Console.WriteLine("6. Buscar Empleado por Identificación");
            Console.WriteLine("7. Mostrar Empleados por Cargo");
            Console.WriteLine("8. Actualizar Salario de Empleado");
            Console.WriteLine("9. Volver");
            Console.Write("\nOpción: ");
            string opcion = Console.ReadLine() ?? "";
            switch (opcion)
            {
                case "1":
                    var emp = Administration.CrearEmpleado();
                    if (emp != null)
                    {
                        Console.Write("Número de Identificación: ");
                        var numId = Console.ReadLine();
                        if (!string.IsNullOrEmpty(numId))
                        {
                            empresa.AgregarEmpleado(new employeeClass {
                                id = Guid.NewGuid(),
                                Nombre = emp.Nombre,
                                Apellido = emp.Apellido,
                                NumeroDeIdentificacion = numId,
                                Edad = (byte)emp.Edad,
                                Posicion = emp.Posicion,
                                Salario = (double)emp.Salario
                            });
                            Console.WriteLine("Empleado agregado.");
                        }
                        else Console.WriteLine("Número de identificación inválido.");
                    }
                    else Console.WriteLine("No se pudo crear el empleado.");
                    EsperarUsuario();
                    break;
                case "2":
                    Console.Write("Nombre: "); var nombre = Console.ReadLine();
                    Console.Write("Apellido: "); var apellido = Console.ReadLine();
                    if (!string.IsNullOrEmpty(nombre) && !string.IsNullOrEmpty(apellido) && empresa.EliminarEmpleado(nombre, apellido))
                        Console.WriteLine("Empleado eliminado.");
                    else Console.WriteLine("No encontrado o datos inválidos.");
                    EsperarUsuario();
                    break;
                case "3":
                    Console.Write("Identificación: "); var id = Console.ReadLine();
                    if (!string.IsNullOrEmpty(id) && empresa.EliminarEmpleadoPorIdentificacion(id))
                        Console.WriteLine("Empleado eliminado.");
                    else Console.WriteLine("No encontrado o datos inválidos.");
                    EsperarUsuario();
                    break;
                case "4":
                    empresa.MostrarTodosLosEmpleados();
                    EsperarUsuario();
                    break;
                case "5":
                    Console.Write("Identificación: "); var idAct = Console.ReadLine();
                    var datos = Administration.CrearEmpleado();
                    if (!string.IsNullOrEmpty(idAct) && datos != null)
                    {
                        Console.Write("Nuevo número de identificación: ");
                        var numIdNuevo = Console.ReadLine();
                        if (!string.IsNullOrEmpty(numIdNuevo))
                        {
                            var empActualizado = new employeeClass {
                                id = Guid.NewGuid(),
                                Nombre = datos.Nombre,
                                Apellido = datos.Apellido,
                                NumeroDeIdentificacion = numIdNuevo,
                                Edad = (byte)datos.Edad,
                                Posicion = datos.Posicion,
                                Salario = (double)datos.Salario
                            };
                            if (empresa.ActualizarEmpleado(idAct, empActualizado))
                                Console.WriteLine("Empleado actualizado.");
                            else Console.WriteLine("No encontrado.");
                        }
                        else Console.WriteLine("Número de identificación inválido.");
                    }
                    else Console.WriteLine("No se pudo crear el empleado actualizado o datos inválidos.");
                    EsperarUsuario();
                    break;
                case "6":
                    Console.Write("Identificación: "); var idBusc = Console.ReadLine();
                    if (!string.IsNullOrEmpty(idBusc))
                    {
                        var buscado = empresa.BuscarEmpleado(idBusc);
                        if (buscado != null) buscado.MostrarInformacion();
                        else Console.WriteLine("No encontrado.");
                    }
                    else Console.WriteLine("Identificación inválida.");
                    EsperarUsuario();
                    break;
                case "7":
                    Console.Write("Cargo: "); var cargo = Console.ReadLine();
                    if (!string.IsNullOrEmpty(cargo))
                        empresa.MostrarEmpleadosPorCargo(cargo);
                    else Console.WriteLine("Cargo inválido.");
                    EsperarUsuario();
                    break;
                case "8":
                    Console.Write("Identificación: "); var idSal = Console.ReadLine();
                    if (!string.IsNullOrEmpty(idSal))
                    {
                        var empleado = empresa.BuscarEmpleado(idSal);
                        if (empleado != null)
                        {
                            Console.Write($"Salario actual: {empleado.Salario:F2}\nNuevo salario: ");
                            var nuevoSalarioStr = Console.ReadLine();
                            if (double.TryParse(nuevoSalarioStr, out double nuevoSalario))
                            {
                                empleado.Salario = nuevoSalario;
                                Console.WriteLine("Salario actualizado correctamente.");
                            }
                            else Console.WriteLine("Valor de salario inválido.");
                        }
                        else Console.WriteLine("Empleado no encontrado.");
                    }
                    else Console.WriteLine("Identificación inválida.");
                    EsperarUsuario();
                    break;
                case "9":
                    volver = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    EsperarUsuario();
                    break;
            }
        }
    }

    static void MenuClientes(companyClass empresa)
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear();
            Administration.MostrarTitulo("Gestión de Clientes");
            Console.WriteLine("1. Agregar Cliente");
            Console.WriteLine("2. Eliminar Cliente");
            Console.WriteLine("3. Mostrar Todos los Clientes");
            Console.WriteLine("4. Volver");
            Console.Write("\nOpción: ");
            string opcion = Console.ReadLine() ?? "";
            switch (opcion)
            {
                case "1":
                    var cli = Administration.CrearCliente();
                    empresa.AgregarCliente(cli);
                    Console.WriteLine("Cliente agregado.");
                    EsperarUsuario();
                    break;
                case "2":
                    Console.Write("Nombre: "); var nombre = Console.ReadLine();
                    Console.Write("Apellido: "); var apellido = Console.ReadLine();
                    if (!string.IsNullOrEmpty(nombre) && !string.IsNullOrEmpty(apellido) && empresa.EliminarCliente(nombre, apellido))
                        Console.WriteLine("Cliente eliminado.");
                    else Console.WriteLine("No encontrado o datos inválidos.");
                    EsperarUsuario();
                    break;
                case "3":
                    empresa.MostrarTodosLosClientes();
                    EsperarUsuario();
                    break;
                case "4":
                    volver = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    EsperarUsuario();
                    break;
            }
        }
    }

    static void MenuAvanzado(companyClass empresa)
    {
        bool volver = false;
        while (!volver)
        {
            Console.Clear();
            Administration.MostrarTitulo("Métodos Avanzados");
            Console.WriteLine("1. Mostrar Separador");
            Console.WriteLine("2. Mostrar Pie");
            Console.WriteLine("3. Volver");
            Console.Write("\nOpción: ");
            string opcion = Console.ReadLine() ?? "";
            switch (opcion)
            {
                case "1":
                    Administration.MostrarSeparador();
                    EsperarUsuario();
                    break;
                case "2":
                    Console.Write("Texto del pie: "); var pie = Console.ReadLine();
                    Administration.MostrarPie(pie ?? "");
                    EsperarUsuario();
                    break;
                case "3":
                    volver = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida.");
                    EsperarUsuario();
                    break;
            }
        }
    }
    }

    static void MostrarBanner()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=====================================");
        Console.WriteLine("   Sistema de Gestión de Empleados   ");
        Console.WriteLine("=====================================");
        Console.ResetColor();
    }

    static void EsperarUsuario()
    {
        Console.WriteLine("\nPresione cualquier tecla para continuar...");
        Console.ReadKey();
    }
}