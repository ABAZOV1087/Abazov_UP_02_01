namespace AbazovToyStoreApp
{
    public class Core
    {
        public static ToyStoreDBEntities Context = new ToyStoreDBEntities();
        public static User CurrentUser { get; set; }
        public static bool IsEditWindowOpen { get; set; } = false;
    }
}
