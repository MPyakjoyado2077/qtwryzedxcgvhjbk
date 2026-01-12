// task1
//         int a = Convert.ToInt32(Console.ReadLine());
//         int[] arr = new int[a];
//         int min=int.MinValue;
//         int max=int.MaxValue;
//         int neg = 0;
//         int pos = 0;
//         int zer = 0;
//         int sum = 0;
//         int eve = 0;
//         int odd = 0;
//         for (int i = 0; i < a; i++)
//         {
//             arr[i] = Convert.ToInt32(Console.ReadLine());
//             if (arr[i] <= 0)
//             {
//                 neg++;
//             }
//             if (arr[i] > 0)
//             {
//                 pos++;
//             }
//             if (arr[i] == 0)
//             {
//                 zer++;
//             }
//             if (arr[i] % 2 == 0)
//             {
//                 eve++;
//             }
//             if (arr[i] % 2 == 0)
//             {
//                 odd++;
//             }   
//             sum += arr[i];
//             if (arr[i] < max)
//     {
//         max=arr[i];
//     }
//     if (arr[i] > min)
//     {
//         min=arr[i];
//     }
//         }
// Console.WriteLine($"Negative ={neg}");
// Console.WriteLine($"Positive ={pos}");
//  Console.WriteLine($"Zeros ={zer}");
//  Console.WriteLine($"Even ={eve}");
//  Console.WriteLine($"Odd ={odd}");
//  Console.WriteLine($"Sum of Digits ={sum}");
//  System.Console.WriteLine($"Max = {min}");
//  System.Console.WriteLine($"Min = {max}");
// Task2
// int a =Convert.ToInt32(Console.ReadLine());
// char CheckGrade (int a)
// {
//     if (a >= 90)
//     {
//         return 'A';
//     }
//     else if (a>80 && a <= 89)
//     {
//         return 'B';
//     }
//     else if (a>70 && a <= 79)
//     {
//         return 'C';;
//     }
//     else if (a >60 && a <= 69)
//     {
//         return 'D';
//     }
//     else
//     {
//         return 'F';
//     }
// }
// System.Console.WriteLine( CheckGrade(a));
// task3
// int a= Convert.ToInt32(Console.ReadLine());
// int [] arr=new int [a];
// for (int i=0; i<a; i++)
// {
//     arr[i]=Convert.ToInt32(Console.ReadLine());
//     if (i % 2 == 0)
//     {
//         System.Console.WriteLine(arr[i]);
//     }
// }
// task4
// int a=Convert.ToInt32(Console.ReadLine());
// int [] arr=new int [a];
// int cntt=0;
// for (int i=0; i<a; i++)
// {arr[i]=Convert.ToInt32(Console.ReadLine());
//  }
//   for (int j=0; j<a-1; j++)
//     {
//     if (arr[j] < arr[j+1])
//         {
//             cntt++;
//         }
//     } 

//         System.Console.WriteLine(cntt);
// Task5
//  int a=Convert.ToInt32(Console.ReadLine());
//  int [] arr=new int [a];
//  for (int i=0; i<a; i++)
//  {arr[i]=Convert.ToInt32(Console.ReadLine());
//   }
//    for (int j=0; j<a-1; j++)
//      {
//      if (arr[j] == arr[j+1])
//          {
//              System.Console.WriteLine(arr[j]);
//          }
//      } 
// Task6
// using System.Globalization;

// int a =Convert.ToInt32(Console.ReadLine());
// int b=Convert.ToInt32(Console.ReadLine());
// for(int i=a; i<=b; i++)
// {
//     for(int j=1; j<=10; j++)
//     {
//         System.Console.WriteLine($"{i}*{j}={i*j}");
//     }
// }
// Task7
    
//         Console.Write("The first number is: ");
//         int a = Convert.ToInt32(Console.ReadLine());

//         Console.Write("The operation is: ");
//         char operat =  Convert.ToChar(Console.ReadLine());

//         Console.Write("The second number is: ");
//         int b = Convert.ToInt32(Console.ReadLine());

//         int result = 0;

//         switch (operat)
//         {
//             case '+':
//                 result = Sum(a, b);
//                 break;

//             case '-':
//                 result = Subtract(a, b);
//                 break;

//             case '*':
//                 result = Multiplication(a, b);
//                 break;

//             case '/':
//                 result = Division(a, b);
//                 break;

//             default:
//                 Console.WriteLine("Invalid operation");
//                 return;
//         }

//         Console.WriteLine($"{a} {operat} {b} = {result}");
//      int Sum(int a, int b)
//     {
//         return a + b;
//     }

//        int Subtract(int a, int b)
//     {
//         return a - b;
//     }
//      int Multiplication(int a, int b)
//     {
//         return a * b;
//     }

// int Division(int a, int b)
//     {if (b == 0)
//         {Console.WriteLine("Division by zero is not allowed");
//             return 0;}
//         return a / b;}
// task9

//  int a = Convert.ToInt32(Console.ReadLine());
//  int b = Convert.ToInt32(Console.ReadLine());

//  int Power(int a , int b)
//  {
//      if (b == 0)
//      {
//          return 1;
//      }
//      return a * Power(a , b -1);
//  }
//  System.Console.WriteLine(Power(a , b));


//  Task10


 int a = Convert.ToInt32(Console.ReadLine());

  int Fibonacci(int a)
 {
     if (a == 0)
         return 0;
     if (a == 1)
         return 1;
     return Fibonacci(a - 1) + Fibonacci(a - 2);
 }

 for (int i = 0; i < a; i++)
 {
     Console.Write(Fibonacci(i) + " ");
 }