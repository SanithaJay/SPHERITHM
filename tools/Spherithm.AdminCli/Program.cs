using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Spherithm.Application.Users.Commands;
using Spherithm.Infrastructure;

var configuration = new ConfigurationBuilder()
    .AddUserSecrets(typeof(Program).Assembly)
    .Build();

var connectionString =
    configuration.GetConnectionString("SpherithmDatabase");

if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.Error.WriteLine(
        "Database configuration is missing. Configure the existing API user secret.");
    return 1;
}

Console.WriteLine("SPHERITHM - Initial Administrator Provisioning");
Console.WriteLine("-----------------------------------------------");

Console.Write("Administrator email: ");
var email = Console.ReadLine();

Console.Write("Display name: ");
var displayName = Console.ReadLine();

Console.Write("Password (minimum 12 characters): ");
var password = ReadPassword();

Console.Write("\nConfirm password: ");
var confirmation = ReadPassword();

Console.WriteLine();

if (!string.Equals(password, confirmation, StringComparison.Ordinal))
{
    Console.Error.WriteLine("Passwords do not match.");
    return 1;
}

if (password.Length < 12)
{
    Console.Error.WriteLine(
        "Password must contain at least 12 characters.");
    return 1;
}

Console.Write(
    "Type CREATE to provision the initial administrator: ");

if (!string.Equals(
        Console.ReadLine(),
        "CREATE",
        StringComparison.Ordinal))
{
    Console.WriteLine("Provisioning cancelled.");
    return 1;
}

var services = new ServiceCollection();

services.AddInfrastructure(configuration);
services.AddScoped<ProvisionInitialAdministratorHandler>();

try
{
    await using var provider = services.BuildServiceProvider();
    await using var scope = provider.CreateAsyncScope();

    var handler = scope.ServiceProvider
        .GetRequiredService<ProvisionInitialAdministratorHandler>();

    var created = await handler.HandleAsync(
        email ?? string.Empty,
        displayName ?? string.Empty,
        password);

    if (!created)
    {
        Console.Error.WriteLine(
            "Provisioning refused: the users table already contains an account.");
        return 1;
    }

    Console.WriteLine(
        "Initial Platform Administrator created successfully.");
    Console.WriteLine("Password stored as a password hash.");

    return 0;
}
catch (Exception exception)
{
    Console.Error.WriteLine("Administrator provisioning failed.");
    Console.Error.WriteLine(
        $"Error type: {exception.GetType().Name}");
    Console.Error.WriteLine(
        $"Diagnostic: {exception.Message}");

    return 1;
}
finally
{
    password = string.Empty;
    confirmation = string.Empty;
}

static string ReadPassword()
{
    var password = new System.Text.StringBuilder();

    while (true)
    {
        var key = Console.ReadKey(intercept: true);

        if (key.Key == ConsoleKey.Enter)
            break;

        if (key.Key == ConsoleKey.Backspace)
        {
            if (password.Length > 0)
                password.Length--;

            continue;
        }

        if (!char.IsControl(key.KeyChar))
            password.Append(key.KeyChar);
    }

    return password.ToString();
}
