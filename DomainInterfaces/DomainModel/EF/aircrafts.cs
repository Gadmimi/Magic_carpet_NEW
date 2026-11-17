namespace DomainModel.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("public.aircrafts")]
    public partial class aircrafts
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public aircrafts()
        {
            flights = new HashSet<flights>();
        }

        [Key]
        public int id_aircrafts { get; set; }

        public int id_aircraft_types { get; set; }

        [Required]
        [StringLength(50)]
        public string board_number { get; set; }

        public virtual aircraft_types aircraft_types { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<flights> flights { get; set; }
    }
}
