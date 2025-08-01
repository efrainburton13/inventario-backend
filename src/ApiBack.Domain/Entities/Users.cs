namespace ApiBack.Domain.Entities
{
  public class Users
  {

    public int UserId { get; set; }
    public required string UserName { get; set; }
    public required string Name { get; set; }
    public required string LastName { get; set; }
    public string? Password { get; set; }
    public string UserType { get; set; } = "Client";
    public ICollection<Products> Favorites { get; set; } = new List<Products>();
  }

}