// int[] nums = new int[10];
// Random rand = new Random();
// int summa = 0;
// for (int i = 0; i < nums.Length; i++)
// {
//     nums[i] = rand.Next (1,100);
// }
// for (int i = 0; i < nums.Length; i++)
// {
//     summa += nums[i];
//     Console.WriteLine(nums[i]);
// }

// Console.WriteLine("Сумма элементов:" + summa);
// int[] nums = new int[8];


// for (int i = 0; i < nums.Length; i++)
// {
//     nums[i] = int.Parse(Console.ReadLine());
// }
// int minim = nums[0];
// int maxim = nums[0];
// for (int i = 0; i < nums.Length; i++)
// {
//     if (nums[i] < minim)
//     {
//         minim = nums[i];
//     }
// }
// for (int i = 0; i < nums.Length; i++)
// {
//     if (nums[i] > maxim)
//     {
//         maxim = nums[i];
//     }
// }
// Console.WriteLine("Минимальное число: " + minim);
// Console.WriteLine("Максимальное число:" + maxim);
// int[] nums = new int[15];
// Random rand = new Random();
// int ev = 0;
// for (int i = 0; i < nums.Length; i++)
// {
//     nums[i] = rand.Next(0, 50);
//     }
// for (int i = 0; i < nums.Length; i++)
// {
//     Console.Write(nums[i] + ",");
// }
// for (int i = 0; i < nums.Length; i++)
// {

//     if (nums[i] % 2 == 0)
//     {
//         ev++;
//     }

// }
// Console.WriteLine("Количество четных чисел:" + " " + ev);

// int mas = int.Parse(Console.ReadLine());
// int nb = int.Parse(Console.ReadLine());
// int[,] nums = new int[mas, nb];
// Random gv = new Random();
// for (int i = 0; i < mas; i++)
// {
//     for (int j = 0; j < nb; j++)
//     {
//         nums[i ,j ] = gv.Next(0, 20);
//     }
// }
// for (int i = 0; i < mas; i++)
// {
//     for (int j = 0; j < nb; j++)
//     {
//         Console.Write(nums[i, j] + " ");
//     }
//     Console.WriteLine();
// }

//     int maj = int.Parse(Console.ReadLine());
// int ln = int.Parse(Console.ReadLine());
// int[,] nums = new int[maj, ln];
// for (int i = 0; i < maj; i++)
// {
//     for (int j = 0; j < ln; j++)
//     {
//         nums[i, j] = (i + j) * 5;
//     }
// }
// for (int i = 0; i < maj; i++)
// {
//     for (int j = 0; j < ln; j++)
//     {
//         Console.Write(nums[i, j] + " ");
//     }
//     Console.WriteLine();
// int[ , ] nums = new int [5,10];
// for (int i = 0; i < 5; i++)
// {
//     for (int j = 0; j < 10; j++)
//     {
//         nums[i , j] = i * j;
//     }
// }
// for (int i = 0; i < 5; i++)
// {
//     for (int j = 0; j < 10; j++)
//     {
//         Console.Write(nums[i, j] + " ");
//     }
//     Console.WriteLine();
// }
// Random rand = new Random();
// int n = 3;
// int[,] nums = new int[n,n];
// for (int i = 0; i < n; i++)
// {
//     for (int j = 0; j < n; j++)
//     {
//         nums[i, j] = rand.Next(0, 50);
//     }

// }
// nums[0, 0] = 1;
// nums[1, 1] = 1;
// nums[2, 2] = 1;
// for (int i = 0; i < n; i++)
// {
//     for (int j = 0; j < n; j++)
//     {
//         Console.Write(nums[i, j]+ " ");
//     }
//     Console.WriteLine();
// }
using System.Collections;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.IO.Pipelines;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;

// Random rand = new Random();
// int count = 0;
// while (count < 50)
// {


