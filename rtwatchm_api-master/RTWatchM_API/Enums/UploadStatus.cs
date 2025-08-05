namespace RTWatchM_API.Enums
{
    /// <summary>
    /// 資料上傳狀態  <see cref="Success"/>=8 ,<see cref="NoUpload"/>=9 ,<see cref="Error"/>=7 
    /// </summary>
    public enum UploadStatus
    {
        /// <summary>
        /// 成功上傳
        /// </summary>
        Success = 8,

        /// <summary>
        /// 未上傳
        /// </summary>
        NoUpload = 9,

        /// <summary>
        /// 上傳失敗
        /// </summary>
        Error = 7,
    }
}