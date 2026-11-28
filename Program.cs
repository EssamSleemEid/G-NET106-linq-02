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

            #region Question16
            //Get the first product whose price is greater than $50. 
            var firstOver50 = ProductList.First(p => p.UnitPrice > 50);
            Console.WriteLine("First product > $50: "+firstOver50.ProductName+" "+firstOver50.UnitPrice);
            #endregion

            #region Question17
            //Try to get the first product with a price > $500.  it returns null instead of throwing.
            var firstOver500 = ProductList.FirstOrDefault(p => p.UnitPrice > 500);
            Console.WriteLine(firstOver500 is not null ? "Found: " + firstOver500.ProductName+" "+firstOver500.UnitPrice :null);
            #endregion
        }
    }
}
