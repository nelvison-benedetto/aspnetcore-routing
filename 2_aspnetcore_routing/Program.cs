using 2_aspnetcore_routing.CustomConstraints;

namespace _2_aspnetcore_routing
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddRouting(options => { 
                options.ConstraintMap.Add("months", typeof(CustomConstraints.MonthsCustomConstraint));
            });
            var app = builder.Build();
            //app.MapGet("/", () => "Hello World!");
            
            app.Map("files/{filename}.{extension}", async context =>{
                string? fileName = Convert.ToString(context.Request.RouteValues["filename"]);
                string? extension = Convert.ToString(context.Request.RouteValues["extension"]);
                await context.Response.WriteAsync($"in files - {fileName} - {extension}");
            });  //go to http://localhost:5026/files/sample.txt
            
            app.Map("employee/profile/{EmployeeName:minlenght(3):maxlength(100):alpha=myfallbackempname}", async context => {
                string? employeeName = Convert.ToString(context.Request.RouteValues["EmployeeName"]);
                await context.Response.WriteAsync($"in employye profile - {employeeName}");
            });  //http://localhost:5026/employee/profile/nevil
            //:length(x,y) setta i boundaries di lenght chars (potresti anche farlo w :minlenght(x):maxlength(y) )

            app.Map("products/details/{id:int:range(1,100)?}", async context => {
                if (context.Request.RouteValues.ContainsKey("id"))
                {
                    int id = Convert.ToInt32(context.Request.RouteValues["id"]);
                    await context.Response.WriteAsync($"in products details - {id}");
                }
                else {s
                    await context.Response.WriteAsync("in products details - no id");
                }
            });   //http://localhost:5026/products/details/3

            app.Map("daily-digest-report/{reportdate:date}", async (context) => {
                DateTime reportDate = Convert.ToDateTime(context.Request.RouteValues.["reportdate"]);
                await context.Response.WriteAsync($"in daily digest report - {reportDate.ToShortDateString()}");
            });   //http://localhost:5026/daily-digest-report/2035-06-15

            app.Map("cities/{cityid:guid}" async (context) => {
                Guid cityId = Guid.Parse(Convert.ToString(context.Request.RouteValues["cityid"])!);
                await context.Response.WriteAsync($"in cities - {cityId}");
            });   //vs>tools>create guid>check registry format, click new guid, now copy> 
                  //http://localhost:5026/cities/<here hashcode>

            //al posto di 'regex(^(apr|jul|oct|jan)$' puoi usare your custom constraint 'months' !!
            app.Map("sales-report/{year:int:min(2030)}/{month:regex(^(apr|jul|oct|jan)$ )}", async context => {
                int year = Convert.ToInt32(context.Request.RouteValues["year"]);
                string? month = Convert.ToString(context.Request.RouteValues["month"]);
                //if (month == "apr" || month == "jul" | month == "oct" | month == "jan")
                //{
                //    await context.Response.WriteAsync($"in sales report - {month}/{year}");
                //}
                //else { 
                //    await context.Response.WriteAsync("in sales report - invalid month");
                //}  //hre tutto commentato xk questa è la logic se NON usi monthconstraints.cs
                await context.Response.WriteAsync($"in sales report - {year}");
            });



            app.Map("map1", async (context) => {  //custom endpoint, go to http://localhost:5026/map1
                await context.Response.WriteAsync("In Map 1");
            });
            app.MapGet("map2", async (context) => {  //custom endpoint
                await context.Response.WriteAsync("In Map 2");
            });
            app.MapPost("map3", async (context) => {  //custom endpoint
                await context.Response.WriteAsync("In Map 3");
            });
            app.MapFallback(async (context) =>  //FALLBACK x any other req
            {
                await context.Response.WriteAsync($"No route matched at {context.Request.Path}");
            });

            app.Run();
        }
    }
}
