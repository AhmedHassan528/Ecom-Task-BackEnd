namespace Authentication_With_JWT.Models.Auth
{
    public class AppUser : IdentityUser 
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public DateTime? LastLoginTime { get; set; }

    }
}
