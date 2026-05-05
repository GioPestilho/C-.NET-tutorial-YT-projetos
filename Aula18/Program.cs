namespace Aula18;
using System.IO;

public class Program
{
    public static void Main()
    {
        //1. Criar um arquivo
        /*string content = "Olá mundo";
        File.WriteAllText("teste2.txt", content);

        Console.WriteLine("Arquivo criado com sucesso!");*/

        //2. Criar arquivo em local específico
        //string path = @"C:\Riot Games\fileName.txt";

        //string content = "Olá mundo!!";

        //File.WriteAllText(path, content);

        //Console.WriteLine("Arquivo criado com sucesso!");

        //3.Criar um arquivo Word
        //string path = @"C:\Riot Games\";
        //string fileName = "myDocument.doc";
        //string filePath = path + fileName;

        //string content = "Olá mundo!!";

        //File.WriteAllText(filePath, content);

        //Console.WriteLine("Arquivo Word criado com sucesso!");

        //4. Inserir texto em um arquivo existente
        string path = @"C:\Users\giova\OneDrive\Área de Trabalho\";
        string fileName = "Jogos instalados.txt";
        string filePath = path + fileName;

        //string additionalContent = "\nCurso de C# e .NET ";

        //File.AppendAllText(filePath, additionalContent);

        //Console.WriteLine("Texto adicionado ao arquivo Word com sucesso!");

        //5. Ler o conteúdo de um arquivo
        string fileContent = File.ReadAllText(filePath);
        Console.WriteLine("Conteúdo do arquivo: \n\n" + fileContent);

    }
}