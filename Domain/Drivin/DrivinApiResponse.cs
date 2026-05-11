namespace Domain.Drivin;

/// <summary>
/// Representa la respuesta de la API de Drivin al crear una orden
/// </summary>
public class DrivinApiResponse
{
    /// <summary>
    /// Indica si la operación fue exitosa
    /// </summary>
    public bool IsSuccess { get; set; }
    
    /// <summary>
    /// Mensaje de error o información adicional
    /// </summary>
    public string? Message { get; set; }
    
    /// <summary>
    /// Contenido completo de la respuesta como JsonElement para manejar estructuras dinámicas
    /// </summary>
    public System.Text.Json.JsonElement? ResponseData { get; set; }
    
    /// <summary>
    /// Código de estado HTTP de la respuesta
    /// </summary>
    public int? StatusCode { get; set; }
}
