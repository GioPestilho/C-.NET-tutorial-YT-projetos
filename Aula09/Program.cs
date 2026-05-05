namespace Aula09
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("=========Operadores Lógicos=========\n");

            bool isAnimal = true;
            bool isAquatic = false;

            Console.WriteLine("Informações do Ser: ");
            Console.WriteLine("\nÉ animal: " + isAnimal);
            Console.WriteLine("É aquático: " + isAquatic);

            //Operador OR (||)
            if (isAnimal || isAquatic)
            {
                Console.WriteLine("\nTalvez um animal, ou então algo aquático, quem sabe um animal aquático?");
            }
            else
            {
                Console.WriteLine("\nÉ terrestre e não é animal");
            }

            //Operador AND (&&)
            if (isAnimal && isAquatic)
            {
                Console.WriteLine("\nDe fato, um animal aquático");
            }
            else
            {
                Console.WriteLine("\nNão é um animal aquático, talvez uma planta?");
            }

            //Operador NOT (!)
            if (!isAnimal)
            {
                Console.WriteLine("\nNão é um animal, aí vc me quebra.");
            }
            else
            {
                Console.WriteLine("\nÉ um tartarugo.");
            }
        }
    }
}