using System.Linq;
using static G_NET_27_Linq_02.DataSource.Source;
namespace G_NET_27_Linq_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //var result = ProductList.OrderByDescending(p=>p.UnitPrice).Take(3);
            #endregion
            #region Q2
            //var result = ProductList.Skip(5).Take(5);
            #endregion
            #region Q3
            //var result = ProductList.TakeWhile(p => p.UnitPrice < 25).OrderBy(p => p.UnitPrice);
            #endregion
            #region Q4

            //bool result = ProductList.Where(p=>p.Category== "Seafood").All(p =>  p.UnitsInStock > 0);
            //Console.WriteLine(result);
            #endregion
            #region Q5
            //int[] ids = { 3, 9, 13, 18 };
            //bool result = ids.Contains(9);
            //Console.WriteLine(result);
            #endregion
            #region Q6
            //var result = ProductList.GroupBy(p=>p.Category);
            //foreach (var group in result)
            //{
            //    Console.WriteLine($"Category: {group.Key} && Count {group.Count()}");
            //    foreach (var item in group)
            //        Console.WriteLine($"{item}");
            //}
            #endregion
            #region Q7
            //var result = ProductList.GroupBy(p => p.Category).Select(g=> new { Category = g.Key , ProductName= g.Select(p=>p.ProductName) });
            //foreach (var group in result)
            //{
            //    Console.WriteLine($"Category: {group.Category}");
            //    Console.WriteLine("*************************");
            //    foreach (var item in group.ProductName)
            //        Console.WriteLine($"{item}");
            //}
            #endregion
            #region Q8
            //var result = ProductList.GroupBy(p => p.Category).Where(p => p.Count() > 0).Select(g=>g.Key);
            #endregion
            #region Q9
            //var result = from c in CustomerList
            //             group c by c.Country
            //             into G
            //             select new { Country = G.Key, Count = G.Count(), TotalOrderValue = G.SelectMany(p=> p.Orders).Count()};
            #endregion
            #region Q10
            //var result = ProductList.Sum(p=>p.UnitsInStock);
            //Console.WriteLine(result);
            #endregion
            #region Q11
            //var CheapProducts = ProductList.Min(p => p.UnitPrice);
            //var expensiveProducts = ProductList.Max(p => p.UnitPrice);
            //Console.WriteLine($"Cheapest Product Price: {CheapProducts}");
            //Console.WriteLine($"Expensive Product Price: {expensiveProducts}");
            #endregion
            #region Q12
            //var result = ProductList.Select(p => p.Category).Distinct();
            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion
            #region Q13
            //int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            //int[] setB = { 3, 6, 9, 12, 15, 13 };

            //var result = setA.Except(setB);

            #endregion
            #region Q14
            //string[] list1 = { "Germany", "France", "UK", "Spain" };
            //string[] list2 = { "france", "SPAIN", "Italy" };
            //var result = list1.Except(list2, StringComparer.OrdinalIgnoreCase);

            #endregion
            #region Q15
            //var result = ProductList.ToDictionary(p => p.ProductID);
            //Console.WriteLine(result[18]);

            #endregion
            #region Q16
            //var result = ProductList.Where(p => p.UnitPrice > 50).First();
            //Console.WriteLine(result);
            #endregion
            #region Q17
            //var result = ProductList.Where(p => p.UnitPrice > 500).FirstOrDefault();
            //Console.WriteLine(result);
            #endregion
            #region Q18
            //var result = Enumerable.Range(1, 10).Select(i =>  i * 7);

            #endregion
            #region Q19
            //var result = Enumerable.Range(1, 30).Where(i => i % 2 == 0);
            #endregion
            #region Q20
            //var result= ProductList.Select(p => p.ProductName).Take(3).Concat(CustomerList.Select(c => c.CompanyName).Take(3));

            #endregion
            #region Q21
            //var result = ProductList.Zip(CustomerList,(p,c)=> $"{p.ProductName} Sold to {c.CompanyName}");
            #endregion



            //foreach (var item in result)
            //    Console.WriteLine(item);
        }
    }
}
