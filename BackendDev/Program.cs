using System.Reflection.Metadata;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Rewrite;
using System;
var builder = WebApplication.CreateBuilder(args);
// this is the pipelien configuration call
var app = builder.Build();

// and this is call URL Rewrite Middleware.
app.UseRewriter(new RewriteOptions().AddRedirect("tasks/(.*)", "todos/$1"));
// write my own type of middleware

app.Use(async (context, next) =>
{
    System.Console.WriteLine($"[{context.Request.Method} {context.Request.Path} {DateTime.UtcNow}] Staeted");
    await next(context);
    System.Console.WriteLine($"[{context.Request.Method} {context.Request.Path} {DateTime.UtcNow}] Finished");
});

/* creation of a simple API for a todo list*/

//creating a new task
var todos = new List<Todo>();
app.MapGet("/todos", () => todos);

app.MapGet("/todos/{id}", Results<Ok<Todo>, NotFound> (int id) =>
{
    var targetTodo = todos.SingleOrDefault(t => id == t.Id);
    return targetTodo is null ? TypedResults.NotFound() : TypedResults.Ok(targetTodo);
});

//here is the post 

app.MapPost("/todos", (Todo task) =>
{
    todos.Add(task);
    return TypedResults.Created("/todo/{id}", task + "the tasks has be added.");
});

// now let delete the task.
app.MapDelete("/todos/{id}", (int id)=>
{
    todos.RemoveAll(tasks => id == tasks.Id);
    return $"the task have been remove";
    //  return TypedResults.NoContent();
});

app.Run();

public record Todo(
int Id,
string Name,
DateTime DueDate,
bool IsCompleted
);