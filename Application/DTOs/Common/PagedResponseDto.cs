namespace Application.DTOs.Common
{
    public class PagedResponseDto<T>
    {
        public int TotalRecord { get; set; }
        public T Data { get; set; }

        public PagedResponseDto(T data, int totalRecord)
        {
            Data = data;
            TotalRecord = totalRecord;
        }
    }
}
