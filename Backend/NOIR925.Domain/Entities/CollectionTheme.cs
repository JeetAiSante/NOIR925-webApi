namespace NOIR925.Domain.Entities
{
    public class CollectionTheme
    {
        public int ThemeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Collection> Collections { get; set; } = new List<Collection>();
    }
}
