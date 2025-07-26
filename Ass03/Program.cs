namespace Ass03
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region 1- Write a program that takes a number from the user then print yes if 
            //that number can be divided by 3 and 4 otherwise print no.
            Console.Write("Enter Number : ");
            int x = int.Parse (Console.ReadLine());
            if (x % 3 == 0 && x % 2 == 0)
            {
                Console.WriteLine("Yes");
            }
            else
            {
                Console.WriteLine("No");
            }
            #endregion

            #region 2- Write a program that allows the user to insert an integer then 
                    //print negative if it is negative number otherwise print positive.
            Console.Write("Enter Number : ");
            int Y = int.Parse(Console.ReadLine());
            switch (Y)
            {
                case < 0:
                    Console.WriteLine("Negative");
                    break;
                default :
                    Console.WriteLine("Positive");
                    break;
            }
            #endregion

            #region 3- Write a program that takes 3 integers from the user then 
                   //prints the max element and the min element.

            Console.Write("Enter First Number : ");
            int X1 = int.Parse(Console.ReadLine());
            Console.Write("Enter Second Number : ");
            int X2 = int.Parse(Console.ReadLine());
            Console.Write("Enter Third Number : ");
            int X3 = int.Parse(Console.ReadLine());
            if (X1 > X2 && X1 > X3)
            {
                Console.WriteLine($"Max Number : {X1}");
            }
            else if (X2 > X1 && X2 > X3)
            {
                Console.WriteLine($"Max Number : {X2}");
            }
            else
            {
                Console.WriteLine($"Max Number : {X3}");
            }
            //Min
            if (X1 < X2 && X1 < X3)
            {
                Console.WriteLine($"Min Number : {X1}");
            }
            else if (X2 < X1 && X2 < X3)
            {
                Console.WriteLine($"Min Number : {X2}");
            }
            else
            {
                Console.WriteLine($"Min Number : {X3}");
            }
            //Or Another Way
            Console.WriteLine("============Another way===============");
            int Max = Math.Max(X1, Math.Max(X2 , X3));
            int Min = Math.Min(X1, Math.Min(X2, X3));
            Console.WriteLine($"Max Number : {Max}");
            Console.WriteLine($"Max Number : {Min}");

            #endregion

            #region 4- Write a program that allows the user to insert an integer number 
                    //then check If a number is even or odd.

            Console.Write("Enter Integer Number : ");
            int Z = int.Parse(Console.ReadLine());
            switch(Z % 2)
            {
                case 0:
                    Console.WriteLine("The Number is Even");
                    break;
                default:
                    Console.WriteLine("The Number is Odd");
                    break;

            }

            #endregion

            #region 5- Write a program that takes character from the user then if it is
                    //a vowel chars (a,e,I,o,u) then print (vowel) otherwise print (consonant).

            Console.Write("Enter Character : ");
            char C = char.ToLower(Console.ReadKey().KeyChar);
            Console.WriteLine();
            
            switch (C)
            {
                case 'a':
                case 'e':
                case 'i':
                case 'o':
                case 'u':
                    Console.WriteLine("Vowel Char");
                    break;
                default:
                    Console.WriteLine("Consonant Char");
                    break;
            }
            #endregion

        }
    }
}
