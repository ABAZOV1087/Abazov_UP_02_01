namespace AbazovBicycleDriveApp
{
    public class Core
    {
        public static AbazovBicycleDriveDBEntities Context = new AbazovBicycleDriveDBEntities();
        public static User CurrentUser { get; set; }
    }
}