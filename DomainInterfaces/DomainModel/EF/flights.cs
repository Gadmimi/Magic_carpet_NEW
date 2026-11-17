namespace DomainModel.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("public.flights")]
    public partial class flights
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public flights()
        {
            tickets = new HashSet<tickets>();
        }

        [Key]
        public int id_flights { get; set; }

        public int id_departure_airport { get; set; }

        public int id_arrival_airport { get; set; }

        public int id_aircrafts { get; set; }

        public DateTime departure_time { get; set; }

        public DateTime arrival_time { get; set; }

        [Required]
        [StringLength(50)]
        public string status { get; set; }

        public decimal base_price { get; set; }

        public virtual aircrafts aircrafts { get; set; }

        public virtual airports airports { get; set; }

        public virtual airports airports1 { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<tickets> tickets { get; set; }
    }
}