//     string[] item = new string[] { "камень", "ножницы", "бумага", "колодец" };
//     int things = rand.Next(item.Length);
//     string thing = item[things];
//     Console.WriteLine("1. Камень; 2. Ножницы; 3. Бумага; 4. Колодец");
//     int ran = int.Parse(Console.ReadLine());
//     switch (ran)
//     {
//         case 1:
//             Console.WriteLine("Камень " + thing);
//             if (thing == "камень")
//             {
//                 Console.WriteLine("Ничья");
//             }
//             else if (thing == "ножницы")
//             {
//                 Console.WriteLine("Вы победили!");
//             }
//             else if (thing == "колодец")
//             {
//                 Console.WriteLine("Компьютер выиграл");

//             }
//             else if (thing == "бумага")
//             {
//                 Console.WriteLine("Компьютер выиграл");
//             }
//             break;
//         case 2:
//             Console.WriteLine("Ножницы " + thing);
//             if (thing == "ножницы")
//             {
//                 Console.WriteLine("Ничья");
//             }
//             else if (thing == "камень")
//             {
//                 Console.WriteLine("Компьютер выиграл");

//             }
//             else if (thing == "бумага")
//             {
//                 Console.WriteLine("Вы победили!");

//             }
//             else if (thing == "колодец")
//             {
//                 Console.WriteLine("Компьютер выиграл");
//             }
//             break;
//         case 3:
//             Console.WriteLine("Бумага " + thing);
//             if (thing == "бумага")
//             {
//                 Console.WriteLine("Ничья");
//             }
//             else if (thing == "камень")
//             {
//                 Console.WriteLine("Вы выиграли!");

//             }
//             else if (thing == "ножницы")
//             {
//                 Console.WriteLine("Компьютер выиграл");

//             }
//             else if (thing == "колодец")
//             {
//                 Console.WriteLine("Вы выиграли!");
//             }
//             break;
//         case 4:
//             Console.WriteLine("колодец " + thing);
//             if (thing == "колодец")
//             {
//                 Console.WriteLine("Ничья");
//             }
//             else if (thing == "камень")
//             {
//                 Console.WriteLine("Вы выиграли!");
//             }
//             else if (thing == "ножницы")
//             {
//                 Console.WriteLine("Вы выиграли!");
//             }
//             else if (thing == "бумага")
//             {
//                 Console.WriteLine("Компьютер выиграл");

