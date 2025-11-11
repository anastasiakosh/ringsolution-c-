using System;

namespace RingLibrary
{
    public class Ring : IRing
    {
        private class Node
        {
            public object Data;
            public Node Next;
            public Node Prev;

            public Node(object data)
            {
                Data = data;
                Next = this;
                Prev = this;
            }
        }

        private Node current;
        public int Count { get; private set; }
        public bool IsEmpty => Count == 0;
        public object Current => current?.Data;
        public object First => current?.Data;
        public object Last => current?.Prev?.Data;

        public Ring()
        {
            current = null;
            Count = 0;
        }

        public void Add(object item)
        {
            var node = new Node(item);
            if (current == null)
            {
                current = node;
            }
            else
            {
                var last = current.Prev;
                last.Next = node;
                node.Prev = last;
                node.Next = current;
                current.Prev = node;
            }

            Count++;
        }

        public void Clear()
        {
            current = null;
            Count = 0;
        }

        public void Remove(object item)
        {
            if (current == null) return;

            Node node = current;
            for (int i = 0; i < Count; i++)
            {
                if (Equals(node.Data, item))
                {
                    if (Count == 1)
                    {
                        current = null;
                    }
                    else
                    {
                        node.Prev.Next = node.Next;
                        node.Next.Prev = node.Prev;
                        if (node == current)
                            current = node.Next;
                    }

                    Count--;
                    return;
                }
                node = node.Next;
            }
        }

        public object Read() => current?.Data;

        public static Ring operator <<(Ring ring, object item)
        {
            ring.Add(item);
            return ring;
        }

        public static object operator >>(Ring ring, int index)
        {
            if (ring.current == null || index < 0 || index >= ring.Count)
                throw new IndexOutOfRangeException();

            Node node = ring.current;
            for (int i = 0; i < index; i++)
                node = node.Next;
            return node.Data;
        }

        public static Ring operator ++(Ring ring)
        {
            if (ring.current != null)
                ring.current = ring.current.Next;
            return ring;
        }

        public static Ring operator --(Ring ring)
        {
            if (ring.current != null)
                ring.current = ring.current.Prev;
            return ring;
        }

        public override string ToString()
        {
            if (IsEmpty)
                return "(empty ring)";

            Node node = current;
            string result = "";
            for (int i = 0; i < Count; i++)
            {
                result += node.Data + (i < Count - 1 ? " -> " : "");
                node = node.Next;
            }
            return result;
        }

        public static implicit operator int(Ring ring)
        {
            return ring.Count;
        }
    }
}
