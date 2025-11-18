using System;

namespace Linq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var persons = GetPersons();

            //foreach (var p in persons)
            //{
            //    if(p.Age > 26)
            //        Console.WriteLine(p);
            //}

            //persons.ForEach(p => Console.WriteLine(p));
            //persons.ForEach(Console.WriteLine);
            //persons.ForEach(p => Print(p));
            //persons.ForEach(Print);

            //var res = persons.CustomWhere(p => p.Age > 26);

            persons.Where(p => p.Age > 26 && p.Name.Length > 3)
                   .ToList()
                   .ForEach(Console.WriteLine);


            //foreach (var item in res2)
            //{
            //    Console.WriteLine(item);
            //}


             persons.Where(p => Over30(p))
              .Select(p => new PersonDto
            {
                Name = p.Name,
                NamesLength = p.Name.Length
            })
          //  .ToList()
            .ForEach(p => Console.WriteLine(p));


            var firstNisse = persons.FirstOrDefault(p => p.Name.Equals("Nisse"));


            

        }

        private static bool Over30(Person p)
        {
            return p.Age > 30;
        }

        private static void Print(Person p)
        {
            Console.WriteLine(p);
        }

        private static List<Person> GetPersons()
        {
            return new List<Person>
            {
                new("Nisse", 20),
                new("Nisse", 21),
                new("Nisse", 22),
                new("Nisse", 23),
                new("Nisse", 24),
                new("Nisse", 24),
                new("Nisse", 26),
                new("Pelle" ,65),
                new("Pelle" ,60),
                new("Pelle" ,62),
                new("Olle" , 66),
                new("Sara" , 54),
                new("Ida" ,  36),
                new("Fia",   45),
                new("Lisa",   45),
                new("Sophia-Magdalena", 32),
            };
        }
    }
}
