using System.Numerics;
using BepuPhysics.Collidables;
using Egodystonic.TinyFFR;
using Egodystonic.TinyFFR.World;
using TinyFfrPhysicsGame.Base;
using IConvexShape = BepuPhysics.Collidables.IConvexShape;
using Mesh = Egodystonic.TinyFFR.Assets.Meshes.Mesh;

namespace TinyFfrPhysicsGame.Physics;

public class FixedBody : IDisposable
{
    private FixedBody(IConvexShape bepuShape)
    {
        BepuShape = bepuShape;
    }

    public IConvexShape BepuShape { get; }
    public Vector3 Position { get; set; }
    
    public Quaternion Orientation { get; set; }
    
    public TypedIndex BepuIndex { get; internal set; }

    public Mesh Mesh { get; init; }
    
    public ModelInstance Model { get; internal set; }
    
    public static FixedBody CreateBox(Vector3 position,
        Vector3 size,
        Quaternion orientation,
        PhysicsProcess process,
        GameWindow game)
    {
        var body = new FixedBody(
            new Box(width: size.X, height: size.Y, length: size.Z)
            )
        {
            Position = position,
            Orientation = orientation,
            Mesh = MeshStorage.Retrieve(game, Cuboid.UnitCube)
        };

        process.AddFixedBody(body);
        
        var model = game.ObjectBuilder.CreateModelInstance(body.Mesh);
        model.Scaling = Vect.FromVector3(size);
        body.Model = model;
        
        game.Scene.Add(body.Model);
        
        return body;
    }

    public void Update()
    {
        var model = Model;

        model.Position = Location.FromVector3(Position);
        model.SetRotationQuaternion(Orientation);

        Model = model;
    }

    public void Dispose()
    {
        Model.Dispose();
        Mesh.Dispose();
    }
}