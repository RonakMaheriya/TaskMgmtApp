namespace TaskMgmtApp.ViewModels
{
    public class UserVm
    {
        public string Id { get; set; }  // null for create
        public string UserName { get; set; }
        public string Email { get; set; }
        public IFormFile ProfilePhoto { get; set; } // uploaded file
        public string ExistingProfilePhotoPath { get; set; } // used in edit
    }
}
