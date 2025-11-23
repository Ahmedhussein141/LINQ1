namespace AssignmentLinQ
{
    using System.Threading.Channels;
    using static ListGenerators;

    class CustomComparer : IComparer<string>
    {
        public int Compare(string? x, string? y)
        {
            return string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {


            #region LINQ - Restriction Operators

            #region 1.Find all products that are out of stock.

            //var Result = ProductList.Where(P => P.UnitsInStock == 0);

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}


            #endregion


            #region 2.Find all products that are in stock and cost more than 3.00 per unit.

            //var Result = ProductList.Where(P => P.UnitsInStock > 0 && P.UnitPrice > 3.00m);

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}



            #endregion


            #region 3.Returns  whose index is shorter than their length.

            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var Result = Arr.Where((E, I) => E.Length > I);

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}


            #endregion

            #endregion




            #region Ordering Operators

            #region 1.Sort a list of products by name

            //var Result = ProductList.OrderBy(a => a.ProductName);
            //foreach ( var item in Result )
            //    Console.WriteLine(item);



            #endregion


            #region 2.Uses a custom comparer to do a case-insensitive sort of the words in an array.

            //string[] wordss = { "APPLE", "apple", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var Result = wordss.OrderBy(a => a, new CustomComparer());
            //foreach (var word in Result)
            //    Console.WriteLine(word);

            #endregion
            #region 3.Sort a list of products by units in stock from highest to lowest.

            //var Result = ProductList.OrderByDescending(a => a.UnitsInStock);
            //foreach (var word in Result)
            //    Console.WriteLine(word);



            #endregion



            #region 4.Sort a list of digits, first by length of their name, then alphabetically by the name itself.

            // string[] Digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var Result = Digits.OrderBy(a => a.Length).ThenBy(a => a);

            //foreach (var word in Result)
            //    Console.WriteLine(word);



            #endregion



            #region 5.Sort first by-word length, then by a case-insensitive sort of the words in an array.
            //string[] wordss = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };


            //var Result = wordss.OrderBy(a => a.Length).ThenBy(a => a , new CustomComparer());

            //foreach (var word in Result)
            //    Console.WriteLine(word);



            #endregion



            #region 6.Sort a list of products, first by category, then by unit price, from highest to lowest.

            //var Result = ProductList.OrderBy(a => a.Category).ThenByDescending(a => a.UnitPrice);


            //foreach (var word in Result)
            //    Console.WriteLine(word);




            #endregion



            #region 7.Sort first by-word length, then by a case-insensitive descending sort of the words in an array.

            //string[] wordss = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var Result = wordss.OrderBy(a => a.Length).ThenBy(a => a, new CustomComparer());


            //foreach (var word in Result)
            //    Console.WriteLine(word);


            #endregion



            #region 8.Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.

            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var Result = Arr.Where(a => a[1] == 'i' ).Reverse();

            //foreach (var word in Result)
            //    Console.WriteLine(word);


            #endregion

            #endregion


            #region Transformation Operators

            #region 1.Return a sequence of just the names of a list of products.

            //var Result = ProductList.Select(a => a.ProductName);

            //foreach (var word in Result)
            //    Console.WriteLine(word);




            #endregion

            #region 2.Produce a sequence of the uppercase and lowercase versions of each word in the original array(Anonymous Types).
            //string[] wordss = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            //var Result = wordss.Select(a => new
            //{
            //    upper = a.ToUpper(),
            //    lower = a.ToLower(),
            //});

            //foreach (var word in Result)
            //    Console.WriteLine(word);


            #endregion



            #region 3.Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.

            //var Result = ProductList.Select(a => new
            //{
            //    a.ProductName,
            //    Price = a.UnitPrice,
            //});

            //foreach (var word in Result)
            //    Console.WriteLine(word);


            #endregion

            #region 4.Determine if the value of int in an array match their position in the array.


            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var Result = Arr.Select((e, i) => new
            //{
            //    e,
            //    match = e == i ? true : false
            //});


            //foreach (var item in Result)
            //    Console.WriteLine($"{item.e} : {item.match} ");

            #endregion



            #region 5.Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.


            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var Result = from p in numbersA
            //             from v in numbersB
            //             where p < v
            //             select new { p, v };

            //foreach (var result in Result) 
            //{
            //    Console.WriteLine($"{result.p} is less than {result.v}");
            //}

            //Console.WriteLine();

            //// Way02 


            //var Result2 = numbersA.SelectMany(n => numbersB, (a, b) => new
            //{
            //    num1 = a,
            //    num2 = b

            //}).Where(p=>p.num1 < p.num2);

            //foreach (var result in Result2)
            //{
            //    Console.WriteLine($"{result.num1} is less than {result.num2}");
            //}



            #endregion



            #region 6.Select all orders where the order total is less than 500.00.

            //var Result = CustomerList.SelectMany(a => a.Orders).Where(a => a.Total < 500);

            //foreach (var item in Result) 
            //    Console.WriteLine(item);



            #endregion

            #region 7.Select all orders where the order was made in 1998 or later.

            //var Result = CustomerList.SelectMany(a => a.Orders).Where(a => a.OrderDate.Year >= 1998);

            //foreach (var item in Result)
            //    Console.WriteLine(item);




            #endregion

            #endregion




        }
    }
}
