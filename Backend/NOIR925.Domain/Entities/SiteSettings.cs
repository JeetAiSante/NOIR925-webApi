namespace NOIR925.Domain.Entities
{
    public class SiteSetting
    {
        public int SiteSettingId { get; set; }
        public string SiteName { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;
        public string? WhatsAppNumber { get; set; }
        public string? InstagramUrl { get; set; }
        public bool CODEnabled { get; set; }
    }
}
