namespace PartsCounterAPI.Model
{
    public class DefaultAPIResponse<T>
    {
        public bool Success { get; set; } = false;
        public string? Message { get; set; } = string.Empty;
        public T? Data { get; set; }
    }
}
