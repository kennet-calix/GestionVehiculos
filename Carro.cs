public class Carro : Vehiculo
{
    public int NumeroPuertas { get; set; }
    public string TipoCombustible { get; set; }

    public Carro(string marca, string modelo, int año, int numeroPuertas, string tipoCombustible)
        : base(marca, modelo, año)
    {
        NumeroPuertas = numeroPuertas;
        TipoCombustible = tipoCombustible;
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine("Información del Carro:");
        Console.WriteLine($"Marca: {Marca}");
        Console.WriteLine($"Modelo: {Modelo}");
        Console.WriteLine($"Año: {Año}");
        Console.WriteLine($"Número de puertas: {NumeroPuertas}");
        Console.WriteLine($"Tipo de combustible: {TipoCombustible}");
        Console.WriteLine();
    }
}