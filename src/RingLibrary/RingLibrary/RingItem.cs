using System;

namespace RingLibrary
{
    public class RingItem
    {
        public object Data { get; set; }

        public RingItem(object data)
        {
            Data = data;
        }

        public override string ToString()
        {
            return Data?.ToString() ?? "null";
        }

        public override bool Equals(object obj)
        {
            if (obj is RingItem other)
                return Equals(Data, other.Data);
            return false;
        }

        public override int GetHashCode()
        {
            return Data?.GetHashCode() ?? 0;
        }
    }
}

