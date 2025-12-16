using System;

namespace Question3;

class Node
{
    public int Data;
    public Node Next;

    public Node(int data)
    {
        Data = data;
        Next = null;
    }
}

class LinkedList
{
    Node head;

    public void Insert(int data)
    {
        Node newNode = new Node(data);

        if (head == null)
        {
            head = newNode;
            return;
        }

        Node temp = head;
        while (temp.Next != null)
            temp = temp.Next;

        temp.Next = newNode;
    }

    public int Find_N(int N)
    {
        int count = 0;
        Node temp = head;

        while (temp != null)
        {
            count++;
            temp = temp.Next;
        }

        temp = head;
        for (int i = 0; i < count - N; i++)
            temp = temp.Next;

        return temp.Data;
    }
}

class Program
{
    static void Main()
    {
        LinkedList list = new LinkedList();
        list.Insert(10);
        list.Insert(20);
        list.Insert(30);
        list.Insert(40);
        list.Insert(50);

        Console.WriteLine(list.Find_N(2));
    }
}
