namespace _2_aspnetcore_routing
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();
            //app.MapGet("/", () => "Hello World!");

            app.Map("files/{filename}.{extension}", async context =>{
                string? fileName = Convert.ToString(context.Request.RouteValues["filename"]);
                string? extension = Convert.ToString(context.Request.RouteValues["extension"]);
                await context.Response.WriteAsync($"in files - {fileName} - {extension}");
            });  //go to http://localhost:5026/files/sample.txt

            app.Map("employee/profile/{EmployeeName}", async context => {
                string? employeeName = Convert.ToString(context.Request.RouteValues["EmployeeName"]);
                await context.Response.WriteAsync($"in employye profile - {employeeName}");
            });  //http://localhost:5026/employee/profile/nevil

            app.Map("map1", async (context) => {  //custom endpoint, go to http://localhost:5026/map1
                await context.Response.WriteAsync("In Map 1");
            });
            app.MapGet("map2", async (context) => {  //custom endpoint
                await context.Response.WriteAsync("In Map 2");
            });
            app.MapPost("map3", async (context) => {  //custom endpoint
                await context.Response.WriteAsync("In Map 3");
            });
            app.MapFallback(async (context) =>  //fallback x any other req
            {
                await context.Response.WriteAsync($"request received at {context.Request.Path}");
            });

            app.Run();
        }
    }
}
