namespace AdminDashboard.Helpers
{
    public class PictureSettings
    {
        public static string UploadImage(IFormFile file , string folderName)
        {

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images", folderName);
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
                
            var fileName = Guid.NewGuid() + file.FileName;
            var filePath = Path.Combine(folderPath, fileName);

            var stream = new FileStream(filePath, FileMode.Create);

            file.CopyTo(stream);

            return $"images/{folderName}/{fileName}";

        }


        public static void DeleteImage(string folderName , string fileName)
        {
            var fileNameImage = Path.GetFileName(fileName);


            var fullPath = Path.Combine(
              Directory.GetCurrentDirectory(),
              "wwwroot\\images",
              folderName,
              fileNameImage
          );
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }


        }




    }
}
