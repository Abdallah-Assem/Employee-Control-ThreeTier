

namespace ThreeTier.BLL.ModelVM.ResponseResult
{
    public record Response<T>(T result, string? errorMessage, bool IsHaveErrorOrNo);
}
