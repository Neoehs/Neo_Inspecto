namespace Neo_Inspecto.Api.Models
{
    public class ApiResponse<T>
    {
        public string? Status_Code { get; set; }
        public bool Success { get; set; }
        public string? Message { get; set; }
        public T? Result { get; set; }

    }
}
