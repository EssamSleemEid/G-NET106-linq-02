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
        }
    }
}
