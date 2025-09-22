namespace Homework6
{
    internal class Program
    {
        static void Main(string[] args)
        {


            //// შეიყვანეთ მასივის ზომა///


            //Console.Write("Enter the length of the array: ");
            //int n = int.Parse(Console.ReadLine());

            //int[] arr = new int[n];

            //Console.WriteLine("Enter the elements of the array: ");

            //// მასივის ელემენტების შეყვანა
            //for (int i = 0; i < n; i++)
            //{
            //    arr[i] = int.Parse(Console.ReadLine());
            //}

            //// ლუწი და კენტი რიცხვების ცალკე შენახვა
            //int[] even = new int[n];
            //int[] odd = new int[n];
            //int evenCount = 0, oddCount = 0;

            //foreach (int num in arr)
            //{
            //    if (num % 2 == 0)
            //    {
            //        even[evenCount++] = num;
            //    }
            //    else
            //    {
            //        odd[oddCount++] = num;
            //    }
            //}

            //// შედეგის გამოტანა
            //Console.Write("Arr#1 (Odd numbers): ");
            //for (int i = 0; i < evenCount; i++)
            //{
            //    Console.Write(even[i] + " ");
            //}

            //Console.WriteLine();

            //Console.Write("Arr#2 (Even numbers): ");
            //for (int i = 0; i < oddCount; i++)
            //{
            //    Console.Write(odd[i] + " ");
            //}

            //Console.WriteLine();


            #region Dictionary

            //    2 - Homework



            //    // Dictionary -> Key: name, Value: mobile number
            //    Dictionary<string, int> contacts = new Dictionary<string, int>()
            //{
            //    { "Archili", 555289896 },
            //    { "Beka", 557154387 },
            //    { "Dato", 571543901},
            //    { "Lika", 555256575},
            //    { "Salome", 598252526 }

            //};

            //    Console.WriteLine("Existing contacts:");
            //    foreach (var c in contacts)
            //    {
            //        Console.WriteLine($"{c.Key} : {c.Value}");
            //    }

            //    Console.Write("\nEnter the contact name for the update: ");
            //    string name = Console.ReadLine();

            //    if (contacts.ContainsKey(name))
            //    {
            //        Console.Write("Enter new mobile number: ");
            //        int newNumber = int.Parse(Console.ReadLine());

            //        // განახლება
            //        contacts[name] = newNumber;

            //        Console.WriteLine("Contact successfully updated!");
            //    }
            //    else
            //    {
            //        Console.WriteLine("No such contact exists!");
            //    }

            //    Console.WriteLine("\nUpdated contacts:");
            //    foreach (var c in contacts)
            //    {
            //        Console.WriteLine($"{c.Key} : {c.Value}");
            //    }

            #endregion Dictionary






            #region LINQ


            //3-homework




            //Console.Write("Enter the length of the array: ");
            //int n = int.Parse(Console.ReadLine());

            //int[] arr = new int[n];

            //Console.WriteLine("Enter the elements, pressing Enter after each one:");
            //for (int i = 0; i < n; i++)
            //    arr[i] = int.Parse(Console.ReadLine());

            //// Method syntax LINQ – ჯგუფირება, რაოდენობა და ჯამი
            //arr.GroupBy(x => x)
            //   .OrderBy(g => g.Key)
            //   .ToList()
            //   .ForEach(g => Console.WriteLine($"{g.Key} appears {g.Count()} times sum {g.Sum()}"));



            //4-homework


            //რამდენი top მნიშვნელობის რიცხვი გვინდა

            //Console.Write("Enter 'n' (number of top numbers): ");
            //int numberOfNumber = int.Parse(Console.ReadLine());

            //// რამდენი ელემენტი იქნება ლისტში
            //Console.Write("Enter the number of elements: ");
            //int numberOfElements = int.Parse(Console.ReadLine());

            //List<int> numbers = new List<int>();

            //// ელემენტების ჩაწერა
            //for (int i = 0; i < numberOfElements; i++)
            //{
            //    Console.Write($"Element {i + 1}: ");
            //    numbers.Add(int.Parse(Console.ReadLine()));
            //}

            //// LINQ – კლებადობით დახარისხება და ტოპ n ელემენტის არჩევა
            //numbers.OrderByDescending(x => x)
            //       .Take(numberOfNumber)
            //       .ToList()
            //       .ForEach(x => Console.Write(x + " "));



            #endregion LINQ



        }
    }



}
    