//             }
//             break;
//     }
//     count++;
// }
// string abv = Console.ReadLine();
// Console.WriteLine(abv.Length);
// for (int i = abv.Length - 1; i >= 0; i--)
// {
//     Console.Write(abv[i]);
// }
// string str = Console.ReadLine();
// int left = 0;
// int right = str.Length - 1;
// bool ispalindrome = true;
// while (left != right)
// {
//     if (str[left] == str[right])
//     {
//         left++;
//         right--;
//     }
//     else
//     {
//         ispalindrome = false;
//         Console.WriteLine("Это слово не является палиндромом");
//     }
//     break;
// }
// if (ispalindrome)
// {
//     ispalindrome = true;
//     Console.WriteLine("Это слово является палиндромом");
// }
// string words = Console.ReadLine();
// int count = words.Split(' ').Length;
// Console.WriteLine(count);
// int[] nums = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
// string str = String.Join(" ", nums);
// Console.WriteLine(str);
// string text1 = Console.ReadLine();
// string text2 = Console.ReadLine();
// if (text1.Contains(text2))
// {
//     text1 = text1.Replace(text2, "");
// }
// Console.WriteLine(text1);
// string str = Console.ReadLine();
// if (str.Contains(" "))
// {
//     int count = str.Length;
//     count = count / 2;
//     str = str.Remove(count);
// }
// Console.WriteLine(str);
// string text1 = Console.ReadLine();
// string text2 = Console.ReadLine();
// if (String.Compare(text1, text2) == 0)
// {
//     Console.WriteLine("Строки одинаковые");
// }
// else
// {
//     Console.WriteLine("Строки не одинаковые");
// }
// string str = Console.ReadLine();
// string syt = Console.ReadLine();
// Console.WriteLine(String.Concat(str," ",  syt));
// string str1 = Console.ReadLine();
// string syt2 = Console.ReadLine();
// int num = int.Parse(Console.ReadLine());
// Console.WriteLine(str1.Insert(num, syt2));
// string text1 = Console.ReadLine();
// string text2 = Console.ReadLine();
// string original = text1.Insert(0, text2);
// Console.WriteLine(original);
// string text1 = Console.ReadLine();
// string text2 = Console.ReadLine();
// string original = text2.Insert(0, text1);
// Console.WriteLine(original);
// string text1 = Console.ReadLine();
// string text2 = Console.ReadLine();
// string text3 = Console.ReadLine();
// Console.WriteLine(String.Join(" ", text1, text2, text3));
// string smth = "";
// string[] strings = new string[10];
// for (int i = 0; i < strings.Length; i++)
// {
//     Console.Write("Введите числа");
//     smth = Console.ReadLine();
//     strings[i] = smth;
// }
// Console.WriteLine(String.Join(", ", strings));
// string[] smth = { "h", "i" };
// Console.WriteLine(String.Join("" , smth));
// string smth = Console.ReadLine();
// int num1 = int.Parse(Console.ReadLine());
// int num2 = int.Parse(Console.ReadLine());
// Console.WriteLine(smth.Remove(num1, num2));
// string smth = Console.ReadLine();
// Console.WriteLine(smth.Remove(smth.Length - 1, 1));
// string text1 = Console.ReadLine();
// int num = int.Parse(Console.ReadLine());
// Console.WriteLine(text1.Remove(text1.Length -num, num));
// string smth1 = Console.ReadLine();
// string smth2 = Console.ReadLine();
// string smth3 = Console.ReadLine();
// string spaw = smth1.Replace(smth2, smth3);
// Console.WriteLine(spaw);
// string str = Console.ReadLine();
// string text1 = Regex.Replace(str, @"\d", "?");
// Console.WriteLine(text1);
// string textone = Console.ReadLine();
// char start = Console.ReadLine()[0];
// char end = Console.ReadLine()[0];
// for (int i = start; i <= end; i++)
// {
//     char c = (char)i;
//     textone = textone.Replace(c, ' ');
// }
// Console.WriteLine(textone);
// string tex1 = Console.ReadLine();
// string[] texts = tex1.Split(' ');
// foreach (string word in texts)
// {
//     Console.WriteLine(word);
// }
// string input = Console.ReadLine();
// string[] str = input.Split(" ");
// foreach (string word in str)
// {
//     Console.WriteLine(word);
// }
// string input = "Hello\nworld!\nHow\nare\nyou\ntoday?";
// string[] str = input.Split("\n");
// foreach (string word in str)
// {
//     Console.WriteLine(word);
// }
// string tex1 = Console.ReadLine();
// int i = int.Parse(Console.ReadLine());
// string text2 = tex1.Substring(i);
// Console.WriteLine(text2);
// string tex1 = Console.ReadLine();
// int i = int.Parse(Console.ReadLine());
// int num = int.Parse(Console.ReadLine());
// string text2 = tex1.Substring(i, num + i);
// Console.WriteLine(text2);
// string str = Console.ReadLine();
// int nums = 0;
// for (int i = 0; i < str.Length; i++)
// {
//     if (str[i] == ' ')
//     {
//         nums = i;
//     }
// }
// string text1 = str.Substring(nums);
// Console.WriteLine(text1);
// string text1 = Console.ReadLine();
// string smth = Console.ReadLine();
// int nums = 0;
// for (int i = 0; i < text1.Length; i++)
// {
//     if (text1[i] == ' ')
//     {
//         nums = i;
//     }
// }
// string input = text1.Substring(0, nums);
// if (input == smth)
// {
//     Console.WriteLine("Строка начинается с " + smth);
// }
// else
// {
//     Console.WriteLine("Строка не начинается с " + smth);
// }
// string textone = Console.ReadLine();
// Console.WriteLine(textone.ToUpper());

// string textone = Console.ReadLine();
// Console.WriteLine(textone.ToLower());

