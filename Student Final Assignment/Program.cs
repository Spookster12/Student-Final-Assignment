using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace Student_Final_Assignment
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public virtual List<Post> Posts { get; set; }
    }

    public class Post
    {
        public int PostId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int StudentId { get; set; }
        public virtual Student Student { get; set; }
    }

    public class StudentContext : DbContext
    {
        public DbSet<Student> students { get; set; }
        public DbSet<Post> posts { get; set; }
    }
    class Program
    {
        static void Main(string[] args)
        {
            using (var db = new StudentContext())
            {
                Console.Write("enter your name: ");
                var name = Console.ReadLine();

                var student = new Student { Name = name };
                db.students.Add(student);
                db.SaveChanges();

                var query = from b in db.students orderby b.Name select b;

                Console.WriteLine("all student in the database: ");
                foreach (var item in query)
                {
                    Console.WriteLine(item.Name);
                }
                Console.WriteLine("press any key to exit");
                Console.ReadKey();
            }
        }
    }
}
