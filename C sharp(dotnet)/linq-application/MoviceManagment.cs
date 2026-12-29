class Actors
{
    public string ActorName { get; set; } = "";
    public string CoActorName { get; set; } = "";

}

class Movie
{
    public Actors ActorsDetails { set; get; }
    public string Title { set; get; } = "";
    public double Rating { set; get; }
    public string Genre { set; get; } = "";
}