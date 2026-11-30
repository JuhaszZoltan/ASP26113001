using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASP26113001.Models;

public class DriverDTO
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? LastTeam { get; set; }
    public int Age { get; set; }
    public int WorldChampionshipTitles { get; set; }
}
