namespace DomainModel.EF
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("public.tickets")]
    public partial class tickets
    {
        [Key]
        public int id_tickets { get; set; }

        public int id_flights { get; set; }

        public int id_passengers { get; set; }

        public int id_users { get; set; }

        public int id_seats { get; set; }

        public decimal final_price { get; set; }

        public DateTime? purchase_date { get; set; }

        public virtual flights flights { get; set; }

        public virtual passengers passengers { get; set; }

        public virtual seats seats { get; set; }

        public virtual users users { get; set; }
    }
}
