// namespace MyProject
// {
//     public class Math
//     {
//         public double AbsValueDouble { get; set; }
//         public float AbsValueFloat { get; set; }
//         public int AbsValueInt { get; set; }
//         public double PowValue { get; set; }
//         public double SqrtValue { get; set; }

//         public Math(double abs1, float abs2, int abs3, double pow1, double sqrt1)
//         {
//             AbsValueDouble = abs1;
//             AbsValueFloat = abs2;
//             AbsValueInt = abs3;
//             PowValue = pow1;
//             SqrtValue = sqrt1;
//         }

//         public const double PI = 3.14;
//         public const double E = 2.71;

//         public double Abs(double value)
//         {
//             if (value < 0) return -value;
//             return value;
//         }

//         public float Abs(float value)
//         {
//             if (value < 0) return (-1)*value;
//             return value;
//         }

//         public int Abs(int value)
//         {
//             if (value < 0) return (-1)*value;
//             return value;
//         }

//         public double Pow(double x, double y)
//         {
//             double result = 1;
//             for (int i = 0; i < y; i++)
//             {
//                 result *= x;
//             }
//             return result;
//         }

//         public double Sqrt(int d)
//         {
//             double q = d / 2;
//             for (int i = 0; i < 10; i++)
//             {
//                 q = (q + d / q) / 2;
//             }
//             return q;
//         }

//         public int Max(int val1, int val2)
//         {
//             if (val1 > val2) return val1;
//             else return val2;
//         }

//         public int Min(int val1, int val2)
//         {
//             if (val1 < val2) return val1;
//             else return val2;
//         }
//     }
// }


// Task8
using System;

namespace MyProject
{
    public class Post
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public int LikeCount { get; private set; }
        public List<string> Comments { get; set; } = [];

        public bool IsPublished { get; set; }

        public void Publish()
        {
            Console.WriteLine("The post is published.");
            IsPublished = true;
        }

        public void Like()
        {
            LikeCount++;
        }

        public void Comment(string message)
        {
            Comments.Add(message);
        }
    }
}
