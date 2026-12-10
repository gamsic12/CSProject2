using System;
using System.Collections.Generic;
using System.Text;

namespace CSPractice
{
    public class Iterator
    {
      
        public static void Count()
        {
            int i = 0;
            int var = int.Parse(Console.ReadLine());

            while (i <= var)
            {
                Console.WriteLine(i);
                i++;
            }
        }

        public static void Time()
        {
            int hour = 0;
            int minute = 0;

            while (true)
            {
                Console.WriteLine($"{hour}시 {minute}분");

                minute++;

                if (minute == 60)
                {
                    minute = 0;
                    hour++;
                }

                if (hour == 24)
                {
                    hour = 0;
                    break;
                }
            }
        }

        public static void Star()
        {
            string input;
            int max;

            input = Console.ReadLine();
            max = int.Parse(input);

            Console.WriteLine();


            for (int i = max; i >= 1 ; i--)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write("★");
                }

                for (int k = 0; k < max - i; k++)
                {
                    Console.Write("☆");
                }
                Console.WriteLine();

            }


            //for(int i = 0;i < max;i++ )
            //{


            //    for(int j = 0;j <= i;j++ )
            //    {  
            //        Console.Write("★");
            //    }

            //    for (int j = 1; j < max - i; j++)
            //    {
            //        Console.Write("☆");
            //    }
            //    Console.WriteLine();

            //}

       
        }

        public static void ShowStar()
        {
            // 첫 번째 패턴
            // 중심점인 j = 2를 기준으로 별의 범위를 좌우로 확장하는 방식
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (j >= 2 - i && j <= 2 + i)
                    {
                        Console.Write("★");
                    }
                    else
                    {
                        Console.Write("☆");
                    }
                }
                Console.WriteLine();
            }

            Console.WriteLine();

            // 두 번째 패턴
            // 맨해튼 거리 알고리즘
            int size = 5;
            int center = size / 2;

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    if (Math.Abs(i - center) + Math.Abs(j - center) <= center)
                    {
                        Console.Write("★");
                    }
                    else
                    {
                        Console.Write("☆");
                    }
                }

                Console.WriteLine();
            }


            // 세 번째 패턴
            int height = 5;
            int width = 7;
            int centerSecond = width / 2;

            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                {
                    int distance = Math.Abs(j - centerSecond);

                    if (i < 2 && distance <= i)
                    {
                        Console.Write("*");
                    }
                    else if (i == 2)
                    {
                        Console.Write("*");
                    }
                    else if (i > 2 && distance >= i - 2 && distance <= 2)
                    {
                        Console.Write("*");
                    }
                    else
                    {
                        Console.Write(" ");
                    }
                }

                Console.WriteLine();
            }
        }
    }
}
