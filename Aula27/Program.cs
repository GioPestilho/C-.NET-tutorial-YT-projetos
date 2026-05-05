namespace Aula27;

public class Program
{
    public static void Main()
    {
        Cake ChocolateCake = new Cake("Chocolate", "Coco", "Chocolate", 2, "Médio");

        Cake StrawberryCake = new Cake("Morango", "Creme", "Chocolate", 3, "Grande");

        Console.WriteLine($"Sabor: {ChocolateCake.Flavor}");
        Console.WriteLine($"Recheio: {ChocolateCake.Filling}");
        Console.WriteLine($"Cobertura: {ChocolateCake.Coverage}");
        Console.WriteLine($"Camadas: {ChocolateCake.Layers}");
        Console.WriteLine($"Tamanho: {ChocolateCake.Size}");

        Console.WriteLine();

        Console.WriteLine($"Sabor: {StrawberryCake.Flavor}");
        Console.WriteLine($"Recheio: {StrawberryCake.Filling}");
        Console.WriteLine($"Cobertura: {StrawberryCake.Coverage}");
        Console.WriteLine($"Camadas: {StrawberryCake.Layers}");
        Console.WriteLine($"Tamanho: {StrawberryCake.Size}");
    }
}