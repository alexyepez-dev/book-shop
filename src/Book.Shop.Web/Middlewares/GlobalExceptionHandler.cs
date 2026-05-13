namespace Book.Shop.Web.Middlewares;

public sealed class GlobalExceptionHandler(
    RequestDelegate next,
    ILogger<GlobalExceptionHandler> logger
)
{
    public async Task Invoke(HttpContext ctx)
    {
        try
        {
            await next(ctx);
        }
        catch (Exception ex)
        {
            logger.LogError("[error-message]: {Message}", ex.Message);
            logger.LogError("[error-source]: {Message}", ex.Source);

            ctx.Response.StatusCode = 500;
            await ctx.Response.WriteAsync($"[Error]: {ex.Message}");
        }
    }
}