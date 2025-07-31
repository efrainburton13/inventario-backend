
public class CreateUserDto
{
  public required string UserName { get; set; }
  public required string Name { get; set; }
  public required string LastName { get; set; }
  public required string Password { get; set; }
  public string UserType { get; set; } = "Client";
}