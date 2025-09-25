using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagementLogic.Service
{
    public class LogServices
    {
        private readonly ILogger<LogServices> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LogServices(ILogger<LogServices> logger, IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task LogInformation(string message)
        {
            var logDetails = await GetLogDetails(message);
            _logger.LogInformation(logDetails);
        }

        public async Task LogWarning(string message)
        {
            var logDetails = await GetLogDetails(message);
            _logger.LogWarning(logDetails);
        }

        public async Task LogError(Exception? ex, string message)
        {
            var logDetails = await GetLogDetails(message, ex);
            _logger.LogError(logDetails);
        }

        private async Task<string> GetLogDetails(string message, Exception? ex = null)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var (className, methodName) = GetClassAndMethodName(new StackTrace().GetFrame(2)?.GetMethod());
            var correlationId = httpContext?.TraceIdentifier ?? Guid.NewGuid().ToString();
            var requestBody = await ReadRequestBodyAsync(httpContext);
            string applicationName = Assembly.GetEntryAssembly()?.GetName().Name ?? "TaskManagementApi";

            return $@"
                Correlation ID: {correlationId}
                User-Agent: {httpContext?.Request.Headers["User-Agent"].ToString() ?? "Unknown"}
                Client IP: {httpContext?.Connection.RemoteIpAddress?.ToString() ?? "Unknown"}
                Server IP: {httpContext?.Connection.LocalIpAddress?.ToString() ?? "Unknown"}
                Username: {httpContext?.User.Identity?.Name ?? "Anonymous"}
                Machine/Container ID: {Environment.MachineName}
                Service Name: {applicationName}
                Function/Class Name: {methodName}
                Service Code: {className}
                Stack Trace: {(ex != null ? $"{ex}" : "N/A")}
                Triggering Message Body: {requestBody}
                Source Code Path: {Path.GetFullPath(".")}
                Service Notified: IDRSNBPService
                Service URL: {httpContext?.Request.Path ?? "Unknown"}
                HTTP Code: {httpContext?.Response.StatusCode ?? 0}
                Error Details: {(ex != null ? $"{ex.Message} | {ex.StackTrace}" : "N/A")}
                Thread ID: {Thread.CurrentThread.ManagedThreadId}
                Timestamp (UTC): 
            {DateTime.UtcNow}
                Message: 
            {message}
            
            ";
        }

        private async Task<string> ReadRequestBodyAsync(HttpContext? httpContext)
        {
            try
            {
                if (httpContext?.Request.Body == null || !httpContext.Request.Body.CanRead)
                    return "No request body";

                // Read the body into a MemoryStream to allow re-reading
                using (var memoryStream = new MemoryStream())
                {
                    await httpContext.Request.Body.CopyToAsync(memoryStream);
                    memoryStream.Position = 0;

                    // Read the body as a string
                    using (var reader = new StreamReader(memoryStream, Encoding.UTF8))
                    {
                        var body = await reader.ReadToEndAsync();

                        // Reset the original request body for downstream processing
                        memoryStream.Position = 0;
                        httpContext.Request.Body = memoryStream;

                        return body;
                    }
                }
            }
            catch (Exception exp)
            {
                return exp?.Message ?? "Error reading request body";
            }
        }

        public (string, string) GetClassAndMethodName(MethodBase? methodBase)
        {
            if (methodBase == null)
                return ("UnknownClass", "UnknownMethod");

            var className = methodBase.DeclaringType?.FullName ?? "UnknownClass";
            var methodName = methodBase.Name ?? "UnknownMethod";

            if (className.Contains("+<"))
            {
                className = className.Split("+<")[0];
            }
            if (methodName.Contains("<") && methodName.Contains(">"))
            {
                var methodNameParts = methodName.Split(new[] { '<', '>' }, StringSplitOptions.RemoveEmptyEntries);
                if (methodNameParts.Length >= 2)
                {
                    methodName = methodNameParts[0];
                }
            }

            return (className, methodName);
        }
    }
}
