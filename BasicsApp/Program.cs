//returns instance of webapplicationbuilder
using Microsoft.AspNetCore.Mvc.Rendering;

var builder = WebApplication.CreateBuilder(args);

//returns instance of webapplication
var app = builder.Build();

//create a route => method + target path
//app.MapGet("/", (HttpContext obj) => 
//{
//    string userAgent = "";
//    if (obj.Request.Headers.ContainsKey("User-Agent"))
//    {
//        userAgent = obj.Request.Headers.UserAgent;
//    }
//    string path =  obj.Request.Path;
//    string method = obj.Request.Method;

//    //return $"Home page  path {path} method {method}";
//    return $" User Agent {userAgent}";
//});

//app.MapGet("/test", (HttpContext obj) =>
//{
//    string path = obj.Request.Path;
//    string method = obj.Request.Method;
//    //obj.Response.StatusCode = 404;

//    obj.Response.Headers["Content-Type"] = "text/html";
//    obj.Response.Headers["Name"] = "Sivasankari";

//    return $"<h1>Test page  path {path} mathod {method}</h1>";
//});

app.Run(async (HttpContext obj) =>
{
    string path= obj.Request.Path;
    if(path == "/" || path== "/home")
    {
        obj.Response.StatusCode = 200;
        await obj.Response.WriteAsync("Home page");
    }
    else if(path == "/product")
    {
        obj.Response.StatusCode = 304;
        await obj.Response.WriteAsync("product page");

    }else
    {
        obj.Response.StatusCode = 404;
        await obj.Response.WriteAsync("other page");

    }
});

//start the server
app.Run();
