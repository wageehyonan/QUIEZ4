using static Quez_Linq_And_Advanced.ListGenerators;
namespace Quez_Linq_And_Advanced
{
    public class Program
    {
        
        static void Main(string[] args)
        {
            ///////////////////////Question1////////////////
            int x=5,y=6;
            Hellper<int>.swap(ref x, ref y);
            Console.WriteLine($"X ={x} , y ={y}");
            string str1 = "heloo";
            string str2 = "welcome";
            Hellper<string>.swap(ref str1,ref  str2 );
            Console.WriteLine($"Str1 ={str1} , Str2 ={str2}");

            //////////////////////////////////////////////
            /// question1
            var result1=ProductList.GroupBy(p=>p.Category).Select(p=>p.Average(c=>c.UnitPrice));
            foreach (var item in result1)
            {
                Console.WriteLine(item);
            }

            // ques2
            var  result2 = ProductList.Take(5).Where(p => p.Category == "Saafood").MaxBy(c => c.UnitPrice);
            
                Console.WriteLine(result2);
            
                    //q3
            var result3=CustomerList.SelectMany(p=>p.Orders).OrderBy(c=>c.Total);

            foreach (var item in result3)
            {
                Console.WriteLine(item);
            }

            //q4
            var result4 = ProductList.Where(p => p.UnitsInStock == 0).OrderBy(c => c.ProductName);

            foreach (var item in result4)
            {
                Console.WriteLine(item);
            }
            //q5
            var result5 = CustomerList.CountBy(c => c.Orders).Where(p => p.Value > 10).SelectMany(x=>x.Key);
            foreach (var item in result5)
            {
                Console.WriteLine(item);
            }

            //q6

            var result6 = ProductList.Where(p => p.Category == "Condiments");
            foreach (var item in result6)
            {
                Console.WriteLine(item);
            }
            ////7
            ///
            var result7 = ProductList.Where(p => p.ProductName.Substring(0, 1) == "C");
            foreach (var item in result7)
            {
                Console.WriteLine(item);
            }

            ///q8
            ///
            var result8 = order_list?.Where(o => o.Total > 300).Any();
           
                Console.WriteLine(result8);
            


        }
    }
}
