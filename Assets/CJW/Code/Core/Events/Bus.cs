namespace CJW.Code.Core.Events
{
    public static class Bus<T> where T : IEvent
    {
        public delegate void Event(T evt);
    
        public static Event onEvent;
    
        public static void Raise(T evt) => onEvent?.Invoke(evt);
    } 
}