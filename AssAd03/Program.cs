namespace AssAd03
{
    internal class Program
    {


        #region 1.implement a function to reverse the elements of a queue using a stack.Given a Queue,

        public static void ReverseQueue(Queue<int> q)
        {
            Stack<int> s = new Stack<int>();

            while (q.Count > 0)
            {
                s.Push(q.Dequeue());
            }

            while (s.Count > 0)
            {
                q.Enqueue(s.Pop());
            }
        }
        #endregion

        #region 2.Given a Stack, implement a function to check if a string of parentheses is balanced using a stack.

        public static bool IsBalanced(string expr)
        {
            Stack<char> s = new Stack<char>();

            foreach (char c in expr)
            {
                if (c == '(' || c == '{' || c == '[')
                {
                    s.Push(c);
                }
                else if (c == ')' || c == '}' || c == ']')
                {
                    if (s.Count == 0) return false;

                    char top = s.Pop();

                    if ((c == ')' && top != '(') ||
                        (c == '}' && top != '{') ||
                        (c == ']' && top != '['))
                    {
                        return false;
                    }
                }
            }

            return s.Count == 0;
        }



        #endregion



        static void Main(string[] args)
        {
            #region 1.implement a function to reverse the elements of a queue using a stack.Given a Queue,


            Queue<int> q = new Queue<int>();
            q.Enqueue(1);
            q.Enqueue(2);
            q.Enqueue(3);
            q.Enqueue(4);

            Console.WriteLine("Original Queue: " + string.Join(", ", q));

            ReverseQueue(q);

            Console.WriteLine("Reversed Queue: " + string.Join(", ", q));


            #endregion

            #region 2. Given a Stack, implement a function to check if a string of parentheses is balanced using a stack.


            string input = "[()]{}";

            if (IsBalanced(input))
                Console.WriteLine("Balanced");
            else
                Console.WriteLine("Not Balanced");
            #endregion


        }
    }
}
