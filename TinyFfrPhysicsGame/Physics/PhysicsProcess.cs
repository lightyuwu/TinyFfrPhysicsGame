using System.Numerics;
using BepuPhysics;
using BepuPhysics.Collidables;
using BepuUtilities.Memory;

namespace TinyFfrPhysicsGame.Physics;

public class PhysicsProcess : IDisposable
{
    private BufferPool _bufferPool;
    private Simulation _simulation;
    
    private List<RigidBody> _rigidBodies = new();
    
    public PhysicsProcess()
    {
        _bufferPool = new BufferPool();
        _simulation = Simulation.Create(
            _bufferPool,
            new NarrowPhaseCallbacks(),
            new PoseIntegratorCallbacks { Gravity = new Vector3(0, -9.81f, 0) },
            new SolveDescription(velocityIterationCount: 8, substepCount: 1)
            );
    }

    public void AddFixedBody(FixedBody fixedBody)
    {
        fixedBody.BepuIndex = _simulation.Shapes.Add((Box)fixedBody.BepuShape); // TODO: Unfix from box!
        _simulation.Statics.Add(new StaticDescription(
            fixedBody.Position,
            fixedBody.Orientation,
            fixedBody.BepuIndex
        ));
    }

    public void AddRigidBody(RigidBody rigidBody)
    {
        rigidBody.BepuIndex = _simulation.Shapes.Add((Box)rigidBody.BepuShape); // TODO: Unfix from box!

        rigidBody.BepuHandle = _simulation.Bodies.Add(
            BodyDescription.CreateDynamic(
                rigidBody.Position,
                rigidBody.Inertia,
                new CollidableDescription(rigidBody.BepuIndex),
                new BodyActivityDescription(0.01f)
            )
        );
        
        _rigidBodies.Add(rigidBody);
    }

    public void Step(float deltaTime)
    {
        _simulation.Timestep(deltaTime);

        foreach (var body in _rigidBodies)
        {
            var reference = _simulation.Bodies[body.BepuHandle];

            body.Position = reference.Pose.Position;
            body.Orientation = reference.Pose.Orientation;
        }
    }

    public void Dispose()
    {
        _rigidBodies.Clear();
        _bufferPool.Clear();
        
        _simulation.Dispose();
    }
}
