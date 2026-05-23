Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Random rnd = new Random();
List<int> numbers = new List<int>();
Console.Write("Введіть N: ");
int N = Convert.ToInt32(Console.ReadLine());
// Формування колекції
for (int i = 0; i < N; i++)     {numbers.Add(rnd.Next(-5, 6));}
Console.WriteLine("Початкова колекція:");
foreach (int item in numbers)   {Console.Write(item + " ");}
// Пошук максимального елемента
int max = numbers.Max();
// Видалення всіх максимальних елементів
numbers.RemoveAll(x => x == max);
Console.WriteLine("\nКолекція після видалення максимальних елементів:");
foreach (int item in numbers)   {Console.Write(item + " ");}
Console.ReadKey();
