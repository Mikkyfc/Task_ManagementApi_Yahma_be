using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementCore;

namespace TaskManagementLogic.Dtos
{
     public class Task_ApiReponse<T>
    {
        public bool Success { get; set; }
        public string Status { get; set; } // Uses Response.SUCCESS, Response.FAILED, etc.
        public string Message { get; set; }
        public int Code { get; set; } // HTTP status code (e.g., 200, 400)
        public T Data { get; set; }

        // Factory method for success response
        public static Task_ApiReponse<T> CreateSuccessResponse(
            T data,
            string message = "Operation successful",
            int statusCode = StatusCodes.Status200OK,
            string status = Constant.Response.SUCCESS)
        {
            return new Task_ApiReponse<T>
            {
                Success = true,
                Status = status,
                Message = message,
                Code = statusCode,
                Data = data
            };
        }

        // Factory method for error response
        public static Task_ApiReponse<T> CreateErrorResponse(
            string message,
            string status = Constant.Response.FAILED,
            int statusCode = StatusCodes.Status400BadRequest)
        {
            return new Task_ApiReponse<T>
            {
                Success = false,
                Status = status,
                Message = message,
                Code = statusCode,
                Data = default
            };
        }
    }
}
