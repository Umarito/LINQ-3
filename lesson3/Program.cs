//Task 1:
// int[] ints = {1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20};

// var a = ints.Where(a => a/2==0).OrderByDescending(a => a).Select(a => a * 10).ToList();

//Task 2:
// var words = new List<string>
// {
//     "apple", "banana", "pear", "kiwi", "apricot", "plum"
// };
// var a = words.Where(a => a[0] == 'a').OrderBy(a => a.Length);
// foreach (var item in a)
// {
//     System.Console.WriteLine(item);
// }

var s1 = new Student(){Id=1,FullName = "Umar Davlatov",Age = 15,GPA = 4};
var s2 = new Student(){Id=2,FullName = "Umar Mirzoew",Age = 16,GPA = 1};
var s3 = new Student(){Id=3,FullName = "Umed Majidov",Age = 17,GPA = 2};
var s4 = new Student(){Id=4,FullName = "Zulhija",Age = 17,GPA = 3.5};
var s5 = new Student(){Id=5,FullName = "Ustod Shamsiddin",Age = 22,GPA = 4};

var students = new List<Student>(){s1,s2,s3,s4,s5};

//Task 3:
// var a = students.Where(a => a.Age > 18 && a.GPA >= 3.5).OrderByDescending(a => a.GPA);
// foreach (var item in a)
// {
//     System.Console.WriteLine(item.FullName+" - "+item.GPA);
// }

//Task 4:
// var a = students.OrderByDescending(a => a.GPA).First();
// System.Console.WriteLine(a.FullName+" - "+a.GPA);

//Task 5:
// var a = students.Count;
// System.Console.WriteLine("Student's Count: "+a);
// //Task 5.2:
// var b = students.Average(a => a.GPA);
// System.Console.WriteLine("Students average GPA: "+b);
// //Task 5.3:
// var c = students.Min(a => a.GPA);
// System.Console.WriteLine("Students minimum GPA: "+c);
// //Task 5.4:
// var d = students.Max(a => a.GPA);
// System.Console.WriteLine("Students maximum GPA: "+d);

//Task 6:
// var a = students.Where(a => a.Age < 18).Count();
// System.Console.WriteLine(a);
// //Task 6.2:
// var b = students.Where(b => b.Age > 18 && b.Age < 25).Count();
// System.Console.WriteLine(b);
// //Task 6.3:
// var c = students.Where(c => c.Age > 25).Count();
// System.Console.WriteLine(c);

//Task 7:
// var citiesA = new[] { "Dushanbe", "Khujand", "Bokhtar" };
// var citiesB = new[] { "Khujand", "Istaravshan", "Dushanbe" };
// var a = citiesA.Except(citiesB);
// foreach (var item in a)
// {
//     System.Console.WriteLine(item);
// }
// var d = citiesB.Except(citiesA);
// foreach (var item in d)
// {
//     System.Console.WriteLine(item);
// }
//Task 7.2:
// var b = citiesA.Intersect(citiesB);
// foreach (var item in b)
// {
//     System.Console.WriteLine(item);
// }
//Task 7.3:
// var c = citiesA.Except(citiesB);
// foreach (var item in c)
// {
//     System.Console.WriteLine(item);
// }

//Task 8:
// var emails = new List<string>(){"Dushanbe", "Khujand", "Bokhtar", "Dushanbe", "Khujand"};
// var s = emails.GroupBy(e => e).Where(g => g.Count() > 1).Select(g => g.Key);
// foreach (var item in s)
// {
//     System.Console.WriteLine(item);
// }

//Task 9:
// var emails = new List<string>(){"Dushanbe", "Khujand", "Bokhtar", "Dushanbe", "Khujand"};
// var p = from e in emails group e by e into a where a.Count() > 1 select a.Key;
// foreach (var item in p)
// {
//     System.Console.WriteLine(item);
// }
//Task 9.2:
// var emails = new List<string>(){"Dushanbe", "Khujand", "Bokhtar", "Dushanbe", "Khujand"};
// var s = emails.GroupBy(e => e).Where(g => g.Count() > 1).Select(g => g.Key);
// foreach (var item in s)
// {
//     System.Console.WriteLine(item);
// }

//Task 10:
var o1 = new Order(){Id = 1,Amount = 50,IsPaid = true};
var o2 = new Order(){Id = 2,Amount = 150,IsPaid = false};
var o3 = new Order(){Id = 3,Amount = 30,IsPaid = true};
var o4 = new Order(){Id = 4,Amount = 200,IsPaid = true};
var o5 = new Order(){Id = 5,Amount = 70,IsPaid = false};

var orders = new List<Order>(){o1,o2,o3,o4,o5};

// var s = orders.Where(a => a.IsPaid==true).Sum(a => a.Amount);
// System.Console.WriteLine(s);
//Task 10.2:
// var b = orders.Where(a => a.IsPaid==false).Count();
// System.Console.WriteLine(b);
//Task 10.3:
// var s = orders.Where(a => a.IsPaid == true).OrderByDescending(a => a.Amount).Select(a => a.Amount).First();
// System.Console.WriteLine(s);

//Task 11:
// var products = new List<string>(){"apple","banana","soda","chips","yogurt","water"};
// System.Console.WriteLine("Enter what product you were searching for: ");
// string? a = Console.ReadLine();
// var s = products.Where(b => b.Contains(a)).OrderBy(b => b);
// foreach (var item in s)
// {
//     System.Console.WriteLine(item);
// }

//Task 12:
//?????
//Task 12.2:
//metodi kotorie vipolnyayutsa srazu eto agregatnie funkicii takie kak sum(),min(),max() i td a takzhe eto metdoi kotorie vivodyat liw odin rezultat odno slovo odno predlozhenie i td
//Task 12.3:
//metodi kotorie vipolnyayutsa eto metodi kotorim trebuetsa vremya na poisk razdelenie ili soedenenie naprimer where(),select(),join(),orderBY() i td

//Task 13:
// var result = students.Where(s => s.GPA > 3).Select(s => s.FullName).Count();
// System.Console.WriteLine(result);
//etot kod nepravelen potomu wto snachala razrabotchik xochet vivesti vse imena studentov ispolzuya .Select(s => s.FullName), no srazu posle etogo delaet Count() i teper rezultat budet vmesto neskolkix imen liw chislo studentov poetomu etot select uzhe ne nuzhen esli nam nuzheno liw chislo studentov, no esli nuzhni ix imena to zdes uzhe count() budet liwnim

class Order
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public bool IsPaid { get; set; }
}

class Student
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public int Age { get; set; }
    public double GPA { get; set; }
}