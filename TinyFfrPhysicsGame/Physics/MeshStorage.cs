using Egodystonic.TinyFFR;
using Egodystonic.TinyFFR.Assets.Meshes;
using TinyFfrPhysicsGame.Base;

namespace TinyFfrPhysicsGame.Physics;

public static class MeshStorage
{
    private static readonly Dictionary<IConvexShape, Mesh> Meshes = new();

    public static Mesh Retrieve(GameWindow game, IConvexShape shape)
    {
        if (!Meshes.ContainsKey(shape))
            Meshes[shape] = game.MeshBuilder.CreateCuboid(Cuboid.UnitCube);
        return Meshes[shape];
    }
}