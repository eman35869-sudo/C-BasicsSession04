namespace C_BasicsSession04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print
            the second price (index 1)
             */
            Console.WriteLine("Q1");

            double[] prices={25.5, 40.0, 33.75};
            Console.WriteLine(prices[1]);

            Console.WriteLine("\n");
            Console.WriteLine("\n");


            /*
             Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and
             shelf 1 has 1, 4 copies. Print the number of copies on shelf 1, slot 0
             */

            Console.WriteLine("Q2");
            int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };          
            Console.WriteLine(shelfCopies[1, 0]);

            Console.WriteLine("\n");
            Console.WriteLine("\n");



            /*
             Write a method called PrintWelcomeMessage that takes no parameters and prints
                " Welcome to the Library!". Call it from Main
             */
            Console.WriteLine("Q3");

            PrintWelcomeMessage();
            Console.WriteLine("\n");
            Console.WriteLine("\n");

            /*
             Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it with
                   "Clean Code"
             */
            Console.WriteLine("Q4");
            PrintBookTitle("Clean Code");
            Console.WriteLine("\n");
            Console.WriteLine("\n");

            /*
             Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable
            int pages = 400; and print pages afterward. What do you expect to see, and why?

             */

            Console.WriteLine("Q5");
            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine(pages);
            //وانا عامله الطباعه في الداله نفسها و بنادي عليها هيطبع ليا بعد الجمع
            //  integer هيطبع  قيمه ال  main ولكن لو عملت الطباعه بره في ال
            Console.WriteLine("\n");
            Console.WriteLine("\n");



            /*
             Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0]. Call it
            with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward. What do you expect to
            see, and why?

             */
            Console.WriteLine("Q6");
            double[] prices1 = { 25.5, 40.0 };
            ApplyDiscount(prices1);
            Console.WriteLine(prices1[0]);
            Console.WriteLine("\n");
            Console.WriteLine("\n");
            /*
               وفي الحالتين طلع ليا نفس الناتجmain اللي لسه مكريتها ومره في ال method طبعتها مرين مره جوه ال 
             */

            /*
             Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.
            Call it and print pages afterward. How is the result different from question 5?
            */
            Console.WriteLine("Q7");
            int pages_2 = 400;
            AddBonusPagesByRef(ref pages_2);
            Console.WriteLine(pages_2);
            Console.WriteLine("\n");
            Console.WriteLine("\n");

            /*
             Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a
             new array { 10.0, 12.5, 15.0 }. Call it with your prices array and print prices.Length
             afterward.*/

            Console.WriteLine("Q8");
            double[] prices_3 = { 25.5, 40.0 };
            ReplaceArray(ref prices_3);
            Console.WriteLine(prices_3.Length);
            Console.WriteLine("\n");
            Console.WriteLine("\n");
            /*
             Write a method bool TryGetPrice(string title, out double price) that returns true and sets
            price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0. Call it
             
             */
            Console.WriteLine("Q9");
            double price;
            bool result = TryGetPrice("Clean Code", out price);
           // bool result = TryGetPrice("Clean ", out price);
            Console.WriteLine(result);
            Console.WriteLine(price);

            Console.WriteLine("\n");
            Console.WriteLine("\n");

            /*Write a method PrintBookInfo(string title, int pages = 300) where pages is optional. Call
               it once with only a title, and once passing both a title and pages*/
            Console.WriteLine("Q10");
            PrintBookInfo("hi1");
            PrintBookInfo("hi2", 1000);
            Console.WriteLine("\n");
            Console.WriteLine("\n");

            /*
             Using the PrintBookInfo method from the question above, call it by naming the
            parameters, passing pages before title
             */
            Console.WriteLine("Q11");
            PrintBookInfo(pages: 1000, title: "Hi");
            Console.WriteLine("\n");
            Console.WriteLine("\n");

            /*
             
             Write a method PrintAllTitles(params string[] titles) that prints each title on its own line.
            Call it with three book titles*/
            Console.WriteLine("Q12");
            PrintAllTitles("Hi1", "Hi2", "Hi3");
            Console.WriteLine("\n");
            Console.WriteLine("\n");


        }


      





        





        //Q3
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }

        //Q4
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title:" + title);
        }

        //Q5
        static void AddBonusPages(int pages)
        {
            pages = pages + 50;
           // Console.WriteLine(pages);
        }

        //Q6
        static void ApplyDiscount(double[] prices1)
        {
            prices1[0] = prices1[0] - 5;
            Console.WriteLine(prices1[0]);
        }

        //Q7
        static void AddBonusPagesByRef(ref int pages_2)
        {
            pages_2 = pages_2 + 50;
        }


        //Q8
        static void ReplaceArray(ref double[] prices_3)
        {
            prices_3 = new double[] { 10.0, 12.5, 15.0 };
        }
        //Q9
        static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }
            else
            {
                price = 0;
                return false;
            }
        } 
        //Q11
        //Q10
        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine("Book title: " + title);
            Console.WriteLine("Pages: " + pages);
        }
  //Q12


        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }

       




      
    }
}
