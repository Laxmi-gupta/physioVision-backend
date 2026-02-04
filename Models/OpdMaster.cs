namespace PhysioVisionAPI.Models
{
    public class OpdMaster
    {
        public int? opd_id { get; set; }
        public required string opd_name { get; set; }
        public required string opd_email { get; set; }
        public required string opd_contact { get; set; }
        public required string opd_address { get; set; }
        public string? created_by { get; set; }
        public int? modified_by { get; set; }
    }

    public class deleteOpdMaster
    {
        public int opd_id { get; set; }
        public int modified_by { get; set; }
    }
}
