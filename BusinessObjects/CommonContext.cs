namespace SpecFlowProject.BusinessObjects
{
    public class CommonContext
    {
        public string Description { get; set; } = "";
        public string Price { get; set; } = "";
        public string UPC { get; set; } = "";
        public string MfgName { get; set; } = "";
        public string OwnedGLCode { get; set; }
        public string BrandName { get; set; } = "";
        public string CasePackUnits { get; set; } = "";
        public string UNSPSC { get; set; } = "";
        private string folderName = "Owned Folder";
        public string MfgNumber { get; set; } = "";
        public string Weight { get; set; } = "";
        public string UOM { get; set; } = ""; 
        public string OwnedFolderName
        {
            get { return folderName; }
            set { folderName = value; }
        }    
    }
}