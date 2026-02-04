namespace PhysioVisionAPI.Models
{
    public class CompanyMaster
    {
        public required string company_name { get; set; }
        public required string company_email { get; set; }
        public required string company_contact { get; set; }
        public required string company_address { get; set; }
        public required string company_pincode { get; set; }
        public required string company_state { get; set; }
        public required string company_city { get; set; }   
        public required string admin_name { get; set; }
        public required string admin_email { get; set; }
        public required string admin_contactNo { get; set; }
        public string? created_by { get; set; }
        public string? modified_by { get; set; }
    }

    public class updateCompany
    {
        public int company_id { get; set; } 
        public string company_name { get; set; }
        public string company_email { get; set; }
        public string company_address { get; set; }
        public string company_contact { get; set; }
        public string company_pincode { get; set; }
        public string company_state { get; set; }
        public string company_city { get; set; }
        public int modified_by { get; set; }

    }

    public class deleteCompany
    {
        public int company_id { get; set; }
        public string modified_by { get; set; }
    }

}
