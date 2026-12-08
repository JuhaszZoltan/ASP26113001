using System.ComponentModel.DataAnnotations;

namespace ASP26113001.Models;

public class DriverDTO
{
    [Required]
    public int DriverId { get; set; }

    [Required(ErrorMessage = "A név megadása kötelező.")]
    [StringLength(100, ErrorMessage = "A név legfeljebb 100 karakter lehet.")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Az utolsó csapat megadása kötelező.")]
    [StringLength(100, ErrorMessage = "A csapat neve legfeljebb 100 karakter lehet.")]
    public string? LastTeam { get; set; }

    [Range(16, 100, ErrorMessage = "Az életkor 16 és 100 között lehet.")]
    public int Age { get; set; }
    [Range(0, 20, ErrorMessage = "A világbajnoki címek száma 0 és 20 között lehet.")]
    public int WorldChampionshipTitles { get; set; }
}