// string textn1 = Console.ReadLine();
// if (textn1 == textn1.ToUpper())
// {
//     Console.WriteLine("Строка состоит из заглавных символов");
// }
// else
// {
//     Console.WriteLine("Строка не состоит только из заглавных символов");
// }

// string text1 = Console.ReadLine();
// string text2 = text1.Substring(0, 1);
// string n1 = text1.Substring(1);
// Console.WriteLine(text2.ToUpper() + n1.ToLower());

// string text1 = Console.ReadLine();
// string text2 = Console.ReadLine();
// string result = text2.Replace(text1, text1.ToUpper());
// Console.WriteLine(result);

// string firsttext = Console.ReadLine();
// string[] t1 = firsttext.Split(' ');
// string gl = "aeiou";
// for (int i = 0; i < t1.Length; i++)
// {
//     if (t1[i].Length > 0) 
//     {
//         char firstLetter = char.ToLower(t1[i][0]);  
//         if (gl.Contains(firstLetter.ToString())) 
//         {
//             t1[i] = char.ToUpper(t1[i][0]) + t1[i].Substring(1); 
//         }
//     }
// }
// string outline = String.Join(" ", t1);
// Console.WriteLine(outline);

// string text1 = Console.ReadLine();
// string[] gy1 = text1.Split(' ');
// for (int i = 0; i < gy1.Length; i++)
// {
//     if (int.TryParse(gy1[i], out int num))
//     {
//         gy1[i] = (num * num).ToString();
//     }
// }
// string outline = string.Join(' ', gy1);
// Console.WriteLine(outline);

// string first = Console.ReadLine();
// string second = Console.ReadLine();
// first = first.ToLower().Replace(" ", "");
// second = second.ToLower().Replace(" ", "");
// string result = "";
// foreach (char c in first)
// {
//     if (!second.Contains(c))
//     {
//         result += c;
//     }
// }
//  Console.WriteLine(result);

// string first = Console.ReadLine();
// string[] ella = first.Split(' ');
// string stuff = "";
// for (int i = 0; i < ella.Length; i++)
// {
//     if (ella[i].Length > 0 && char.ToLower(ella[i][0]) == char.ToLower(ella[i][ella[i].Length - 1]))
//     {
//         stuff += ella[i] + " ";
//     }
// }
// Console.WriteLine(stuff);
// Console.WriteLine("Введите команду");
// string s = Console.ReadLine().ToLower();
// string[] sarr = s.Split(' ');
// int summ = 0;
// int maxnum = 0;
// int minnum = +100000000;
// switch (sarr[0])
// {
//     case "sum":
//         for (int i = 1; i < sarr.Length; i++)
//         {
//             summ += Convert.ToInt32(sarr[i]);
//         }
//         Console.WriteLine($"Сумма ваших чисел равна = {summ}");
//         break;
//     case "max":
//         {
//             for (int i = 1; i < sarr.Length; i++)
//             {
//                 if (Convert.ToInt32(sarr[i]) > maxnum)
//                 {
//                     maxnum = Convert.ToInt32(sarr[i]);
//                 }
//             }
//             Console.WriteLine($"Максимальное число: {maxnum}");
//             break;
//         }
//     case "min":
//         {
//             for (int i = 1; i < sarr.Length; i++)
//             {
//                 if (Convert.ToInt32(sarr[0]) < minnum)
//                 {
//                     minnum = Convert.ToInt32(sarr[i]);
//                 }
//             }
//             Console.WriteLine($"Минимальное число: {minnum}");
//             break;
//         }
//     case "forprint":
//         {
//             for (int i = Convert.ToInt32(sarr[1]); i < Convert.ToInt32(sarr[2]); i++)
//             {
//                 Console.WriteLine(i + ", ");
//             }
//         }
//         break;
// }
// string text1 = Console.ReadLine().ToLower();
// string smth = Console.ReadLine().ToLower();
// int index = text1.IndexOf(smth);
// Console.WriteLine(text1);
// for (int i = 0; i < index; i++)
// {
//     Console.Write(" ");
// }
// Console.Write("^");
// void SayHello()
// {
//     Console.WriteLine("Hello");
// }
// void SayGoodbye()
// {
//     Console.WriteLine("GoodBye");
// }
// int Square()
// {
//     int a = Convert.ToInt32(Console.ReadLine());
//     int result = a * a;
//     return result;
// }
// int number = Square();
// Console.WriteLine(number);
// int number2 = Square();
// Console.WriteLine(number2);
// int Area()
// {
//     int a = Convert.ToInt32(Console.ReadLine());
//     int b = Convert.ToInt32(Console.ReadLine());
//     int c = a * b;
//     return c;
// }
// int result = Area();
// Console.WriteLine("Площадь прямоугольника:" + result);
// int CountWords()
// {
//     string stuff = Console.ReadLine();
//     string[] smth = stuff.Split(" ");
//     return smth.Length;

