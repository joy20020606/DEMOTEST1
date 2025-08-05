

using Newtonsoft.Json;

namespace RTWatchM_API.Contracts
{
    public class PaginationContract
    {
        /// <summary>
        /// 初始化
        /// </summary>
        public PaginationContract()
        {
            
        }
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="currnetPage">目前位置</param>
        /// <param name="pageSize">1頁幾筆</param>
        /// <param name="total">總筆數</param>
        internal PaginationContract(int currnetPage, int pageSize, int total)
        {
            CurrentPage = currnetPage;
            PageSize = pageSize;
            Total = total;
        }

        /// <summary>
        /// 當前頁數
        /// </summary>
        [JsonProperty("currentPage")]
        public int CurrentPage { get; set; } = 1;

        /// <summary>
        /// 每頁筆數
        /// </summary>
        [JsonProperty("pageSize")]
        public int PageSize { get; set; } = 0;

        /// <summary>
        /// 總頁數
        /// </summary>
        [JsonProperty("totalPages")]
        public int TotalPages { 
            get
            {
                if(PageSize >0)
                {
                    return (int)Math.Ceiling((double)Total / PageSize);
                }
                else
                {
                    return 1;
                }
            }
        }

        /// <summary>
        /// 總筆數
        /// </summary>
        [JsonProperty("total")]
        public int Total { get; set; } = 0;
    }

}