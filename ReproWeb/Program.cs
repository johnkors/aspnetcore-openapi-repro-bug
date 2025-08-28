using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
var app = builder.Build();

app.MapOpenApi();

app.MapGet("/", () => TypedResults.Ok(new SomeType(
  SubtypesOne: [new SomeSubType(1, "First"), new SomeSubType(2, "Second")],
  SubTypesTwo: [new SomeSubType(3, "Third")])
));

app.Run();

public record SomeType(SomeSubType[] SubtypesOne, SomeSubType[] SubTypesTwo);

public record SomeSubType(int Id, string Name);
