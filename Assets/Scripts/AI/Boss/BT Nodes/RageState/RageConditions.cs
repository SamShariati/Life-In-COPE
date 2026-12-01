using System.Collections.Generic;
using UnityEngine;

public class RageConditions : BossBTNode
{
    
    public override NodeState Evaluate(BossManager agent)
    {

        if (StateConditions(agent))
        {
            if (!ChooseRageDialogue(agent))
            {
                return NodeState.FAILURE;
            }

            agent.BB.StoreNav.reachedPlayerDestination = false;
            agent.BB.Rage.stateActivated = true;
            agent.navigation.speed = agent.sprintSpeed;

            return NodeState.SUCCESS;
        }

        else if (agent.BB.Rage.stateActivated)
        {
            return NodeState.SUCCESS;
        }

        else
        {
            return NodeState.FAILURE;
        }
        
    }

    private bool StateConditions(BossManager agent)
    {
        if (agent.BB.Rage.stateAllowed && !agent.BB.Rage.stateActivated)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private bool ChooseRageDialogue(BossManager agent)
    {

        List<string> typeList = GetAvailableRageDialogues(agent);

        if (typeList.Count == 0)
            return false;

        string chosen = typeList[Random.Range(0, typeList.Count)];
        agent.BB.Rage.chosenDialogue = chosen;
        return true;
    }

    private List<string> GetAvailableRageDialogues(BossManager agent)
    {
        var tracker = BossDataTracker.Instance;
        List<string> list = new List<string>();

        if (tracker.nrTrashOnGround >= agent.trashOnFloorRageLimit)
            list.Add("trash");
        if (tracker.nrTimesBossGotHit >= agent.hitBossRageLimit)
            list.Add("hitBoss");
        if (tracker.nrTimesCustomersGotHit >= agent.hitCustomersRageLimit)
            list.Add("hitCustomers");
        if (tracker.customerInLineRageMeter >= agent.firstInLineRageLimit)
            list.Add("register");

        return list;
    }

}
