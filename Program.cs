namespace Linq_Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Person> person = new List<Person> {
               new Person{ name="Raju" , age=21 ,city="Dholakpur"},
               new Person{ name="Radha" , age=20 ,city="Kollam"},
               new Person{ name="Bheem" , age=30 ,city="Dholakpur"},
               new Person{ name="Mayavi" , age=50 ,city="Kollam"},
               new Person{ name="Chutki" , age=26 ,city="Dholakpur"},
           };
            var people = person.Where(p => p.age > 25 && p.city == "Dholakpur")
                                .Select(p => new { p.name, p.age });

            foreach(var p in people)
            {
                Console.WriteLine($"Name:{p.name} -- Age:{p.age}");
            }
        }
    }
    class Person
    {
        public string name { get; set; }
        public int age { get; set; }
        public string city { get; set; }
    }
}
