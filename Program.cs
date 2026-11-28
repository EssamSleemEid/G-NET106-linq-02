using LINQ.Models;
using static LINQ.DataSources.Source;

namespace G_NET106_linq_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question10
            //Calculate the total number of units in stock across all products 
            var totalUnits = ProductList.Sum(p => p.UnitsInStock);
            Console.WriteLine("Total units in stock: "+totalUnits);
            #endregion

            #region Question11
            //Find the CHEAPEST and MOST EXPENSIVE product prices 
            var cheapestPrice = ProductList.Min(p => p.UnitPrice);
            var mostExpensivePrice = ProductList.Max(p => p.UnitPrice);
            Console.WriteLine("Cheapest Price: "+cheapestPrice);
            Console.WriteLine("Most Expensive Price: "+mostExpensivePrice);
            #endregion
        }
    }
}
