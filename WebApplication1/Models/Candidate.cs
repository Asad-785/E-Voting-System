using System.ComponentModel.DataAnnotations;

namespace EVotingSystem.Models
{
    public class Candidate
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string Party { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public string ImageUrl { get; set; }

        public int VoteCount { get; set; } = 0;

        public bool IsActive { get; set; } = true;
    }
}