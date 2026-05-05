namespace Aula24
{
    public class Person
    {
        //1. Atributos
        public string Name;
        public int Age;


        //2. Métodos
        public bool IfLegalPerson(int age)
        {
            if(age > 17)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public string IfLegalPersonRefactor(int age)
        {
            string result = age > 17 ? "A pessoa é maior de idade." : "A pessoa é menor de idade.";
            return result;

         
        }
        public string IfLegalPersonRefactorName(int age, string name)
        {
            string result = age > 17 ? "O(A) " + name + " é maior de idade." : "O(A) " + name + " é menor de idade.";
            return result;

                 
        }
    }
}
