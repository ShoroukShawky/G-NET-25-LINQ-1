
using LINQ01.Models;

namespace LINQ01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //var Seafood = Source.ProductList.Where(p => p.Category == "Seafood")
            //      .Select(p => new { p.ProductName, p.UnitPrice });

            //foreach (var item in Seafood)
            //{
            //    Console.WriteLine($"Product Name : {item.ProductName} , Product Price : {item.UnitPrice}m");
            //}
            #endregion

            #region Q2
            //var ProductNames = Source.ProductList.Select(p => p.ProductName);

            //foreach (var p in ProductNames)
            //{
            //    Console.WriteLine(p);
            //}
            #endregion

            #region Q3
            //var result = Source.ProductList.OrderBy(x => x.UnitPrice)
            //    .Select(p => new { p.ProductName, p.UnitPrice });

            //foreach (var p in result)
            //{
            //    Console.WriteLine($"Product Name : {p.ProductName} ,Product Price : {p.UnitPrice}m");
            //}
            #endregion

            #region Q4
            //var result = Source.ProductList.Where(x => x.UnitPrice >= 10 && x.UnitPrice <= 30 )
            //    .Select(p => new { p.ProductName, p.UnitPrice });

            //foreach (var p in result)
            //{
            //    Console.WriteLine($"Product Name : {p.ProductName} ,Product Price : {p.UnitPrice}m");
            //}
            #endregion

            #region Q5
            //var result = Source.ProductList.Where(x => x.UnitsInStock > 0 && x.Category == "Condiments");

            //foreach (var p in result)
            //{
            //    Console.WriteLine($"Product Name : {p.ProductName} ,Product Price : {p.UnitPrice}m");
            //}
            #endregion

            #region Q6
            //var result = Source.ProductList.Select(p => new { p.ProductName, p.UnitPrice, StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock" });
            //foreach (var p in result)
            //{
            //    Console.WriteLine(p);
            //}
            #endregion

            #region Q7
            //var result = Source.ProductList.Select((p, i) => $"{i + 1}. {p.ProductName}");

            //foreach (var p in result)
            //{
            //    Console.WriteLine(p);
            //}
            #endregion

            #region Q8
            //var result = Source.ProductList.OrderBy(x => x.Category).ThenByDescending(x => x.UnitPrice);

            //foreach (var p in result)
            //{
            //    Console.WriteLine($"{p.Category} , {p.ProductName} , {p.UnitPrice}");
            //}
            #endregion

            #region Q9
            //var result = Source.ProductList.Where(p => p.Category == "Beverages").OrderByDescending(x => x.UnitsInStock);

            //foreach (var p in result)
            //{
            //    Console.WriteLine($"{p.ProductName} , {p.UnitsInStock}");
            //}
            #endregion

            #region Q10
            //var result = from c in Source.CustomerList
            //             from o in c.Orders
            //             where o.OrderDate.Year >= 1997
            //             select new {c.CustomerID , o.OrderDate};

            //foreach (var p in result)
            //{
            //    Console.WriteLine($"{p.CustomerID} , {p.OrderDate}");
            //}
            #endregion

            #region Q11
            //var result = Source.ProductList.Select((p, i) => new {Position = i + 1 , p.ProductName} );

            //foreach (var p in result)
            //{
            //    Console.WriteLine(p);
            //}
            #endregion

            #region Q12
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" }; 

            //var result = Arr.OrderBy(x=> x.Length).ThenBy(x=> x , StringComparer.OrdinalIgnoreCase);

            //foreach (var p in result)
            //{
            //    Console.WriteLine(p);
            //}
            #endregion

            #region Q13

            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var result = digits.Where(x => x[1] == 'i').Reverse();

            foreach (var d in result)
            {
                Console.WriteLine(d);
            }
            #endregion
        }
    }
}
