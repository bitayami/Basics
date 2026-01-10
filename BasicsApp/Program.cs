//returns instance of webapplicationbuilder
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Primitives;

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
    string path = obj.Request.Path;
    string method = obj.Request.Method;

    if (path == "/" || path== "/home")
    {
        obj.Response.StatusCode = 200;
        await obj.Response.WriteAsync("Home page");
    }
    else if(path == "/product")
    {
        obj.Response.StatusCode = 200;
        await obj.Response.WriteAsync("product page");

    }
    else if (method == "GET" && path == "/employee")
    {
        obj.Response.StatusCode = 200;
        int id = 0;
        string name = "";
        bool isId = obj.Request.Query.ContainsKey("id");
        bool isName = obj.Request.Query.ContainsKey("name");


        if (!isId || !isName)
        {
            await obj.Response.WriteAsync($"Employee details are not given");
            return;
        }

        if ( isId && isName)
        {
            id = Convert.ToInt32(obj.Request.Query["id"]);
            name = obj.Request.Query["name"];

            if(id == 0 || name == "")
            {
                await obj.Response.WriteAsync($"Employee Id and Name is empty");
                return;
            }

            await obj.Response.WriteAsync($"Employee Id {id} and Name {name}\n");
            return;
        }

        await obj.Response.WriteAsync("employee page");

    }
    
    else if (method == "POST" && path == "/employee")
    {
        StreamReader str = new StreamReader(obj.Request.Body);
        string res = await str.ReadToEndAsync();
        Dictionary<string,StringValues> dict=QueryHelpers.ParseQuery(res);
        string id = "", name = "";
        if (dict.ContainsKey("id"))
        {
            id = dict["id"].ToString();
        }
        if (dict.ContainsKey("name"))
        {
            name = dict["name"][0].ToString();
        }
        obj.Response.StatusCode = 200;
        await obj.Response.WriteAsync($"Id: {id} \nName: {name}");
    }
    else
    {
        obj.Response.StatusCode = 404;
        await obj.Response.WriteAsync("other page");

    }
});

//start the server
app.Run();
