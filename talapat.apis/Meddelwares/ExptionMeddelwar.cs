using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using talapat.apis.Erors;

namespace talapat.apis.Meddelwares
{
    public class ExptionMeddelwar
    {
        private readonly RequestDelegate next;
        private readonly ILogger<ExceptionHandlerMiddleware> logger;
        private readonly IHostEnvironment env;

        public ExptionMeddelwar(RequestDelegate Next, ILogger<ExceptionHandlerMiddleware>logger,IHostEnvironment env )
        {
            next = Next;
            this.logger = logger;
            this.env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next.Invoke(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex,ex.Message);
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = 500;
              
                if (env.IsDevelopment())
                {
                    var responce= new apiExcptionsresponce(500, ex.Message, ex.StackTrace.ToString());
                    var jsonresponse = JsonSerializer.Serialize(responce);
                    context.Response.WriteAsync(jsonresponse);
                }
                else
                {
                    var responce = new apiExcptionsresponce(500);
                    var jsonresponse = JsonSerializer.Serialize(responce);
                    context.Response.WriteAsync(jsonresponse);
                }
               
            }
        }
    }
}
