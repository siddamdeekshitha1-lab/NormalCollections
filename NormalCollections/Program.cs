using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NormalCollections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList al=new ArrayList();
            al.Add("AAA");
            al.Add("BBB");
            al.Add("CCC");
            foreach (string std in al)
            {
                Console.WriteLine("Students names:"+std);
            }
            Hashtable ht= new Hashtable();
            ht.Add("1", "AAA");
            ht.Add("2", "BBB");
            ht.Add("3", "CCC");
            foreach (DictionaryEntry de in ht)
            {
                Console.WriteLine($"Key = {de.Key}, Value = {de.Value}");
            }
            Queue q= new Queue();
            q.Enqueue("AAA");
            q.Enqueue("BBB");
            q.Enqueue("CCC");
            Console.WriteLine("Standing in line for lunch");
            foreach(var i in q)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("dequeue of 1 student");
            Console.WriteLine("----------FIRST IN FIRST OUT-------------------");
            Console.WriteLine("removing one student:"+q.Dequeue());
            Console.WriteLine("After dequeue :");

            foreach (var i in q)
            {
                Console.WriteLine(i);
            }
            Stack s=new Stack();
            s.Push("C#");
            s.Push("ASP.NET");
            s.Push("SQL");
            Console.WriteLine("Books Stacked in the Library");
            foreach (var books in s)
            {
                Console.WriteLine("books" + books);
            }
            Console.WriteLine("-------------last in first out-------");
            Console.WriteLine("poped one book   " + s.Pop());
            Console.WriteLine("books after pop: ");
            foreach (var books in s)
            {
                Console.WriteLine("books" + books);
            }
        }
        
    }
}
