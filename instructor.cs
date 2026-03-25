class Instructor
{
  public int id { get; set; }
  public string grado { get; set; }="";
  public string nombre { get; set; }="";
  public string apellido { get; set; }="";
  public string dni { get; set; }="";
  public virtual void Mostrardatosi()
    {
        Console.WriteLine($"id:{id}/grado:{grado}/nombre:{nombre}/apellido:{apellido}/dni:{dni}");
    }
    public virtual void presentarsei()
    {
        Console.WriteLine(" SOY INSTRUCTOR");
    }
  
  
}