namespace Sistema_de_Gestión_de_Empleados.models
{
    public class abstracPerson
    {
        protected Guid Id { get; set; }
        protected string? Nombre { get; set; }
        protected string? Apellido { get; set; }
        protected int Edad { get; set; }

        public abstracPerson(string? nombre, string? apellido, int edad)
        {
            Id = Guid.NewGuid();
            Nombre = nombre;
            Apellido = apellido;
            Edad = edad;
        }
    }
}