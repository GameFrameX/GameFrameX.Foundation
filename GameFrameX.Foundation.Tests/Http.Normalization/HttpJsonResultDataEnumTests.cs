using System.Net;
using System.Text.Json;
using GameFrameX.Foundation.Http.Normalization;
using Xunit;

namespace GameFrameX.Foundation.Tests.Http.Normalization;

public sealed class HttpJsonResultDataEnumTests
{
    private enum BusinessCode : long
    {
        Success = 0,
        AccountNotFound = 10001,
        OutOfRange = (long)int.MaxValue + 1
    }

    [Fact]
    public void EnumResults_KeepIntegerCodesAndPayload()
    {
        var success = HttpJsonResultData<string>.Success(BusinessCode.Success, "success", "payload");
        var failure = HttpJsonResultData<string>.Fail(BusinessCode.AccountNotFound, "missing");
        var error = HttpJsonResultData<string>.Error(HttpStatusCode.NotFound, "error");

        Assert.True(success.IsSuccess);
        Assert.Equal("payload", success.Data);
        Assert.False(failure.IsSuccess);
        Assert.Equal("missing", failure.Message);
        Assert.Equal(10001, failure.Code);
        Assert.Equal(404, error.Code);
        AssertNumericCode(success.ToString(), 0);
        AssertNumericCode(failure.ToString(), 10001);
        AssertNumericCode(error.ToString(), 404);
    }

    [Fact]
    public void EnumStringResults_WriteNumericCodes()
    {
        AssertNumericCode(HttpJsonResultData<string>.SuccessString(BusinessCode.Success, "success", "payload"), 0);
        AssertNumericCode(HttpJsonResultData<string>.FailString(BusinessCode.AccountNotFound, "missing"), 10001);
        AssertNumericCode(HttpJsonResultData<string>.ErrorString(HttpStatusCode.NotFound, "error"), 404);
    }

    [Fact]
    public void EnumCode_OutsideIntegerRange_ThrowsOverflowException()
    {
        Assert.Throws<OverflowException>(() => HttpJsonResultData<string>.Fail(BusinessCode.OutOfRange, "overflow"));
    }

    private static void AssertNumericCode(string json, int expected)
    {
        using (var document = JsonDocument.Parse(json))
        {
            var code = document.RootElement.GetProperty("code");
            Assert.Equal(JsonValueKind.Number, code.ValueKind);
            Assert.Equal(expected, code.GetInt32());
        }
    }
}
