namespace ReservacionesApp.Infrastructure.Response
{
    public class JsonCustomResponse<T>
    {
        public bool IsValid { get; set; }
        public T? Data { get; set; }
        public string Message = null!;

        public JsonCustomResponse<T> Success(T data)
        {
            return new JsonCustomResponse<T>()
            {
                IsValid = true,
                Data = data
            };
        }

        public JsonCustomResponse<T> BadRequest(string message)
        {
            return new JsonCustomResponse<T>()
            {
                IsValid = false,
                Message = message
            };
        }
    }
}
