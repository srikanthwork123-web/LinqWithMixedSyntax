using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqWithMixedSyntax
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Synatx:
             * Mixed Syntax
Mixed syntax is the combination of query syntax and method syntax.
Syntax:
(from object in datasource
where condition
select object).Method()
            */

            List<int> list = new List<int> { 1, 2, 3, 4, 5, 6 };
            var MaxValue = (from obj in list
                               select obj).Max();//max value in the list
            Console.WriteLine(MaxValue);


            var MinValue = (from obj in list
                            select obj).Min();//min value in the list

            Console.WriteLine(MinValue);


            Console.ReadLine();
        }
    }
}
