using Application.Common.Wrappers;
using System.Net;
using System.Text.Json;

namespace Api.Middlewares
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception error)
            {
                var response = context.Response;
                response.ContentType = "application/json";
                var responseModel = new Response<string>() { Succeeded = false, Message = error?.Message };

                switch (error)
                {
                    case Application.Common.Exceptions.ApiException e:
                        //Error de API personalizado
                        response.StatusCode = (int)HttpStatusCode.BadRequest;
                        break;

                    case Application.Common.Exceptions.HttpResponseException e:
                        //Error de API personalizado
                        response.StatusCode = e.StatusCode;
                        responseModel.Message = e.Value.ToString();
                        break;

                    case Application.Common.Exceptions.ValidationException e:
                        //Error de validación personalizado
                        response.StatusCode = (int)HttpStatusCode.BadRequest;
                        responseModel.Errors = e.Errors;
                        break;

                    case KeyNotFoundException e:
                        //Error No Econtrado
                        response.StatusCode = (int)HttpStatusCode.NotFound;
                        break;

                    case UnauthorizedAccessException e:
                        response.StatusCode = (int)HttpStatusCode.Unauthorized;
                        break;

                    default:
                        //Por defecto: Error no controlado
                        response.StatusCode = (int)HttpStatusCode.InternalServerError;
                        break;
                }

                var result = JsonSerializer.Serialize(responseModel);

                await response.WriteAsync(result);
            }
        }
    }
}
