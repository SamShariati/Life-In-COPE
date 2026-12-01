using UnityEngine;

public class ScreamConditions : BossBTNode
{
    public override NodeState Evaluate(BossManager agent)
    {
        return NodeState.SUCCESS;
    }
}
