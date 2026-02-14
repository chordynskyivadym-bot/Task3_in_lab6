namespace Task3_in_lab6;

public abstract class Artifact
{
    private int id;

    public Artifact(int id)
    {
        this.id = id;
    }

    public abstract void Identify();
}