using midterm.Models;

namespace midterm.Data
{
    // ლოკალური სია - მონაცემთა წყარო
    public static class UserRepository
    {
        public static readonly List<User> Users = new()
        {
            new User
            {
                Username = "anna",
                Password = "1234",
                FullName = "Anna Carolina",
                Email = "Annacarolina@Gmail.Com",
                DateOfBirth = null,
                Bio = null,
                Disability = "None",
                AccessibilityNeeds = null,
                Gender = null,
                MobileNumber = null,
                EmergencyContact = null,
                Address = null
            },
            new User
            {
                Username = "davit",
                Password = "davit123",
                FullName = "Davit Kurcadze",
                Email = "davit.kurcadze@gau.edu.ge",
                DateOfBirth = "12 May 2003",
                Bio = "Student at GAU",
                Disability = "None",
                AccessibilityNeeds = "None",
                Gender = "Male",
                MobileNumber = "+995 555 12 34 56",
                EmergencyContact = "Nino Kurcadze, +995 599 65 43 21",
                Address = "Tbilisi, Georgia"
            },
            new User
            {
                Username = "nino",
                Password = "nino123",
                FullName = "Nino Beridze",
                Email = "nino.beridze@gmail.com",
                DateOfBirth = "03 September 2001",
                Bio = "Travel lover",
                Disability = "None",
                AccessibilityNeeds = "Wheelchair access",
                Gender = "Female",
                MobileNumber = "+995 577 98 76 54",
                EmergencyContact = null,
                Address = "Batumi, Georgia"
            }
        };

        public static User? Find(string username, string password) =>
            Users.FirstOrDefault(u => u.Username == username && u.Password == password);

        public static User? FindByUsername(string username) =>
            Users.FirstOrDefault(u => u.Username == username);
    }
}
