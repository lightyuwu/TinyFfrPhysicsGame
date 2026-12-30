using System.Numerics;
using BepuPhysics;
using BepuPhysics.Collidables;
using Egodystonic.TinyFFR;
using Egodystonic.TinyFFR.World;
using TinyFfrPhysicsGame.Base;
using IConvexShape = BepuPhysics.Collidables.IConvexShape;
using Mesh = Egodystonic.TinyFFR.Assets.Meshes.Mesh;

namespace TinyFfrPhysicsGame.Physics;

public class RigidBody
{
    private RigidBody(IConvexShape bepuShape)
    {
        BepuShape = bepuShape;
    }

    public IConvexShape BepuShape { get; }
    public Vector3 Position { get; set; }
    
    public Quaternion Orientation { get; set; }
    
    public TypedIndex BepuIndex { get; internal set; }
    
    public BodyInertia Inertia { get; private set; }
    public BodyHandle BepuHandle { get; internal set; }
    public Mesh Mesh { get; init; }
    
    public ModelInstance Model { get; internal set; }

    public static RigidBody CreateBox(
        Vector3 position,
        Vector3 size, 
        float mass,
        Quaternion orientation,
        PhysicsProcess process,
        GameWindow game)
    {
        var body = new RigidBody(
            new Box(width: size.X, height: size.Y, length: size.Z)
            )
        {
            Position = position,
            Orientation = orientation,
            Mesh = MeshStorage.Retrieve(game, Cuboid.UnitCube)
        };

        body.Inertia = body.BepuShape.ComputeInertia(mass);
        
        process.AddRigidBody(body);
        
        var model = game.ObjectBuilder.CreateModelInstance(body.Mesh);
        model.Scaling = Vect.FromVector3(size);
        model.SetDefaultMaterialBaseColor(Program.RandomColor());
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
}