namespace System;

partial struct Unit
{
    public bool Equals(Unit other) => true;

    public override int GetHashCode() => default;
}
