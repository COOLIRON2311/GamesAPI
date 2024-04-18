namespace GamesApi.Models;

public partial class User
{
    public int Id { get; set;}
    public required string Name { get; set;}
    public required string Password { get; set;}
    public required string Role { get; set;}

    public override string ToString()
    {
        return $"User(Id = {Id}, Name={Name}, Role={Role})";
    }
}
