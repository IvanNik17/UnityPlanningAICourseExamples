using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PerformBackflip", story: "[Target] performs a backflip", category: "Action", id: "6ae72946707cc25e7384067458d64561")]
public partial class PerformBackflipAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> Speed = new BlackboardVariable<float>(100);

    private float rotationAngle;

    protected override Status OnStart()
    {
        if (Target == null) return Status.Failure;

        rotationAngle = 0;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        while (rotationAngle < 360)
        {
            rotationAngle += Time.deltaTime * Speed;
            Target.Value.transform.rotation = Quaternion.Euler(0, 0, rotationAngle);
            return Status.Running;
        }


        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

