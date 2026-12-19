using System.Globalization;
using System.Reflection;
using System.Security.Claims;
using AITicket.Models.Entities;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace AITicket.API.Filters
{
    public sealed class AuditLogActionFilter : IAsyncActionFilter
    {
        private readonly IAuditLogService _auditLogService;

        public AuditLogActionFilter(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

        public async Task OnActionExecutionAsync(
            ActionExecutingContext context,
            ActionExecutionDelegate next)
        {
            var executedContext = await next();

            var request = context.HttpContext.Request;
            if (request.Method is not ("POST" or "PUT" or "PATCH" or "DELETE"))
                return;

            var user = context.HttpContext.User;
            if (user.Identity?.IsAuthenticated != true)
                return;

            if (executedContext.Exception != null &&
                !executedContext.ExceptionHandled)
            {
                return;
            }

            var statusCode =
                (executedContext.Result as IStatusCodeActionResult)?.StatusCode
                ?? context.HttpContext.Response.StatusCode;

            if (statusCode < StatusCodes.Status200OK ||
                statusCode >= StatusCodes.Status300MultipleChoices)
            {
                return;
            }

            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new InvalidOperationException(
                    "Authenticated user ID claim is missing; the successful operation could not be audited.");
            }

            var controllerName = context.RouteData.Values["controller"]?.ToString()
                ?? "Unknown";
            var actionName = context.RouteData.Values["action"]?.ToString()
                ?? "Unknown";

            await _auditLogService.CreateAuditLogAsync(new AuditLog
            {
                UserId = userId,
                Action = $"{request.Method} {actionName}",
                EntityName = controllerName,
                EntityId = GetEntityId(context, executedContext.Result, controllerName),
                Details = $"Successfully executed {request.Method} {controllerName}.{actionName}."
            });
        }

        private static string? GetEntityId(
            ActionExecutingContext context,
            IActionResult? actionResult,
            string entityName)
        {
            var entityIdPropertyName = $"{entityName}Id";
            var resultValue = actionResult switch
            {
                ObjectResult objectResult => objectResult.Value,
                JsonResult jsonResult => jsonResult.Value,
                _ => null
            };

            if (resultValue != null)
            {
                var resultType = resultValue.GetType();
                var idProperty = resultType.GetProperty(
                    entityIdPropertyName,
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase)
                    ?? resultType.GetProperty(
                        "Id",
                        BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);

                var idValue = idProperty?.GetValue(resultValue);
                if (idValue != null)
                {
                    return Convert.ToString(idValue, CultureInfo.InvariantCulture);
                }
            }

            var routeId = context.RouteData.Values
                .FirstOrDefault(value => string.Equals(
                    value.Key,
                    entityIdPropertyName,
                    StringComparison.OrdinalIgnoreCase))
                .Value;

            routeId ??= context.RouteData.Values
                .FirstOrDefault(value => string.Equals(
                    value.Key,
                    "id",
                    StringComparison.OrdinalIgnoreCase))
                .Value;

            return routeId == null
                ? null
                : Convert.ToString(routeId, CultureInfo.InvariantCulture);
        }
    }
}
