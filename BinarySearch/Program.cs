// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System.Runtime.InteropServices;

class BinarySearch
{

    public static void Main(string[] args)
    {
        Console.WriteLine("Enter the sorted array elements separated by spaces:");
        int[] intarr = Array.ConvertAll(Console.ReadLine().Split(' '),int.Parse);

        Console.WriteLine("Enter the key to search:");
        int key = int.Parse(Console.ReadLine());

        BinarySearchFind(intarr, key);
    }
    public static void BinarySearchFind(int[] arr, int Key)
    {
        int min = 0;
        int max = arr.Length - 1;
        while (min <= max)
        {
            int mid = (min + max) / 2;
            if (Key == arr[mid])
            {
                Console.WriteLine(+mid);
                return;
            }
            else if (Key < arr[mid])
            {
                //Console.WriteLine(max = mid - 1);
                max = mid - 1;
            }
            else
            {
                //Console.WriteLine(min = mid + 1);
                min = mid + 1;
            }
            
        }
        Console.WriteLine("Nill");
    }
}

