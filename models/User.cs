using System;

public class User
{
    public Guid id { get; set; }
    public string Name {  get; set; }
    public string Password { get; set; }
    public string Email { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
}
