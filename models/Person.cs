namespace Sistema_de_Gestión_de_Empleados.models
{
    public class Person
    {
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        public int Edad { get; set; }

        public void MostrarInformacion()
        {
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Apellido: {Apellido}");
            Console.WriteLine($"Edad: {Edad}");
        }
    }
}