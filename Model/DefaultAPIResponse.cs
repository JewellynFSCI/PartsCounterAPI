namespace PartsCounterAPI.Model
{
    public class DefaultAPIResponse<T>
    {
        public bool Success { get; set; } = false;
        public T? Data { get; set; }
        public string? Message { get; set; }
        
    }
}
