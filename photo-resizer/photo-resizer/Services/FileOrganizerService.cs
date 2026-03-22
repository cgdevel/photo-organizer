namespace photo_resizer.Services
{
    public class FileOrganizerService
    {
        public void SaveToCategory(string sourceFile, string outputRoot, string category, bool copyInsteadOfMove)
        {
            string categoryFolder = Path.Combine(outputRoot, category);
            Directory.CreateDirectory(categoryFolder);

            string destinationFile = Path.Combine(categoryFolder, Path.GetFileName(sourceFile));

            if (copyInsteadOfMove)
            {
                File.Copy(sourceFile, destinationFile, true);
            }
            else
            {
                if (File.Exists(destinationFile))
                    File.Delete(destinationFile);

                File.Move(sourceFile, destinationFile);
            }
        }
    }
}
