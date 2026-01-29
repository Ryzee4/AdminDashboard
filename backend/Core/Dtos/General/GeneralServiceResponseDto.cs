namespace backend.Core.Dtos.General
{
    public class GeneralServiceResponseDto
    {
        public bool Succeeded { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
    }
}
