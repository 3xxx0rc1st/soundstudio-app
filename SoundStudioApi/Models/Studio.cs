using System.Collections.Generic;

namespace SoundStudioApi.Models
{
    public class Studio
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Address { get; set; }
        public string? Phone { get; set; }
    }
}