// }
// int nums = CountWords();
// Console.WriteLine(nums);
// bool isFind()
// {
//     string smth1 = Console.ReadLine();
//     string s2 = Console.ReadLine();
//     bool sd3 = smth1.Contains(s2);
//     return sd3;
// }
// bool stuff2 = isFind();
// if (stuff2 == true)
// {
//     Console.WriteLine("найдено");
// }
// else
// {
//     Console.WriteLine("не найдено");
// }
// static void Sum(int x, int y)
// {
//     Console.WriteLine(x + y);
// }
// Sum(1, 2);
// Sum(5, 9);
// void SayHello2()
// {
//     Console.WriteLine("Введите ваше имя...");
//     string name = Console.ReadLine();
//     Console.WriteLine($"Привет, {name}!");
// }
// SayHello2();
// int Sum2nums()
// {
//     Console.WriteLine("Введите первое число...");
//     int a = Convert.ToInt32(Console.ReadLine());
//     Console.WriteLine("Введите второе число:");
//     int b = Convert.ToInt32(Console.ReadLine());
//     int result = a + b;
//     Console.WriteLine($"{a} + {b} = {result}");
//     return result;
// }
// int result = Sum2nums();
// Console.WriteLine(result);
// bool Stuffscaner()
// {
//     Console.WriteLine("Введите строку...");
//     string text1 = Console.ReadLine();
//     Console.WriteLine("Введите букву для поиска...");
//     string scan = Console.ReadLine();
//     int index = text1.IndexOf(scan);
//     return index!= -1;
// }
// bool mmt = Stuffscaner();
//  if (mmt == true)
// {
//     Console.WriteLine($"Этот символ есть в данной строке.");
// }
// else
// {
//     Console.WriteLine("Этого символа нет в данной строке.");
// }
// static bool isAdult()
// {
//     Console.WriteLine("Введите ваш возраст");
//     int a = Convert.ToInt32(Console.ReadLine());
//     return a >= 18;
// }
// bool check = isAdult();
// if (check)
// {
//     Console.WriteLine("Вы можете иметь водительские права");
// }
// else
// {
//     Console.WriteLine("Вы не можете иметь водительские права, так как вам нет 18");
// }
// static string MaxWord()
// {

//     Console.WriteLine("Сколько слов будет содержать строка?");
//     int num = int.Parse(Console.ReadLine());
//     string[] smth = new string[num];
//     for (int i = 0; i < smth.Length; i++)
//     {
//         Console.WriteLine("Введите слово для поиска максимального слова");
//         smth[i] = Console.ReadLine();
//     }
//     string max = smth[0];
//     for (int i = 0; i < smth.Length; i++)
//     {
//         if (max.Length < smth[i].Length)
//         {
//             max = smth[i];
//         }
//     }
//     Console.WriteLine($"Слово с максимальной длинной: ");
//     return max;
// }
// string stuff = MaxWord();
// Console.WriteLine(stuff);
// Console.WriteLine("Вычислить площадь или периметр? Введите i или s");
// string sor = Console.ReadLine();
// Console.WriteLine("Какое будет значение радиуса?");
// int a = int.Parse(Console.ReadLine());
// PeriMetr(a); 
// static double PeriMetr(int a)
// {
//     double b = 2 * (3.14) * a;
//     return b;
// }
// Area(a);
// static double Area(int a)
// {
//     double area = (3.14) * (a * a);
//     return area;
// }
// if (sor == "i")
// {
//     Console.WriteLine(PeriMetr(a));
// }
// else if (sor == "s")
// {
//     Console.WriteLine(Area(a));

