using System;
//using System.Collections.Generic;
using Unit4.CollectionsLib;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlexAvoyan_2._5_2025
{
    internal class Program
    {
        static Queue<int> CreateQueue()//creating the queue
        {
            int num;
            Queue<int> q1 = new Queue<int>();
            Console.WriteLine("please enter a number and press -999 to stop");
            num = int.Parse(Console.ReadLine());
            while (num != -999)
            {
                q1.Insert(num);
                Console.WriteLine("please enter a number and press -999 to stop");
                num = int.Parse(Console.ReadLine());
            }
            return q1;
        }
        static int Size(Queue<int> q1)//cheacking the size of the queue
        {
            Queue<int> q2 = new Queue<int>();
            int counter = 0;
            while (!q1.IsEmpty())
            {
                q2.Insert(q1.Remove());
                counter++;
            }
            while (!q2.IsEmpty())
            {
                q1.Insert(q2.Remove());
            }
            return counter;
        }
        static Queue<int> clone(Queue<int> q1)//cloning the queue
        {
            Queue<int> temp = new Queue<int>();
            Queue<int> cloneQ = new Queue<int>();
            while (!q1.IsEmpty())
            {
                int item = q1.Remove();
                temp.Insert(item);
                cloneQ.Insert(item);
            }
            while (!temp.IsEmpty())
            {
                q1.Insert(temp.Remove());
            }
            return cloneQ;
        }
        static Queue<int> FrequencyQueue(Queue<int> q)
        {
            Queue<int> qf = new Queue<int>();
            Queue<int> qTemp = new Queue<int>();
            Queue<int> q1 = clone(q);
            int count, num;
            while (!q1.IsEmpty())
            {
                num = q1.Remove();
                qf.Insert(num);
                count = 1;
                while (!q1.IsEmpty())
                {
                    if (num == q1.Head())
                    {
                        count++;
                        q1.Remove();
                    }
                    else
                    {
                        qTemp.Insert(q1.Remove());
                    }
                }
                qf.Insert(count);
                while (!qTemp.IsEmpty())
                {
                    q1.Insert(qTemp.Remove());
                }
            }
            return qf;
        }
        public static int BiggestSum(Queue<int> q)
        {
            Queue<int> temp = new Queue<int>();
            int maxSum = 0;
            int currentSum = 0;
            bool insideBlock = false;
            while (!q.IsEmpty())
            {
                int num = q.Remove();
                temp.Insert(num);
                if (num == 0)
                {
                    if (insideBlock)
                    {
                        if (currentSum > maxSum)
                        {
                            maxSum = currentSum;
                        }
                        currentSum = 0;
                    }
                    else
                    {
                        insideBlock = true;

                    }

                }
                else if (insideBlock)
                {
                    currentSum += num;

                }
            }
            while (!temp.IsEmpty())
            {
                q.Insert(temp.Remove());
            }
            return maxSum;
        }

        public static bool TwoSum(Queue<int> q, int x)
        {
            Queue<int> temp1 = new Queue<int>();
            Queue<int> temp2 = new Queue<int>();
            while (!q.IsEmpty())
            {
                int num = q.Remove();
                temp1.Insert(num);
                temp2.Insert(num);
            }

            while (!temp2.IsEmpty())
            {
                int firstNum = temp2.Remove();
                Queue<int> temp3 = clone(temp1);
                while (!temp3.IsEmpty())
                {
                    int secondNum = temp3.Remove();
                    if (firstNum != secondNum && firstNum + secondNum == x)
                    {
                        // Restore the original queue
                        while (!temp1.IsEmpty())
                        {
                            q.Insert(temp1.Remove());
                        }
                        return true;
                    }
                }
            }
            // Restore the original queue
            while (!temp1.IsEmpty())
            {
                q.Insert(temp1.Remove());
            }
            return false;

        }


        static void Main(string[] args)
        {
            
            
            

            Console.WriteLine("----------------------------2.5/q3--------------------------");
            Queue<int> q1 = CreateQueue();
            Console.WriteLine("The frequency queue is:");
            Console.WriteLine(FrequencyQueue(q1));
            Console.WriteLine("----------------------------2.5/q2--------------------------");
            Queue<int> q2 = CreateQueue();
            Console.WriteLine("The biggest sum between zeros is: " + BiggestSum(q2));
            Console.WriteLine("----------------------------2.5/q1--------------------------");
            Queue<int> q3 = CreateQueue();
            Console.WriteLine("Please enter a number to check if two numbers in the queue sum to it:");
            int x = int.Parse(Console.ReadLine());
            Console.WriteLine(q3);
            if (TwoSum(q3, x))
            {
                Console.WriteLine("There are two numbers in the queue that sum to " + x);
            }
            else
            {
                Console.WriteLine("There are no two numbers in the queue that sum to " + x);


            }
        }
    }
}


