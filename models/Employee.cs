namespace Sistema_de_Gestión_de_Empleados.models
{
    public class Employee : Person
    {
        public required string Posicion { get; set; }
        public decimal Salario { get; set; }

        // Método privado para calcular la bonificación
        private decimal CalcularBonificacion()
        {
            return Salario * 0.10m;
        }

        // Sobrescribe el método MostrarInformacion
        public new void MostrarInformacion()
        {
            decimal salarioConBonificacion = Salario + CalcularBonificacion();
            base.MostrarInformacion();
            Console.WriteLine($"Posición: {Posicion}");
            Console.WriteLine($"Salario con bonificación: {salarioConBonificacion:F2}");
        }
    }
}