namespace JobPortal.Application.DTOs.File
{
    public class FileResponseDto
    {
        public int Id { get; set; }
        public byte[] Content { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
    }
}
