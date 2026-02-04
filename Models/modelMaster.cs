namespace PhysioVisionAPI.Models
{
    public class modelMaster
    {
        public string name { get; set; }
        public float x { get; set; }
        public float y { get; set; }
        public float z { get; set; }
    }

    public class diagnosisMaster
    {
        public string diagnosis { get; set; }
        public string prescription { get; set; }
        public string patientId { get; set; }
        public int body_partId { get; set; }

    }

    public class editTreatmentRow
    {
        public int diagnosis_id { get; set; }
        public string diagnosis { get; set; }
        public string prescription { get; set; }
    }
}