// }
// else
// {
//     Console.WriteLine("Введен неправильный символ!");
// }
// static double Prosent(double sum)
// {
//     if (sum < 100)
//     {
//         return 5;
//     }
//     else if (sum < 200)
//     {
//         return 7;
//     }
//     return 10;  
// }
// static double Bank(double amount, int age)
// {
//     double smth = Prosent(amount);
//     for (int i = 0; i < age; i++)
//     {
//         amount += amount * smth / 100;
//     }
//     return amount;
// }
// Console.WriteLine("Введите сумму и количество лет");
// double sum = Convert.ToDouble(Console.ReadLine());
// int age = int.Parse(Console.ReadLine());
// Console.WriteLine(Bank(sum, age));
// char[,] stuff = new char[3, 3];
// bool isgame = true;
// bool yourTurn = true;
// string result = "";
// int row = -1;
// int column = -1;
// Random ran = new Random();
// static string CreateField()
// {
//     string field = "";
//     int c = 0;
//     foreach (char symb in field)
//     {
//         field += "|" + symb;
//         c++;
//         if (c == 3)
//         {
//             field += "\n";
//             c = 0;
//         }
//     }
//     return field;
// }
// for (int j = 0; j < 3; j++)
// {
//     for (int i = 0; i < 3; i++)
//     {
//         stuff[i, j] = '_';
//     }
// }
// static bool  WinCheck(char symb)
// {
//     string field2 = "";
//     int c = 0;
//     for (int i = 0; i < 3; i++)
//     {
//         for (int j = 0; j < 3; j++)
//         {
//             if (field2[i, j] == symb)
//                 c++;
//             else
//                 break;
//             if (c == 3)
//             {
//                 isgame = false;
//                 return true;
//             }
//         }
//     }
//         for (int i = 0; i < 3; i++)
//         {
//             for (int j = 0; j < 3; j++)
//             {
//                 if (field2[i, j] == symb)
//                     c++;
//                 else
//                     break;
//                 if (c == 3)
//                 {
//                     isgame = false;
//                     return true;
//                 }
//             }
//         }
//     c = 0;
// }
// Console.WriteLine("Игра началась!\n\n" + CreateField());
// while (isgame)
// {
//     if (yourTurn)
//     {
//         Console.WriteLine("Ваш ход");
//         while (stuff[row, column] != '_' || row > 2 || row < 0 || column > 2 || column < 0)
//         {
//             Console.WriteLine("Введи номер строки:");
//             row = Convert.ToInt32(Console.ReadLine()) - 1;

//             Console.WriteLine("Введи номер строки:");
//             column = Convert.ToInt32(Console.ReadLine()) - 1;
//         }
//         stuff[row, column] = 'X';
//         yourTurn = false;
//     }
//     else
//     {
//         Console.WriteLine("Ход компьютера");
//         while (stuff[row, column] != '_')
//         {
//             row = ran.Next(3);
//             column = ran.Next(3);
//         }
//         stuff[row, column] = 'O';
//         yourTurn = true;
//     }
//     Console.WriteLine(CreateField());
//     if (WinCheck('X'))
//     {
//         result = "Крестики победили!";
//     }
//     else if (WinCheck('O'))
//     {
//         result = "Нолики победили!";
//     }
//     else if (DrawCheck())
//     {
//         result = "Ничья";
//     }
// }
// Console.WriteLine("Игра окончена, " + result);
// Console.ReadKey();

