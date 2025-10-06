using System;
using System.Collections.Generic;

public class Note
{
    public long Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    //public List <string> Tags { get; set; }
    public DateTime Created { get; set; } = DateTime.Now;
}