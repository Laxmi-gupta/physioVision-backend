namespace PhysioVisionAPI.Models
{
    public class ConsultantDashboard
    {

        public string REG_ID { get; set; }
        public string CREATED_ON { get; set; }
    }
    public class UpdateReagisterPatient
    {
        public string patient_id { get; set; }
        public int opd_id { get; set; }
        public int ModifiedBy { get; set; }
    }

    public class PatientEdit
    {
        public string patient_id { get; set; }
        public string patientName { get ; set; }
        public string time { get; set; }
    }

    public class DeletePatient
    {
        public string patientId { get; set; }
        public int modifiedBy { get; set; }
    }

    

}
