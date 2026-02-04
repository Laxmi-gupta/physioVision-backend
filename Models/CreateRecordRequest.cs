namespace PhysioVisionAPI.Models
{
    public class CreateRecordRequest
    {
        public string UserName { get; set; }
        public string Email { get; set; }

        public string Contact { get; set; }

        public int age { get; set; }
        public string gender { get; set; }

        public int desgination { get; set; }

        public int? opd { get; set; }

    }


    public class editUserDetails
    {
        public string user_id {  get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }

        public string Contact { get; set; }

        public int age { get; set; }
        public string gender { get; set; }

        public int designation { get; set; }

        public int opd { get; set; }
        public int roleId { get; set; }
        public int modifiedBy { get; set; }

    }

    public class deleteUserDetails
    {
        public int user_id { get; set; }
    }

}
