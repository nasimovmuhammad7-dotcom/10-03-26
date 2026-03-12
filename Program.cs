// Home Task
// Task 2
// char CheckGrade(int grade)
// {
//     if (grade >= 90 && grade <= 100)
//     {
//         return 'A';
//     }
//     else if (grade >= 80 && grade < 90)
//     {
//         return 'B';
//     }
//     else if (grade >= 70 && grade < 80)
//     {
//         return 'C';
//     }
//     else if (grade >= 60 && grade < 70)
//     {
//         return 'D';
//     }
//     else 
//     {
//         return 'F';
//     }
// }
// int grade = Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(CheckGrade( grade));

// Task 3
// int n = Convert.ToInt32(Console.ReadLine());
// int neg = 0, pos = 0, zero = 0, even = 0, odd = 0;

// for (int i=0; i<n; i++)
// {
//     int num = Convert.ToInt32(Console.ReadLine());
//     if (num < 0)
//     {
//         neg ++;
//     }
//     if (num > 0)
//     {
//         pos ++;
//     }
//     if (num == 0)
//     {
//         zero ++;
//     }
//     if (num % 2 == 0)
//     {
//         even ++;
//     }
//     if (num % 2 != 0)
//     {
//         odd ++;
//     }
    
// }
// Console.WriteLine("Negative = " + neg);
// Console.WriteLine("Positive = " + pos);
// Console.WriteLine("Zeros = " + zero);
// Console.WriteLine("Even = " + even);
// Console.WriteLine("Odd = " + odd);

// Task 4
// int n = int.Parse(Console.ReadLine());
// string[] s = Console.ReadLine().Split();

//     for (int i = 0; i < n; i = i + 2)
//     {
//         Console.WriteLine(s[i] + " ");
//     }

// Task 7
Console.Write("From = ");
int x = int.Parse(Console.ReadLine());

Console.Write("To = ");
int y = int.Parse(Console.ReadLine());
    for (int i = x; i <= y; i++)
    {
        for (int j = 1; j <= 10; j++)
        {
            Console.WriteLine(i + "x" + j + "= " + (i * j));
        }
    }