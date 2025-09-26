using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagementCore.Enums
{
   
        public class ResponseStatus
        {
            public static RESPONSES_STATUS_ENUM ResponsesStatus { get; set; } = RESPONSES_STATUS_ENUM.BadRequest;
        }
        public enum RESPONSES_STATUS_ENUM
        {
            OK = 200,
            BadRequest = 400,
            Unauthorized = 401,
            TooManyRequests = 429,
            InternalServerError = 500
        }
        public enum TasksStatus
        {
            Pending=0,
            InProgress =1,
            Completed=2
        }

        public enum TaskPriority
        {
            Low=0,
            Medium=1,
            High=2
        }

    
}
