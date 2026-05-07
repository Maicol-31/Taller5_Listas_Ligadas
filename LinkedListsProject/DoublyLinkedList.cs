using System;
using System.Collections.Generic;
using System.Linq;

namespace LinkedListsProject
{
    public class DoublyLinkedList<T> where T : IComparable<T>
    {
        public Node<T> Head { get; set; }
        public Node<T> Tail { get; set; }

        public void AddOrdered(T data)
        {
            Node<T> newNode = new Node<T>(data);
            if (Head == null) { Head = Tail = newNode; return; }
            if (data.CompareTo(Head.Data) <= 0) { newNode.Next = Head; Head.Previous = newNode; Head = newNode; }
            else if (data.CompareTo(Tail.Data) >= 0) { Tail.Next = newNode; newNode.Previous = Tail; Tail = newNode; }
            else
            {
                Node<T> current = Head;
                while (current != null && current.Data.CompareTo(data) < 0) current = current.Next;
                newNode.Next = current; newNode.Previous = current.Previous;
                current.Previous.Next = newNode; current.Previous = newNode;
            }
        }

        public void SortDescending()
        {
            Node<T> current = Head;
            Node<T> temp = null;
            while (current != null)
            {
                temp = current.Previous;
                current.Previous = current.Next;
                current.Next = temp;
                current = current.Previous;
            }
            if (temp != null) Head = temp.Previous;
        }

        public Dictionary<T, int> GetFrequencies()
        {
            var dict = new Dictionary<T, int>();
            Node<T> current = Head;
            while (current != null)
            {
                bool found = false;
                foreach (var key in dict.Keys)
                {
                    if (key.Equals(current.Data))
                    {
                        dict[key]++;
                        found = true;
                        break;
                    }
                }
                if (!found) { dict[current.Data] = 1; }
                current = current.Next;
            }
            return dict;
        }

        public List<T> GetModes()
        {
            var freqs = GetFrequencies();
            if (freqs.Count == 0) return new List<T>();
            int max = freqs.Values.Max();
            return freqs.Where(x => x.Value == max).Select(x => x.Key).ToList();
        }

        public bool Exists(T data)
        {
            Node<T> current = Head;
            while (current != null) { if (current.Data.Equals(data)) return true; current = current.Next; }
            return false;
        }

        public void RemoveOne(T data)
        {
            Node<T> curr = Head;
            while (curr != null)
            {
                if (curr.Data.ToString().Trim().Equals(data.ToString().Trim()))
                {
                    if (curr.Previous != null) curr.Previous.Next = curr.Next;
                    else Head = curr.Next;

                    if (curr.Next != null) curr.Next.Previous = curr.Previous;
                    else Tail = curr.Previous;

                    return;
                }
                curr = curr.Next;
            }
        }

        public void RemoveAll(T data)
        {
            Node<T> curr = Head;
            while (curr != null)
            {
                Node<T> next = curr.Next;
                if (curr.Data.ToString().Trim().Equals(data.ToString().Trim()))
                {
                    if (curr.Previous != null) curr.Previous.Next = curr.Next;
                    else Head = curr.Next;

                    if (curr.Next != null) curr.Next.Previous = curr.Previous;
                    else Tail = curr.Previous;
                }
                curr = next;
            }
        }
    }
}