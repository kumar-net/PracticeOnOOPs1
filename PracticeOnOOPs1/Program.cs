namespace PracticeOnOOPs1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Prgram starts here");

            //classname object = new classname();
            voidnonviod vn = new voidnonviod();
            Console.WriteLine("Enter the first numer x: ");
           int x = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the Second numer y: ");
            int y = int.Parse(Console.ReadLine());
            Console.WriteLine("the program gives te result : ");
            int add1= vn.add(x,y);
            double mul1 = vn.mul(x,y);
            string name1 = vn.name("Kumar ","Muppidi");
            bool isvalid1 = vn.isvalid(x, y);
            Console.WriteLine(add1);
            Console.WriteLine(mul1);
            Console.WriteLine(name1);
            Console.WriteLine(isvalid1);
            Console.ReadLine();
        }
    }
}
