namespace RingLibrary
{
    public interface IRing
    {
        int Count { get; }          
        object Current { get; }     
        bool IsEmpty { get; }        
        object First { get; }       
        object Last { get; }        
    }
}
