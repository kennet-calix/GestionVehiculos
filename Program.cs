class Program
{
    static void Main(string[] args)
    {
        Carro carro1 = new Carro("Toyota", "Corolla", 2020, 4, "Gasolina");
        Carro carro2 = new Carro("Tesla", "Model 3", 2023, 4, "Eléctrico");

        Moto moto1 = new Moto("Yamaha", "FZ25", 2021, 250, true);
        Moto moto2 = new Moto("Honda", "CBR500R", 2022, 500, false);

        carro1.MostrarInformacion();
        carro2.MostrarInformacion();

        moto1.MostrarInformacion();
        moto2.MostrarInformacion();

        Console.WriteLine("Presione cualquier tecla para salir...");
        Console.ReadKey();
    }
}