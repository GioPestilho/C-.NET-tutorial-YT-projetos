namespace Aula19;
using System.IO;

public class Program
{
    public static void Main()
    {
        //1. Estrutura
        string path = @"C:\Users\giova\OneDrive\Área de Trabalho";
        string fileName = "listaDeCompras.txt";
        string filePath = Path.Combine(path, fileName);

        List<string> shoopingList = new List<string>();

        //2. Lógica
        if (File.Exists(filePath))
        {
            shoopingList.AddRange(File.ReadAllLines(filePath));
        }

        Console.WriteLine(" --Lista de Compras-- ");

        while (true)
        {

            Console.WriteLine("\n1. Adicionar item");
            Console.WriteLine("2. Remover item");
            Console.WriteLine("3. Exibir lista");
            Console.WriteLine("4. Excluir valores da lista");
            Console.WriteLine("5. Sair");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("Digite nome do item para adicionar:");
                    string newItem = Console.ReadLine();

                    if (!string.IsNullOrEmpty(newItem))
                    {
                        shoopingList.Add(newItem);
                    }
                    else
                    {
                        Console.WriteLine("O nome do item não pode ser vazio.");
                    }
                    File.WriteAllLines(filePath, shoopingList);
                break;

                case "2":
                    Console.WriteLine("Digite o item para remover:");
                    string itemToRemove = Console.ReadLine();
                   
                    if (shoopingList.Remove(itemToRemove))
                    {
                        Console.WriteLine($"Item '{itemToRemove}' removido com sucesso.");
                    }
                    else
                    {
                        Console.WriteLine($"Item '{itemToRemove}' não encontrado.");
                    }
                    shoopingList.Remove(itemToRemove);

                    File.WriteAllLines(filePath, shoopingList);
                break;

                case "3":
                    Console.WriteLine("\nLista de Compras:");

                    if(shoopingList.Count == 0)
                    {
                        Console.WriteLine("A lista de compras está vazia.");
                    }
                    else
                    {
                        foreach (var item in shoopingList)
                        {
                            
                            Console.WriteLine($"{shoopingList.IndexOf(item) + 1}. {item}");
                            
                        }
                    }
                    
                break;

                case "4":
                    shoopingList.Clear();
                    Console.WriteLine("\nLista de compras esvaziada.");

                    break;

                case "5":
                    File.WriteAllLines(filePath, shoopingList);
                    Console.WriteLine("\nSaindo do programa... Até mais!");
                    return;

                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }
        }
    }
}