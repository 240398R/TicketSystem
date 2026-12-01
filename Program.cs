using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using TicketSystem.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(options =>
{
    // Require login for all application pages.
    options.Conventions.AuthorizeFolder("/");

    // These pages are accessible without login.
    options.Conventions.AllowAnonymousToPage("/Login");
    options.Conventions.AllowAnonymousToPage("/Register");
    options.Conventions.AllowAnonymousToPage("/Error");
    options.Conventions.AllowAnonymousToPage("/Privacy");
})
.AddMvcOptions(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.AccessDeniedPath = "/Login";

        options.Cookie.Name = "DTicket.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

builder.Services.AddDbContext<TicketDbContext>(options =>
    options.UseSqlite("Data Source=tickets.db"));

var app = builder.Build();

// Initialize the existing database and safely add missing ticket columns.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TicketDbContext>();

    db.Database.EnsureCreated();

    db.Database.ExecuteSqlRaw("""
        CREATE TABLE IF NOT EXISTS TicketComments (
            Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
            TicketId INTEGER NOT NULL,
            Message TEXT NOT NULL,
            AuthorName TEXT NOT NULL,
            CreatedAt TEXT NOT NULL,
            FOREIGN KEY (TicketId) REFERENCES Tickets (Id) ON DELETE CASCADE
        );
        """);

    db.Database.ExecuteSqlRaw("""
        CREATE TABLE IF NOT EXISTS TicketActivities (
            Id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
            TicketId INTEGER NOT NULL,
            ActivityType TEXT NOT NULL,
            Description TEXT NOT NULL,
            PerformedBy TEXT NOT NULL,
            CreatedAt TEXT NOT NULL,
            FOREIGN KEY (TicketId) REFERENCES Tickets (Id) ON DELETE CASCADE
        );
        """);

    db.Database.ExecuteSqlRaw("""
        CREATE INDEX IF NOT EXISTS IX_TicketComments_TicketId
        ON TicketComments (TicketId);
        """);

    db.Database.ExecuteSqlRaw("""
        CREATE INDEX IF NOT EXISTS IX_TicketActivities_TicketId
        ON TicketActivities (TicketId);
        """);

    // Enforce unique email addresses, ignoring letter case.
    db.Database.ExecuteSqlRaw("""
        CREATE UNIQUE INDEX IF NOT EXISTS IX_Users_Email
        ON Users (Email COLLATE NOCASE);
        """);

    var connection = db.Database.GetDbConnection();
    connection.Open();

    try
    {
        var existingColumns = new HashSet<string>();

        using (var command = connection.CreateCommand())
        {
            command.CommandText = "PRAGMA table_info('Tickets');";

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    existingColumns.Add(reader.GetString(1));
                }
            }
        }

        var newColumns = new Dictionary<string, string>
        {
            ["Priority"] = "TEXT NOT NULL DEFAULT 'Medium'",
            ["FullName"] = "TEXT NOT NULL DEFAULT ''",
            ["EmployeeId"] = "TEXT NOT NULL DEFAULT ''",
            ["Department"] = "TEXT NOT NULL DEFAULT ''",
            ["Email"] = "TEXT NOT NULL DEFAULT ''",
            ["Category"] = "TEXT NOT NULL DEFAULT ''",
            ["IncidentDate"] = "TEXT NULL",
            ["SelectedAssets"] = "TEXT NOT NULL DEFAULT ''",
            ["OtherAsset"] = "TEXT NOT NULL DEFAULT ''",
            ["UploadedFiles"] = "TEXT NOT NULL DEFAULT ''"
        };

        foreach (var column in newColumns)
        {
            if (!existingColumns.Contains(column.Key))
            {
                using var command = connection.CreateCommand();
                command.CommandText =
                    $"ALTER TABLE Tickets ADD COLUMN \"{column.Key}\" {column.Value};";

                command.ExecuteNonQuery();
            }
        }
    }
    finally
    {
        connection.Close();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();

// Temporary authentication diagnostics.
app.Use(async (context, next) =>
{
    var logger = context.RequestServices
        .GetRequiredService<ILogger<Program>>();

    logger.LogInformation(
        "AUTH CHECK: Method={Method}, Path={Path}, Authenticated={Authenticated}, CookiePresent={CookiePresent}",
        context.Request.Method,
        context.Request.Path,
        context.User.Identity?.IsAuthenticated ?? false,
        context.Request.Cookies.ContainsKey("DTicket.Auth")
    );

    await next();
});

app.UseAuthorization();
app.MapStaticAssets();

// FIXED: logged-in users go to the Dashboard, everyone else to Login.
app.MapGet("/", (HttpContext context) =>
    context.User.Identity?.IsAuthenticated == true
        ? Results.Redirect("/Dashboard")
        : Results.Redirect("/Login"));

app.MapRazorPages();

app.Run();