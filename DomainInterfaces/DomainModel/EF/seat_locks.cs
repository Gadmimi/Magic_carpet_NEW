namespace DomainModel.EF
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("public.seat_locks")]
    public partial class seat_locks
    {
        [Key]
        public int id_seat_lock { get; set; }
        public int id_flights { get; set; }
        public int id_seats { get; set; }
        public int id_users { get; set; }
        public DateTime locked_at { get; set; }
    }
}