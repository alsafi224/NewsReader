using System;

namespace NewsReaderApp.Models;

public class GuardianResponse
{
    public ResponseData Response { get; set; }
}

public class ResponseData
{
    public string Status { get; set; }
    public int Total { get; set; }
    public Article[] Results { get; set; }
}

public class Article
{
    public string Id { get; set; }
    public string Type { get; set; }
    public string SectionId { get; set; }
    public string SectionName { get; set; }
    public string WebPublicationDate { get; set; }
    public string WebTitle { get; set; }
    public string WebUrl { get; set; }
    public string ApiUrl { get; set; }
    public bool IsHosted { get; set; }
    public string PillarId { get; set; }
    public string PillarName { get; set; }
    
    // New Fields property to capture extra data like thumbnail
    public Fields Fields { get; set; }

    public DateTime PublishedDate => DateTime.TryParse(WebPublicationDate, out var date) ? date : DateTime.MinValue;
    
    // Helper to get image easily
    public string ThumbnailImage => !string.IsNullOrEmpty(Fields?.Thumbnail) 
        ? Fields.Thumbnail 
        : "https://via.placeholder.com/150"; // Fallback image
}

public class Fields
{
    public string Thumbnail { get; set; }
}
