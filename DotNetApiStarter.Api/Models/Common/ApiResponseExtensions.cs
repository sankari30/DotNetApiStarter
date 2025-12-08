namespace DotNetApiStarter.Api.Models.Common
{
    public static class ApiResponseExtensions
    {
        public static ApiResponse<T> ToSuccess<T>(this T data)
        {
            return ApiResponse<T>.SuccessResponse(data);
        }

        public static ApiResponse<T> ToFail<T>(this string error)
        {
            return ApiResponse<T>.Failure(error);
        }
    }
}
