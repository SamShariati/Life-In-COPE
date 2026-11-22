using UnityEngine;

public class AnnoyPlayerConditions : BossBTNode
{

    public override NodeState Evaluate(BossManager agent)
    {
        //NodeState can never be failure in this condition node.

        if (!agent.BB.Complain.isCurrAnnoyingPlayer)
        {
            agent.BB.Complain.isCurrAnnoyingPlayer = true;
            return NodeState.SUCCESS;
        }
        else if (agent.BB.Complain.isCurrAnnoyingPlayer)
        {
            return NodeState.SUCCESS;
        }
        return NodeState.FAILURE;
    }
}
