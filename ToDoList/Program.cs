using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace ToDoList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the to do list program");
            List<string> taskList = new List<string>();
            string option = "";

            while (option != "e")
            {
                Console.WriteLine("What would you like do do ?");
                Console.WriteLine("Enetr 1 to add a task to the list.");
                Console.WriteLine("Enetr 2 to remove a task from the list.");
                Console.WriteLine("Enter 3 to view the list.");
                Console.WriteLine("Enetr e to exit the program");

                option = Console.ReadLine();

                if(option =="1")
                {
                    Console.WriteLine("please enetr the name of the task to add the list");
                    string task = Console.ReadLine();
                    taskList.Add(task);
                    Console.WriteLine("task added to the list");
;
                }
                else if(option == "2")
                {
                    for (int i = 0; i < taskList.Count; i++) 
                    {
                        Console.WriteLine(i + "; " + taskList[i]);
                    }
                    Console.WriteLine("Pleaseenter the number of the task to remove from the list.");
                    int taskNumber = int.Parse(Console.ReadLine());
                    taskList.RemoveAt(taskNumber);
;
                }
                else if (option == "3")
                {
                    Console.WriteLine("Count tasks int the list :");

                    for(int i = 0; i<taskList.Count; i++)
                    {
                        Console.WriteLine(taskList[i]);
                    }
                }
                else if (option == "e")
                {
                    Console.WriteLine("exiting the program");
                }
                else
                {
                    Console.WriteLine("invalide option, please try again");
                }

            }
            Console.WriteLine("Thank you for yousing the program");

        }
    }
}
