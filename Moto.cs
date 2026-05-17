using System;

public class Moto : Vehiculo
{
    public int Cilindrada { get; set; }
    public bool TieneMaletero { get; set; }

    public Moto(string marca, string modelo, int año, int cilindrada, bool tieneMaletero)
        : base(marca, modelo, año)
    {
        Cilindrada = cilindrada;
        TieneMaletero = tieneMaletero;
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine("Información de la Moto:");
        Console.WriteLine($"Marca: {Marca}");
        Console.WriteLine($"Modelo: {Modelo}");
        Console.WriteLine($"Año: {Año}");
        Console.WriteLine($"Cilindrada: {Cilindrada} cc");
        Console.WriteLine($"Tiene maletero: {(TieneMaletero ? "Si" : "No")}");
        Console.WriteLine();
    }
}