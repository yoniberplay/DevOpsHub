using Azure.Identity;

namespace DevOpsHub.Server.Security;

/// <summary>
/// Extensiones para integrar gestores de secretos en la configuración de ASP.NET Core.
/// Soporta: Variables de entorno, Azure Key Vault y archivos .env locales.
/// </summary>
public static class SecretManagerExtensions
{
    /// <summary>
    /// Configura los proveedores de secretos según el entorno.
    /// - Desarrollo: lee de variables de entorno y archivo .env local
    /// - Producción: lee de Azure Key Vault y variables de entorno del hosting
    /// </summary>
    public static WebApplicationBuilder AddSecretManagement(this WebApplicationBuilder builder)
    {
        // 1. Cargar archivo .env en desarrollo (si existe)
        if (builder.Environment.IsDevelopment())
        {
            var envPath = Path.Combine(builder.Environment.ContentRootPath, ".env");
            if (File.Exists(envPath))
            {
                LoadEnvFile(envPath);
                Console.WriteLine("[Secretos] Archivo .env cargado para desarrollo.");
            }
        }

        // 2. Integrar Azure Key Vault en producción/staging
        var vaultUri = Environment.GetEnvironmentVariable("AZURE_KEYVAULT_URI");
        if (!string.IsNullOrEmpty(vaultUri))
        {
            builder.Configuration.AddAzureKeyVault(
                new Uri(vaultUri),
                new DefaultAzureCredential());
            Console.WriteLine($"[Secretos] Azure Key Vault conectado: {vaultUri}");
        }

        // 3. Las variables de entorno siempre tienen prioridad máxima
        builder.Configuration.AddEnvironmentVariables(prefix: "DEVOPSHUB_");

        return builder;
    }

    /// <summary>
    /// Lee un archivo .env y carga sus valores como variables de entorno del proceso.
    /// Solo se usa en desarrollo local; en producción los secretos vienen de Key Vault.
    /// </summary>
    private static void LoadEnvFile(string path)
    {
        foreach (var line in File.ReadAllLines(path))
        {
            var trimmed = line.Trim();
            if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith('#'))
                continue;

            var separatorIndex = trimmed.IndexOf('=');
            if (separatorIndex <= 0) continue;

            var key = trimmed[..separatorIndex].Trim();
            var value = trimmed[(separatorIndex + 1)..].Trim().Trim('"');

            // No sobrescribir variables ya definidas en el sistema
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(key)))
            {
                Environment.SetEnvironmentVariable(key, value);
            }
        }
    }
}
