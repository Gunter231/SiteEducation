namespace SiteEducation.Models
{
    public record Product(int Id, string Name, decimal Cost, string? Description)
    {
        public string PhotoPath { get; set; } = "/img/email.png";
        public override string ToString()
        {
            return $"{Id}{Environment.NewLine}{Name}{Environment.NewLine}{Cost:c}";
        }
    }   

}
