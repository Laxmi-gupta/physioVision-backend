namespace PhysioVisionAPI.Models
{
    public class Patient
    {
        public string PatientName { get; set; }

        public int Age { get; set; }

        public string Gender { get; set; }

        public string MobileNo { get; set; }

        public string Address { get; set; }
        public string Email { get; set; }
        //public string Opd_name { get; set; }

        public string RefferedBy { get; set; }



    }

    public class editPatientDetails
    {
        public string patient_id { get; set; }
        public string patient_name { get; set; }
        public int age { get; set; }
        public string gender { get; set; }
        public string reffered_by { get; set; }
        public string mobile_no { get; set; }
        public bool attendance { get; set; }
        public int modified_by { get; set; }
    }
}
