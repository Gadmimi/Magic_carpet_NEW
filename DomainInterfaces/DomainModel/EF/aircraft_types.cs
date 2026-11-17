namespace DomainModel.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("public.aircraft_types")]
    public partial class aircraft_types
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public aircraft_types()
        {
            aircrafts = new HashSet<aircrafts>();
            seats = new HashSet<seats>();
        }

        [Key]
        public int id_aircraft_types { get; set; }

        [Required]
        [StringLength(100)]
        public string name_of_aircraft_types { get; set; }

        public int count_of_seats { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<aircrafts> aircrafts { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<seats> seats { get; set; }
    }
}
