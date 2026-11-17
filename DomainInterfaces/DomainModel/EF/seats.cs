namespace DomainModel.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("public.seats")]
    public partial class seats
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public seats()
        {
            tickets = new HashSet<tickets>();
        }

        [Key]
        public int id_seats { get; set; }

        public int id_aircraft_types { get; set; }

        [Required]
        [StringLength(10)]
        public string seat_number { get; set; }

        [Required]
        [StringLength(50)]
        public string class_type { get; set; }

        public decimal? extra_fee { get; set; }

        public virtual aircraft_types aircraft_types { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<tickets> tickets { get; set; }
    }
}
