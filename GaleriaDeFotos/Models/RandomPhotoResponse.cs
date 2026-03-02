namespace GaleriaDeFotos.Models
{

public class RandomPhotoResponse
{
    public int Id {get; set;}
    public string Title {get; set; } =string.Empty;
    public int AlbumId {get; set;}
    public string CompleteUrl {get; set; }= string.Empty;
    public string Miniature {get; set; } = string.Empty;
}
}