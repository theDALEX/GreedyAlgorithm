using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreedyAlgorithm
{
    internal class Program
    {
        static void Main(string[] args) 
        { 
            int target = 27;
            int[] coins = new int[] { 20, 10, 5, 1 };
            Console.WriteLine("The minimun number of coins is {0}",MinCoin(target, coins));
            Console.ReadKey();

        }

        static int MinCoin(int target, int[] coins)
        {
            int running_total = 0;
            int num_coins = 0;
            while(running_total < target)
            {
                for (int i = 0; i< coins.Length; i++)
                {
                    if (running_total + coins[i] <= target)
                    {
                        running_total += coins[i];
                        num_coins++;
                        break;
                    }
                }
            }
            return num_coins;
        }
    }
}
