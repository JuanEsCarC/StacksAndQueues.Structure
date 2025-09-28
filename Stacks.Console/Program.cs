using StackUsingArray;
using StackUsingList;
using System.ComponentModel.Design;


//var stack = new StackUsingArray <string>(10);
var stack = new StackUsingList<string>();
var opt = 0;

try
{

    do
    {
        opt = Menu();
        switch (opt)
        {
            case 1:
                Console.Write("Enter a value to push: ");
                stack.Push(Console.ReadLine()!);
                break;
            case 2:
                Console.WriteLine(stack.Peek());
                break;
            case 3:
                Console.WriteLine(stack.Pop());
                break;
            case 0:
                Console.WriteLine("Exiting...");
                break;
            default:
                Console.WriteLine("Invalid option. Try again.");
                break;
        }
    }
    while (opt != 0);

}
catch (Exception ex)
{
	Console.WriteLine(ex.Message);
}

int Menu()
{
    //Console.Clear();
    Console.WriteLine("1. Push");
    Console.WriteLine("2. Peek");
    Console.WriteLine("3. Pop");
    Console.WriteLine("0. Exit");
    Console.Write("Select an option: ");
    return int.Parse(Console.ReadLine()!);
}

