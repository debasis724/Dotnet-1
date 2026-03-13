using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collection
{
    class Program
    {
        static void Main(string[] args)
        {
            //=======================================
            //ArrayList
            //=======================================
            //ArrayList arrayList = new ArrayList()
            //{
            //    "Sam",
            //    "A",
            //    DateTime.Now,
            //    12.45
            //};
            //Console.WriteLine("Number of elements in ArrayList: " + arrayList.Count);
            //Console.WriteLine("Capacity of ArrayList: " + arrayList.Capacity);
            //Console.WriteLine("List using ForEach:");
            //foreach(var item in arrayList)
            //{
            //    Console.WriteLine(item);
            //}
            //arrayList.Add("Ajay");
            //Console.WriteLine("Number of elements in ArrayList: " + arrayList.Count);
            //Console.WriteLine("Capacity of ArrayList: " + arrayList.Capacity);
            //Console.WriteLine("List using ForLoop:");
            //for (int i = 0; i<arrayList.Count; i++)
            //{
            //    Console.WriteLine(arrayList[i]);
            //}
            //    ArrayList studentList = new ArrayList()
            //    {
            //        "Raj", "Anita", "Zoya", "Vidhu", "Gaurav"
            //    };
            //    studentList.Sort();
            //    Console.WriteLine("Sorted List:");
            //    foreach (var item in studentList)
            //    {
            //        Console.WriteLine(item);
            //    }
            //    studentList.Reverse();
            //    Console.WriteLine("Sorted List in Descending Order:");
            //    foreach (var item in studentList)
            //    {
            //        Console.WriteLine(item);
            //    }
            //    studentList.Remove("Raj");
            //    Console.WriteLine("Student List after removing Raj: " + studentList.Count);
            //    foreach (var item in studentList)
            //    {
            //        Console.WriteLine(item);
            //    }
            //    studentList.RemoveAt(1);
            //    Console.WriteLine("Student List after removing element at index 1:");
            //    foreach (var item in studentList)
            //    {
            //        Console.WriteLine(item);
            //    }
            //    studentList.Clear();
            //    Console.WriteLine("Student List after clearing:");
            //    foreach (var item in studentList)
            //    {
            //        Console.WriteLine(item);
            //    }
            //============================================
            //HashTable
            //============================================
            //Hashtable ht = new Hashtable()
            //{
            //    { "HDD", "Hard Disk Drive" },
            //    {"RAM", "Random Access Memory" },
            //    {"CD", "Compact Disk" },
            //    {"KB", "KiloByte" }
            //};
            //Console.WriteLine("Stored values count:" + ht.Count);
            //Console.WriteLine("Keys");
            //foreach(var k in ht.Keys)
            //{
            //    Console.WriteLine(k);
            //}
            //Console.WriteLine("Values");
            //foreach (var v in ht.Values)
            //{
            //    Console.WriteLine(v);
            //}
            //Console.WriteLine("Key - Values");
            //foreach (var k in ht.Keys)
            //{
            //    Console.WriteLine( k + "\t\t" + ht[k]);
            //}
            //Console.ReadKey();
            //===============================
            //SortedList
            //===============================
            //SortedList st = new SortedList()
            //{
            //    { 4, "Hard Disk Drive" },
            //    {2, "Random Access Memory" },
            //    {3, "Compact Disk" },
            //    {1, "KiloByte" }
            //};
            //Console.WriteLine("Stored values count:" + st.Count);
            //Console.WriteLine("Keys");
            //foreach (var k in st.Keys)
            //{
            //    Console.WriteLine(k);
            //}
            //Console.WriteLine("Values");
            //foreach (var v in st.Values)
            //{
            //    Console.WriteLine(v);
            //}
            //Console.WriteLine("Key - Values");
            //foreach (var k in st.Keys)
            //{
            //    Console.WriteLine(k + "\t\t" + st[k]);
            //}
            //Console.ReadKey();
            //========================================
            //Stack
            //========================================
            //Stack stack = new Stack();
            //stack.Push("Vicky");
            //stack.Push("Papun");
            //stack.Push("Raja");
            //stack.Push("Pintu");
            //Console.WriteLine("Stored values in stack count:" + stack.Count);
            //foreach (var s in stack)
            //{
            //    Console.WriteLine(s);
            //}
            //Console.WriteLine("Pop result:" + stack.Pop());
            //Console.WriteLine("Stored values after Pop count:" + stack.Count);
            //foreach (var s in stack)
            //{
            //    Console.WriteLine(s);
            //}
            //Console.WriteLine("Peek result:" + stack.Peek());
            //Console.WriteLine("Stored values after Peek count:" + stack.Count);
            //foreach (var s in stack)
            //{
            //    Console.WriteLine(s);
            //}
            //Console.ReadKey();
            //======================================
            //Queue
            //======================================
            Queue queue = new Queue();
            queue.Enqueue("Vicky");
            queue.Enqueue("Papun");
            queue.Enqueue("Raja");
            queue.Enqueue("Pintu");
            Console.WriteLine("Stored values in Queue count:" + queue.Count);
            foreach (var s in queue)
            {
                Console.WriteLine(s);
            }
            Console.WriteLine("Pop result:" + queue.Dequeue());
            Console.WriteLine("Stored values after Pop count:" + queue.Count);
            foreach (var s in queue)
            {
                Console.WriteLine(s);
            }
            Console.WriteLine("Peek result:" + queue.Peek());
            Console.WriteLine("Stored values after Peek count:" + queue.Count);
            foreach (var s in queue)
            {
                Console.WriteLine(s);
            }
            queue.Clear();
            Console.WriteLine("After clear count is " + queue.Count);
            Console.ReadKey();

        }
    }
}
