namespace DomainModel.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("public.airports")]
    public partial class airports
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public airports()
        {
            flights = new HashSet<flights>();
            flights1 = new HashSet<flights>();
        }

        [Key]
        public int id_airports { get; set; }

        [Required]
        [StringLength(10)]
        public string airport_code { get; set; }

        [Required]
        [StringLength(150)]
        public string airport_name { get; set; }

        [Required]
        [StringLength(100)]
        public string city { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<flights> flights { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<flights> flights1 { get; set; }
    }
}
