using System.Numerics;
using BepuPhysics;
using BepuUtilities;

namespace TinyFfrPhysicsGame;

// Define gravity and velocity integration
struct PoseIntegratorCallbacks : IPoseIntegratorCallbacks
{
    public Vector3 Gravity { get; init; }
    private Vector3Wide _gravityWideDt;

    public AngularIntegrationMode AngularIntegrationMode => AngularIntegrationMode.Nonconserving;
    public bool AllowSubstepsForUnconstrainedBodies => false;
    public bool IntegrateVelocityForKinematics => false;

    public void Initialize(Simulation simulation) { }

    public void PrepareForIntegration(float dt)
    {
        _gravityWideDt = Vector3Wide.Broadcast(Gravity * dt);
    }

    public void IntegrateVelocity(Vector<int> bodyIndices, Vector3Wide position, QuaternionWide orientation, BodyInertiaWide localInertia, Vector<int> integrationMask, int workerIndex, Vector<float> dt, ref BodyVelocityWide velocity)
    {
        velocity.Linear += _gravityWideDt;
    }

    public void Dispose() { }
}