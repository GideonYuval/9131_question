using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _9131_question
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Node<int> l1 = Arr2Node(new int[] { 2, 3, 4, 8 });
            Node<int> l2 = Arr2Node(new int[] { 2, 3, 4 });
            Console.WriteLine(IsContained(l1, l2)); //T
            l2 = Arr2Node(new int[] { 3, 4 });
            Console.WriteLine(IsContained(l1, l2)); //T
            l2 = Arr2Node(new int[] { 4, 9 });
            Console.WriteLine(IsContained(l1, l2)); //F
            l2 = Arr2Node(new int[] { 4, 8, 7 });
            Console.WriteLine(IsContained(l1, l2)); //F
            l2 = null;
            Console.WriteLine(IsContained(l1, l2)); //T

        }

        static Node<int> Arr2Node(int[] arr)
        {
            Node<int> first = new Node<int>(arr[0]);
            Node<int> curr = first;
            for (int i = 1; i < arr.Length; i++)
            {
                curr.SetNext(new Node<int>(arr[i]));
                curr = curr.GetNext();
            }
            return first;
        }

        //l1 = list of *unique* ints, not null
        //l2 = list of *unique* ints
        //return true if l2 is contained in l1
        //exmaple1: l1 -> 2 -> 3 -> 4 -> 8, l2 -> 2 ->3 -> 4    return true
        //exmaple2: l1 -> 2 -> 3 -> 4 -> 8, l2 ->3 -> 4    return true
        //exmaple3: l1 -> 2 -> 3 -> 4 -> 8, l2 -> 4 -> 9    return false
        //exmaple4: l1 -> 2 -> 3 -> 4 -> 8, l2 -> 4 -> 8 -> 7    return false
        //example5: l2-> null  return true in any case
        public static bool IsContained(Node<int> l1, Node<int> l2)
        {
            if (l2 == null) return true;
            while (l1 != null && l2.GetValue() != l1.GetValue()) //find match of l2 head
                l1 = l1.GetNext();
            if (l1 == null) return false; //didn't find match of l2 head
            while (l1 != null && l2 != null)
            {
                if (l2.GetValue() != l1.GetValue()) return false;
                l2 = l2.GetNext();
                l1 = l1.GetNext();
            }
            return l2 == null;

        }
    }



}
