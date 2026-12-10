namespace AbazovBuildingMaterialsApp
{
    public class Core
    {
        public static BuildingMaterialsDBEntities Context = new BuildingMaterialsDBEntities();
        public static User CurrentUser { get; set; }
        public static bool IsEditWindowOpen { get; set; } = false;
    }
}
