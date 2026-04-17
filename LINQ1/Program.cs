using System.Diagnostics.Metrics;
using System.Numerics;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LINQ1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Get all products from the "Seafood" category. Print each product's name and price.

            //var result = Source.ProductList.Where(p=> p.Category == "Seafood")
            //                            .Select(p => $"{p.ProductName} - {p.UnitPrice}");

            #endregion

            #region Q2
            //Get a list of only the product names from ProductList. Print each name.

            //var result = Source.ProductList.Select(p => p.ProductName);

            #endregion

            #region Q3
            //Sort all products by UnitPrice (ascending). Print each product's name and price.
            //var result = Source.ProductList.OrderBy(p => p.UnitPrice)
            //                            .Select(p => $"{p.ProductName} - {p.UnitPrice}");


            #endregion

            #region Q4
            //Get all products where UnitPrice is between 10 and 30
            //var result = Source.ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30)
            //                            .Select(p => $"{p.ProductName} - {p.UnitPrice}");

            #endregion

            #region Q5
            // Get all products that are in stock (UnitsInStock > 0) and belong to the "Condiments" category.
            //var result = Source.ProductList.Where(p => p.UnitsInStock > 0 && p.Category == "Condiments")
            //                                .Select(p => $"{p.ProductName} - {p.UnitPrice} - {p.UnitsInStock} in stock");


            #endregion

            #region Q6
            //Create a new anonymous type with three properties:
            //● Name → the product name
            //● Price → the unit price
            //● StockStatus → a string: "Available" if UnitsInStock > 0,
            //otherwise "Out of Stock"
            //● Print the result.

            //var result = Source.ProductList.Select(p => new
            //{
            //    Name = p.ProductName,
            //    Price = p.UnitPrice,
            //    StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            //});


            #endregion

            #region Q7
            //Print each product's name along with its position (1-based) in the list. Expected format: 1.Chai, 2.Chang, etc.
            //var result = Source.ProductList.Select((p, index) => $"{index + 1}. {p.ProductName}");

            #endregion

            #region Q8
            //Sort ProductList by Category ascending, then within each category, sort by UnitPrice descending.
            //var result = Source.ProductList.OrderBy(p => p.Category)
            //                            .ThenByDescending(p => p.UnitPrice)
            //                            .Select(p => $"{p.Category} - {p.ProductName} - {p.UnitPrice}");

            #endregion

            #region Q9
            // Get all products from the "Beverages" category, sorted by UnitsInStock descending. Print name and stock.
            //var result = Source.ProductList.Where(p => p.Category == "Beverages")
            //                            .OrderByDescending(p => p.UnitsInStock)
            //                            .Select(p => $"{p.ProductName} - {p.UnitsInStock}");

            #endregion

            #region Q10
            //Using QUERY SYNTAX with a compound from clause, list
            //all orders placed in 1997 or later showing CustomerID and OrderDate.

            //var result = from c in Source.CustomerList
            //                from o in c.Orders
            //                where o.OrderDate.Year >= 1997
            //                select $"{c.CustomerID} - {o.OrderDate:d}";

            #endregion

            #region Q11
            //Show position number alongside ProductName
            //var result = from p in Source.ProductList.Select((p, index) => new { Product = p, Index = index + 1 })
            //             select $"{p.Index}. {p.Product.ProductName}";

            #endregion

            #region Q12
            //Sort first by-word length and then by a case -insensitive sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = Arr.OrderBy(w => w, new StringCaseInsensitiveComparer());

            #endregion

            #region Q13
            //Create a list of all digits in the array whose second
            //letter is 'i' that is reversed from the order in the
            //original array.
            //string[] Arr = { "aPPLE", "AibAcUs", "bRaNcH", "BIlUeBeRrY", "CilOvEr", "cHeRry" };

            //var result = Arr.Where(w => w.Length > 1 && w[1] == 'i')
            //                .Reverse();


            #endregion

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
        }
    }
}
