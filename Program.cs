using System.Reflection.Metadata;
using System.Xml.Linq;

namespace C__Advanced_Session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1: Student Grade Manager
            //Question-1
            List<int> Grades = [85, 92, 78, 95, 88, 70, 100, 65];
            //Question-2
            Console.WriteLine($"Grades: [{string.Join(",", Grades)}]\n");
            Console.WriteLine($"Count {Grades.Count} , First:{Grades[0]} , Last:{Grades[Grades.Count - 1]}\n");
            //Question-3
            Grades.Sort();
            Console.WriteLine("Grades After Sort");
            Console.WriteLine($"Grades: [{string.Join(",", Grades)}]\n");
            //Question-4
            int Above90 = Grades.Find(n => n > 90);
            Console.WriteLine($"the First number Above 90 is : {Above90}\n");
            //Question-5
            List<int> below75 = Grades.FindAll(n => n < 75);
            Console.WriteLine($"The numbers Below 75 are: [{string.Join(",", below75)}]\n");
            //Question-6
            Console.WriteLine($"All numbers  below 75 are removed {Grades.RemoveAll(n => n < 75)}\n");
            //Question-7
            Console.WriteLine($"Check if any grade equals 100 : {Grades.Contains(100)}\n");
            //Question-8
            List<string> formattedGrades = Grades.Select(n => $"Grade: {n}").ToList();
            Console.WriteLine($"formattedGrades: [{string.Join(",", formattedGrades)}]\n");
            Console.WriteLine("================================");
            #endregion:


            #region Exercise 2: Leaderboard
            //Question-1
            Dictionary<int, string> players = new()
            {

                [500] = "Ahmed",
                [200] = "Sara",
                [800] = "Ali",
                [350] = "Mona",

            };

            //Question-2
            Console.WriteLine("Players After Sorted");
            foreach (var player in players.OrderBy(s => s.Key))
            { Console.WriteLine(player); }
            //Question-3

            Console.WriteLine($"First Key:{players.First().Key} , First Value:{players.First().Value}\n");

            //Question-4
            Console.WriteLine($"Check if score 500 exists :{players.ContainsKey(500)}\n");
            //Question-5
            Console.WriteLine($"Safely get the player with score 999 :{players.ContainsKey(999)}\n");
            //Question-6
            Console.WriteLine("Remove the player with score 200 and print the updated list");
            players.Remove(200);
            foreach (var player in players.OrderBy(s => s.Key))
            { Console.WriteLine(player); }
            Console.WriteLine("================================");
            #endregion

            #region Exercise 3: Phone Book

            //Question-1
            Dictionary<string, int> contacts = new()
            {
                ["Abdelrahman"] = 010,
                ["Doaa"] = 011,
                ["Mohab"] = 012,
                ["Ahmed"] = 015
            };
            //Question-2
            contacts.Add("Nour", 020);
            //Question-3
            try
            {
                contacts.Add("Doaa", 011);
            }
            catch (Exception)
            { Console.WriteLine("Invalid Addtion bec you have this key in the contactDictionary "); }
            //Question-4
            Console.WriteLine(contacts.TryAdd("Doaa", 011));
            //Question-5
            Console.WriteLine(contacts.ContainsValue(97));
            //Question-6


            bool IsGet = contacts.TryGetValue("Karim", out int val);
            if (!IsGet) Console.WriteLine("Not Found");
            Console.WriteLine(val);

            //Question-7
            Console.WriteLine("all Keys on one line");
            Console.Write($"{string.Join(",", contacts.Keys)} \n");


            Console.WriteLine("\nall Values on one line");
            Console.Write($"{string.Join(",", contacts.Values)} \n ");

            Console.WriteLine("=======================================");

            #endregion

            #region Exercise 4: Unique Email Validator

            //Question-1
            HashSet<string> Emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            //Question-2
            Emails.Add("ahmed@test.com");
            Emails.Add("AHMED@test.com");
            Emails.Add("sara@test.com");
            Emails.Add("Sara@Test.Com");
            //Question-3
            Console.WriteLine($"  actually stored? Email Count : {Emails.Count}");
            //Question-4
            HashSet<int> SetA = [1, 2, 3, 4, 5];
            HashSet<int> SetB = [4, 5, 6, 7, 8];
            //Question-5
            SetA.UnionWith(SetB);
            Console.WriteLine($" SetA UnionWith SetB: {string.Join(",", SetA)}");
            SetA.IntersectWith(SetB);
            Console.WriteLine($"SetA IntersectWith SetB:  {string.Join(",", SetA)}");
            SetA.ExceptWith(SetB);
            Console.WriteLine($" SetA ExceptWith SetB {string.Join(",", SetA)}");
            //Question-6
            HashSet<int> Set = [1, 2];
            Console.WriteLine(Set.IsSubsetOf(SetA));
            Console.WriteLine("=======================================");
            #endregion

            #region Exercise 5: Print Queue Simulator


            Queue<string> Simulate = new();
            Simulate.Enqueue("Report.pdf");
            Simulate.Enqueue("Invoice.pdf");
            Simulate.Enqueue("Letter.docx");
            Simulate.Enqueue("Resume.pdf");
            Simulate.Enqueue("Photo.jpg");
            //Quetion-1

           
            Console.WriteLine(Simulate.Count);
            for (int i = 1; i < 5; i++)
            { Console.WriteLine($" Print:{ Simulate.Dequeue()}"); }
            //Quetion-2
            Console.WriteLine(Simulate.TryPeek(out string peek));
            Console.WriteLine($"Peeked Value {peek}");
            //Quetion-4
            Simulate.TryDequeue(out string dequeue);
            Console.WriteLine($"try Dequeue result {dequeue}");
            Console.WriteLine("==============================");
            #endregion


            #region Exercise 6: Browser History (Undo)
            Stack<string> browserhistory = new();
            //Quetion-1
            browserhistory.Push("google.com");
            browserhistory.Push("github.com");
            browserhistory.Push("stackoverflow.com");
            browserhistory.Push("youtube.com");
            browserhistory.Push("claude.ai");
            //Quetion-2
            Console.WriteLine($"Peek:{browserhistory.Peek()}");
            //Quetion-3
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Leaving: {browserhistory.Pop()}");
            }
            //Quetion-4
            Console.WriteLine($"Current Page: {browserhistory.Peek()}");
            // Quetion - 4
            if (browserhistory.TryPop(out string page))
            {
                Console.WriteLine($"Removed: {page}");
            }
            else { Console.WriteLine("Stack is Empty"); }
            #endregion
        }
    }
}
