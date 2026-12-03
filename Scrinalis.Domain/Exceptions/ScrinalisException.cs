using Scrinalis.Domain.Constants;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Scrinalis.Domain.Exceptions
{
    /// <summary>
    /// 业务异常
    /// </summary>
    public sealed class ScrinalisException : Exception
    {
        public string Code { get; }
        public int HttpStatus { get; }
        public object? Details { get; }

        /// <summary>
        /// 业务异常
        /// </summary>
        /// <param name="code"></param>
        /// <param name="message"></param>
        /// <param name="httpStatus"></param>
        /// <param name="details"></param>
        public ScrinalisException(string code, string message, HttpStatusCode httpStatus, object? details = null)
            : base(message)
        {
            Code = code;
            HttpStatus = (int)httpStatus;
            Details = details;
        }

        /// <summary>
        /// 使用定义的常量的业务异常
        /// </summary>
        /// <param name="error"></param>
        /// <param name="message"></param>
        /// <param name="details"></param>
        public ScrinalisException(ErrorDescriptor error, string message, object? details = null)
            : base(message)
        {
            Code = error.Code;
            HttpStatus = (int)error.HttpStatus;
            Details = details;
        }

        /// <summary>
        /// 包含内部异常的业务异常
        /// 允许在抛出业务异常时，保留原始异常信息，
        /// </summary>
        /// <param name="code"></param>
        /// <param name="message"></param>
        /// <param name="httpStatus"></param>
        /// <param name="innerException"></param>
        public ScrinalisException(string code, string message, HttpStatusCode httpStatus, Exception innerException)
            : base(message, innerException)
        {
            Code = code;
            HttpStatus = (int)httpStatus;
        }

        /// <summary>
        /// 包含内部异常的业务异常-使用定义的常量
        /// 允许在抛出业务异常时，保留原始异常信息，
        /// </summary>
        /// <param name="code"></param>
        /// <param name="message"></param>
        /// <param name="httpStatus"></param>
        /// <param name="innerException"></param>
        public ScrinalisException(ErrorDescriptor error, string message, Exception innerException)
            : base(message, innerException)
        {
            Code = error.Code;
            HttpStatus = (int)error.HttpStatus;
        }
    }
}
