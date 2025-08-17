using MySql.Data.MySqlClient;
using VueAPI.Model;

var app = WebApplication.CreateBuilder(args).Build();

// Håndter OPTIONS for både /api/rarefolk og /api/rarefolk/{id}
app.MapMethods("/api/rarefolk", new[] { "OPTIONS" }, (HttpContext context) =>
{
    context.Response.Headers.Append("Access-Control-Allow-Origin", "*");
    context.Response.Headers.Append("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
    context.Response.Headers.Append("Access-Control-Allow-Headers", "*");
    return Results.Ok();
});

app.MapMethods("/api/rarefolk/{id}", new[] { "OPTIONS" }, (HttpContext context) =>
{
    context.Response.Headers.Append("Access-Control-Allow-Origin", "*");
    context.Response.Headers.Append("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
    context.Response.Headers.Append("Access-Control-Allow-Headers", "*");
    return Results.Ok();
});

app.MapGet("/api/rarefolk", async (HttpContext context) =>
{
    context.Response.Headers.Append("Access-Control-Allow-Origin", "*");
    context.Response.Headers.Append("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
    context.Response.Headers.Append("Access-Control-Allow-Headers", "*");

    var connString = app.Configuration.GetConnectionString("DefaultConnection");
    var folk = new List<Person>();
    using var conn = new MySqlConnection(connString);
    await conn.OpenAsync();
    string sql = "SELECT * FROM rare_folk";
    using var cmd = new MySqlCommand(sql, conn);
    using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        folk.Add(new Person
        {
            Id = Convert.ToInt32(reader["id"]),
            Navn = reader["navn"].ToString(),
            Kallenavn = reader["kallenavn"].ToString(),
            Stedsnavn = reader["stedsnavn"].ToString(),
            Alder = Convert.ToInt32(reader["alder"]),
            Humør = reader["humør"].ToString(),
            Slagord = reader["slagord"].ToString()
        });
    }
    return folk;
});

app.MapPost("/api/rarefolk", async (HttpContext context, Person newPerson) =>
{
    context.Response.Headers.Append("Access-Control-Allow-Origin", "*");
    context.Response.Headers.Append("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
    context.Response.Headers.Append("Access-Control-Allow-Headers", "*");

    var connString = app.Configuration.GetConnectionString("DefaultConnection");
    using var conn = new MySqlConnection(connString);
    await conn.OpenAsync();
    string sql = "INSERT INTO rare_folk (navn, kallenavn, stedsnavn, alder, humør, slagord) VALUES (@navn, @kallenavn, @stedsnavn, @alder, @humør, @slagord)";
    using var cmd = new MySqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("@navn", newPerson.Navn);
    cmd.Parameters.AddWithValue("@kallenavn", newPerson.Kallenavn);
    cmd.Parameters.AddWithValue("@stedsnavn", newPerson.Stedsnavn);
    cmd.Parameters.AddWithValue("@alder", newPerson.Alder);
    cmd.Parameters.AddWithValue("@humør", newPerson.Humør);
    cmd.Parameters.AddWithValue("@slagord", newPerson.Slagord);
    await cmd.ExecuteNonQueryAsync();
    return Results.Created($"/api/rarefolk/{newPerson.Id}", newPerson);
});

app.MapDelete("/api/rarefolk/{id}", async (HttpContext context, int id) =>
{
    context.Response.Headers.Append("Access-Control-Allow-Origin", "*");
    context.Response.Headers.Append("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
    context.Response.Headers.Append("Access-Control-Allow-Headers", "*");

    var connString = app.Configuration.GetConnectionString("DefaultConnection");
    using var conn = new MySqlConnection(connString);
    await conn.OpenAsync();
    string sql = "DELETE FROM rare_folk WHERE id = @id";
    using var cmd = new MySqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("@id", id);
    await cmd.ExecuteNonQueryAsync();
    
    return Results.NoContent();
});

app.Run();