using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASP26113001.Models;

public partial class Driver
{
    [Key]
    [Column("DriverID")]
    public int Id { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [StringLength(100)]
    public string LastTeam { get; set; } = null!;

    public int Age { get; set; }

    public int WorldChampionshipTitles { get; set; }
}
