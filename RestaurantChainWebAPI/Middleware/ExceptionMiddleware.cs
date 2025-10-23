using RestaurantChain.DomainServices.Exceptions;
using RestaurantChain.WebAPI.DTO;

namespace RestaurantChain.WebAPI.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Продолжить обработку запроса
                await _next(context);
            }
            catch (Exception ex)
            {
                // Ловим все исключения, обрабатываем их
                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            // Логируем исключение
            _logger.LogError(ex, "An unhandled exception occurred");

            // Проверка типа исключения и подготовка ответа
            var response = context.Response;
            response.ContentType = "application/json";

            var statusCode = ex switch
            {
                NotFoundException notFoundException => notFoundException.StatusCode,
                BadRequestException badRequestException => badRequestException.StatusCode,
                _ => 500 // Если исключение не кастомное — внутренная ошибка сервера
            };

            var message = ex.Message;

            // Формируем стандартный ответ
            var apiResponse = new APIResponse()
            {
                Code = statusCode,
                Errors = [ex.Message]
            };

            response.StatusCode = statusCode;

            // Возвращаем JSON-ответ
            return response.WriteAsJsonAsync(apiResponse);
        }
    }
}
