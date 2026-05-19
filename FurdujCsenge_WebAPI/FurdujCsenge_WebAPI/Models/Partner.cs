using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FurdujCsenge_WebAPI.Models
{
    public class Partner
    {
        [Key]
        public int Id { get; set; }
        public string PartnerNev { get; set; }
        public string Email { get; set; }
        [JsonIgnore]
        public List<Szerzodes>? Szerzodesek { get; set; }
    }
}
