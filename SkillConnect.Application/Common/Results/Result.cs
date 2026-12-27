using System;
using System.Collections.Generic;
using System.Text;

namespace SkillConnect.Application.Common.Results
{
    public enum ErrorType
    {
        Validation,
        NotFound,
        Conflict,
        Unauthorized,
        Forbidden
    }
    public sealed class Result<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Payload { get; set; }
        public ErrorType? Error { get; set; }

        public Result() { }

        public static Result<T> Success(T payload, string message)
        {
            return new Result<T>
            {
                IsSuccess = true,
                Message = message,
                Payload = payload,
            };
        }
        public static Result<T> Failure(ErrorType error, string message)
        {
            return new Result<T>
            {
                IsSuccess = false,
                Message = message,
                Error = error,
            };
        }
    }
}