// static bool DrawCheck()
// {
//     string field3 = "";
//     foreach (char symb in field3)
//     {
//         if (symb == '_')
//         {
//             return false;
//         }
//     }
//     isgame = false;
//     return true;
// }
// if (WinCheck('X'))
//     result = "крестики победили!";
// else if (WinCheck('0'))
//     result = "нолики победили!";
// else if (DrawCheck())
//     result = "ничья!";
// using System;

// class Program
// {
//     static char[,] stuff = new char[3, 3];
//     static bool isgame = true;
//     static bool yourTurn = true;
//     static string result = "";
//     static int row = -1;
//     static int column = -1;
//     static Random ran = new Random();

//     static void Main()
//     {
//         for (int j = 0; j < 3; j++)
//         {
//             for (int i = 0; i < 3; i++)
//             {
//                 stuff[i, j] = '_';
//             }
//         }

//         Console.WriteLine("Игра началась!\n\n" + CreateField());

//         while (isgame)
//         {
//             if (yourTurn)
//             {
//                 Console.WriteLine("Ваш ход");
//                 while (row < 0 || row > 2 || column < 0 || column > 2 || stuff[row, column] != '_')
//                 {
//                     Console.WriteLine("Введи номер строки:");
//                     row = Convert.ToInt32(Console.ReadLine()) - 1;
//                     Console.WriteLine("Введи номер столбца:");
//                     column = Convert.ToInt32(Console.ReadLine()) - 1;
//                 }
//                 stuff[row, column] = 'X';
//                 yourTurn = false;
//             }
//             else
//             {
//                 Console.WriteLine("Ход компьютера");
//                 do
//                 {
//                     row = ran.Next(3);
//                     column = ran.Next(3);
//                 } while (stuff[row, column] != '_');
//                 stuff[row, column] = 'O';
//                 yourTurn = true;
//             }

//             Console.WriteLine(CreateField());

//             if (WinCheck('X'))
//             {
//                 result = "Крестики победили!";
//                 isgame = false;
//             }
//             else if (WinCheck('O'))
//             {
//                 result = "Нолики победили!";
//                 isgame = false;
//             }
//             else if (DrawCheck())
//             {
//                 result = "Ничья";
//                 isgame = false;
//             }
//         }

//         Console.WriteLine("Игра окончена, " + result);
//         Console.ReadKey();
//     }

//     static string CreateField()
//     {
//         string field = "";
//         for (int i = 0; i < 3; i++)
//         {
//             for (int j = 0; j < 3; j++)
//             {
//                 field += "|" + stuff[j, i];
//             }
//             field += "|\n";
//         }
//         return field;
//     }

//     static bool WinCheck(char symb)
//     {
//         for (int i = 0; i < 3; i++)
//         {
//             if (stuff[i,0] == symb && stuff[i,1] == symb && stuff[i,2] == symb) return true;
//             if (stuff[0,i] == symb && stuff[1,i] == symb && stuff[2,i] == symb) return true;
//         }
//         if (stuff[0,0] == symb && stuff[1,1] == symb && stuff[2,2] == symb) return true;
//         if (stuff[0,2] == symb && stuff[1,1] == symb && stuff[2,0] == symb) return true;
//         return false;
//     }

//     static bool DrawCheck()
//     {
//         for (int i = 0; i < 3; i++)
//         {
//             for (int j = 0; j < 3; j++)
//             {
//                 if (stuff[i,j] == '_') return false;
//             }
//         }
//         return true;
//     }
// }

// class Student
// {
//     private string name = "Ilya";
//     private int age;
//     public string Name
//     {
//         get
//         {
//             return name;
//         }
//         set
//         {
//             name = value;
//         }

//     }
//     public int Age
//     {
//         get
//         {
//             return age;
//         }
//         set
//         {
//             if (value >= 0)
//             {
//                 age = value;
//             }
//         }

//     }
// }
//     class Programm
//     {
//         static void Main()
//         {
//             Student student1 = new Student();
//             student1.Name = "Max";
//         Console.WriteLine(student1.Name);
//         student1.Age = -20;
//         int x = student1.Age;
//         Console.WriteLine(x);

//         }
//     }
