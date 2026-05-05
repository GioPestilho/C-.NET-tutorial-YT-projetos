namespace Aula22;

public class Program
{
    public static void Main()
    {
        //1. Instancia da Classe Cake - 'New'
        var strawberryCake = new Cake();

        //2. Setar as informações do Bolo
        strawberryCake.Id = 183;
        strawberryCake.Name = "Bolo de Morango Recheado";
        strawberryCake.Description = "Intolerantes a lactone, não consumir";
        strawberryCake.Price = 30;
        strawberryCake.IsFilling = true;

        //3. Imprimir as informações do Bolo
        Console.WriteLine("Id - " + strawberryCake.Id);
        Console.WriteLine("Nome - " + strawberryCake.Name);
        Console.WriteLine("Descrição - " + strawberryCake.Description);
        Console.WriteLine("Valor - R$" + strawberryCake.Price);
        Console.WriteLine("Possui recheio? - " + strawberryCake.IsFilling);

        Console.WriteLine("--------------------------------------------------");

        //--------------------------
        //4. Instancia de bolo de chocolate
        var chocolateCake = new Cake();

        chocolateCake.Id = 93;
        chocolateCake.Name = "Bolo de Chocolate";
        chocolateCake.Description = "Cacau meio amargo 30%";
        chocolateCake.Price = 35;
        chocolateCake.IsFilling = false;

        Console.WriteLine("Id - " + chocolateCake.Id);
        Console.WriteLine("Nome - " + chocolateCake.Name);
        Console.WriteLine("Descrição - " + chocolateCake.Description);
        Console.WriteLine("Valor - R$" + chocolateCake.Price);
        Console.WriteLine("Possui recheio? - " + chocolateCake.IsFilling);

        //--------------------------
        //5. Listas de bolos
        List<Cake> cakeList = new List<Cake>();
        cakeList.Add(strawberryCake);
        cakeList.Add(chocolateCake);

        Console.WriteLine("\nLista de Bolos criados: ");

        //6. Visualizar
        foreach (Cake c in cakeList)
        {
            Console.WriteLine();
            Console.WriteLine("Id - " + c.Id);
            Console.WriteLine("Nome - " + c.Name);
            Console.WriteLine("Descrição - " + c.Description);
            Console.WriteLine("Valor - R$" + c.Price);
            Console.WriteLine("Possui recheio? - " + c.IsFilling);
        }

    }
}