namespace Sistema_de_Gestión_de_Empleados.models
{
    public class Customer : Person
    {
        public required string Email { get; set; }
        public required string Telefono { get; set; }

        // Sobrescribe el método MostrarInformacion
        public new void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Teléfono: {Telefono}");
        }
    }
}