using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FurdujCsenge_WebAPI.Models
{
    public class Szerzodes
    {
       public int Id { get; set; }
       public string SzerzodesSzam { get; set; }
       public bool IgazgatoJovahagyta { get; set; }
       public string SzerzodesTargya { get; set; }
       public int? PartnerId { get; set; }
       [ForeignKey("PartnerId")]
       [JsonIgnore]

       public Partner? Partner { get; set; }
    }
}
