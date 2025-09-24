namespace Sistema_de_Gestión_de_Empleados.models
{
    public class employeeClass : Person
    {
    public Guid id { get; set; }
    public required string NumeroDeIdentificacion { get; set; }
    public required string Posicion { get; set; }
    public double Salario { get; set; }

        // Método privado para calcular la bonificación
        private double CalcularBonificacion()
        {
            return Salario * 0.10;
        }

        // Método público para mostrar la información
        public new void MostrarInformacion()
        {
            double salarioConBonificacion = Salario + CalcularBonificacion();
            base.MostrarInformacion();
            Console.WriteLine($"Identificación: {NumeroDeIdentificacion}");
            Console.WriteLine($"Posición: {Posicion}");
            Console.WriteLine($"Salario con bonificación: {salarioConBonificacion:F2}");
        }
    }
}