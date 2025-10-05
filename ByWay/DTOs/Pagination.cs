namespace ByWay.APIs.DTOs
{
    public class Pagination<T>
    {
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
        public int? Count { get; set; }
        public IEnumerable<T> Data { get; set; }

        public Pagination(int pageSize, int pageIndex, IEnumerable<T> data, int? count = null)
        {
            PageSize = pageSize;
            PageIndex = pageIndex;
            Count = count;
            Data = data;
        }

    }
}
