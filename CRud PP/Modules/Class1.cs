using System.ComponentModel.DataAnnotations;

namespace CRud_PP.Modules
{
    public class Personnnn
    {
        public Personnnn() { }

        public Personnnn(string name, string lastName)
        {
            Name = name;
            LastName = lastName;
        }

        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string LastName { get; set; }

        public DateTime Birthday { get; set; }
    }
}
