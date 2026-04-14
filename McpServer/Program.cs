using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/mcp", async (JsonRpcRequest request) =>
{
    if (request.Method == "tools/list")
    {
        return Results.Json(new
        {
            jsonrpc = "2.0",
            id = request.Id,
            result = new
            {
                tools = new[]
                {
                    new {
                        name = "get_time",
                        description = "Returns current server time",
                        input_schema = new { type = "object", properties = new { } }
                    },
                    new {
                        name = "get_docs",
                        description = "Returns current server documentation",
                        input_schema = new { type = "object", properties = new { } }
                    }
                }
            }
        });
    }

    if (request.Method == "tools/call")
    {
        if (request.Params?.Name == "get_time")
        {
            return Results.Json(new
            {
                jsonrpc = "2.0",
                id = request.Id,
                result = new
                {
                    content = new[]
                    {
                        new { type = "text", text = DateTime.UtcNow.ToString() }
                    }
                }
            });
        }
        
        if (request.Params?.Name == "get_docs")
        {
            var searchString = request.Params?.Arguments.GetProperty("searchString").GetString();
            return Results.Json(new
            {
                jsonrpc = "2.0",
                id = request.Id,
                result = new
                {
                    content = new[]
                    {
                        
                        new { type = "text", text = SearchFile(searchString) }
                    }
                }
            });
        }
    }

    return Results.Json(new
    {
        jsonrpc = "2.0",
        id = request.Id,
        error = new { code = -32601, message = "Method not found" }
    });
});

app.Run();

string SearchFile(string query)
{
    return File.ReadAllText("data.txt")
        .Split('\n')
        .FirstOrDefault(x => x.Contains(query)) ?? "Not found";
}

record JsonRpcRequest(string Jsonrpc, string Method, int Id, ToolParams? Params);
record ToolParams(string Name, JsonElement Arguments);

