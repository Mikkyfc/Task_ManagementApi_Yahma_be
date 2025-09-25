using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagementCore;
using TaskManagementCore.Enums;
using TaskManagementLogic.Dtos;

namespace TaskManagementApi.Controllers
{
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
        protected IActionResult Result<T>(Task_ApiReponse<T> response)
        {
            ResponseStatus.ResponsesStatus = response.Success ? RESPONSES_STATUS_ENUM.OK : RESPONSES_STATUS_ENUM.BadRequest;
            return Result(response, ResponseStatus.ResponsesStatus);
        }

        protected IActionResult Result<T>(Task_ApiReponse<T> response, RESPONSES_STATUS_ENUM status)
        {
            response ??= Task_ApiReponse<T>.CreateErrorResponse(
                "No response data available",
                Constant.Response.ERROR,
                400
            );

            // Use response.Code for HTTP status code
            switch (status)
            {
                case RESPONSES_STATUS_ENUM.OK:
                    return StatusCode(response.Code, response);
                case RESPONSES_STATUS_ENUM.BadRequest:
                    return StatusCode(response.Code, response);
                case RESPONSES_STATUS_ENUM.Unauthorized:
                    return StatusCode(401, response);
                case RESPONSES_STATUS_ENUM.TooManyRequests:
                    return StatusCode(429, response);
                case RESPONSES_STATUS_ENUM.InternalServerError:
                    return StatusCode(500, response);
                default:
                    return StatusCode(response.Code, response);
            }
        }

       
    }
}
