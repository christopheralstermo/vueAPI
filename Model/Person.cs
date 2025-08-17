using System.Data.Common;

namespace VueAPI.Model;

public class Person
{
    public int Id { get; set; }
    public string Navn { get; set; }
    public string Kallenavn { get; set; }
    public string Stedsnavn { get; set; }
    public int Alder { get; set; }
    public string Humør { get; set; }
    public string Slagord { get; set; }
    
}