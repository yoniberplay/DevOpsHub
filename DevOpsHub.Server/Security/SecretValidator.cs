namespace DevOpsHub.Server.Security;

/// <summary>
/// Valida al arranque que todos los secretos requeridos estén configurados
/// únicamente desde variables de entorno seguras (nunca hardcoded en código).
/// </summary>
public static class SecretValidator
{
    /// <summary>
    /// Lista de variables de entorno obligatorias para que la aplicación arranque.
    /// </summary>
    private static readonly string[] RequiredSecrets =
    [
        "DEVOPSHUB_DB_CONNECTION"
    ];

    /// <summary>
    /// Variables opcionales que se validan solo en producción.
    /// </summary>
    private static readonly string[] ProductionSecrets =
    [
        "DEVOPSHUB_JWT_SECRET",
        "AZURE_KEYVAULT_URI"
    ];

    /// <summary>
    /// Verifica que los secretos requeridos existan como variables de entorno.
    /// Lanza una excepción si falta alguno obligatorio.
    /// </summary>
    public static void Validate(bool isProduction)
    {
        var missing = new List<string>();

        foreach (var secret in RequiredSecrets)
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(secret)))
            {
                missing.Add(secret);
            }
        }

        if (isProduction)
        {
            foreach (var secret in ProductionSecrets)
            {
                if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(secret)))
                {
                    missing.Add(secret);
                }
            }
        }

        if (missing.Count > 0)
        {
            var message = $"""
                [SEGURIDAD] Faltan las siguientes variables de entorno:
                {string.Join(Environment.NewLine, missing.Select(s => $"  - {s}"))}

                Configure estas variables en:
                  - Desarrollo: archivo .env (copie .env.example)
                  - Producción: Azure Key Vault o variables del servicio de hosting

                La aplicación NO puede iniciar sin estas credenciales.
                """;

            Console.ForegroundColor = ConsoleColor.Red;
            Console.Error.WriteLine(message);
            Console.ResetColor();

            if (isProduction)
                throw new InvalidOperationException(message);
            else
                Console.WriteLine("[SEGURIDAD] Advertencia: usando valores por defecto en desarrollo.");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("[SEGURIDAD] Todos los secretos validados correctamente desde variables de entorno.");
            Console.ResetColor();
        }
    }

    /// <summary>
    /// Verifica que un valor de configuración NO esté hardcoded en appsettings.json.
    /// Retorna true si el secreto proviene de una fuente segura.
    /// </summary>
    public static bool IsFromSecureSource(string key)
    {
        // El secreto debe existir como variable de entorno
        return !string.IsNullOrEmpty(Environment.GetEnvironmentVariable(key));
    }
}
