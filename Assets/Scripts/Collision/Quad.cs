using System.Collections.Generic;

public class Quad
{
    public Quad parent;

    public Quad NWChild, NEChild, SWChild, SEChild;

    private List<Collider> _colliders;
}