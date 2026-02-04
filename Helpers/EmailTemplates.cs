namespace PhysioVisionAPI.Helpers
{
    
        public static class EmailTemplates
        {
            public static string LoginOtp(int otp)
            {
                return $@"
        <h3>Physio Login Verification</h3>
        <p>Your OTP is <b>{otp}</b></p>";
            }

            public static string RoleAssigned(string name, string role)
            {
                return $@"
        <h3>Role Assigned</h3>
        <p>Hello <b>{name}</b>,</p>
        <p>You are assigned as <b>{role}</b>.</p>";
            }

            public static string DoctorAssigned(string name, string opdName, string opdId)
            {
                return $@"
        <h3>Doctor Account Created</h3>
        <p>Hello Dr. <b>{name}</b>,</p>
        <p>OPD: <b>{opdName}</b> (ID: {opdId})</p>";
            }

            public static string AdminCreated(string adminName, string companyName)
            {
                return $@"
        <p>Hello <b>{adminName}</b>,</p>
        <p>You are admin for <b>{companyName}</b>.</p>";
            }
        }
    }

