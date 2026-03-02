namespace GaleriaDeFotos.Models
{
    public class SummaryAlbum
    {
        public int AlbumId {get;set;}
        public int TotalPhotos {get;set;}
        public List<string>SamplesPhotos {get;set;} = new();
        public string FirtsPhoto { get; set; } = string.Empty;
    }
}

