static partial class AiorosApplication
{
    static partial void Server(WebApplication app) => app.MapGet("/reference/{name}.png", (string name) =>
    {
        var file = Path.Combine(AppContext.BaseDirectory, "Reference", "png", Path.GetFileName(name) + ".png");
        return File.Exists(file) ? Results.File(file, "image/png") : Results.NotFound();
    });
}
