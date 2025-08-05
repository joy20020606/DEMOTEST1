using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RTWatchM_API.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.Dynamic;

namespace RTWatchM_API.Contracts
{
    public class ResponseContract<T>
    {
        /// <summary>
        /// 回傳前端網頁專案的返回格式
        /// </summary>
        /// <param name="values">返回Contract資料</param>
        public ResponseContract(T values)
        {
            Data = values;
        }

        /// <summary>
        /// 設定 Pagination
        /// </summary>
        /// <param name="currentPage">當前頁數</param>
        /// <param name="pageSize">每頁幾筆</param>
        /// <param name="total">資料總筆數</param>
        internal void  SetPagination(int currentPage,int pageSize,int total)
        {
            Pagination = new PaginationContract
            {
                CurrentPage = currentPage,
                PageSize = pageSize,
                Total = total
            };
        }

        /// <summary>
        /// 來源資料
        /// </summary>
        [JsonProperty("data")]
        public T Data { get; set; }

        /// <summary>
        /// 分頁資訊
        /// </summary>
        [JsonProperty("pagination")]
        public PaginationContract Pagination { get; set; }

    }
}
