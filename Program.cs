using System.Xml.Linq;

namespace BroCodeWhileLoops
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // While Loop = Repeats some code while some condition remains true

            Console.Write("Enter your name: ");
            String name = Console.ReadLine();

            while (name == "")
            {
                Console.Write("Enter your name: ");
                name = Console.ReadLine();


            }
            Console.WriteLine("Hello " + name);


            Console.ReadKey();
        }
    }
}
