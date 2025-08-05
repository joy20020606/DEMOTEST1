using Hanson.Common.Utils;

namespace RTWatchM_API.Utils
{
    public class CommonUtils
    {
        internal static string GetHashId(params string[] args)
        {
           return string.Join(string.Empty, args).ToLower().ToMD5();
        }
    }
}
