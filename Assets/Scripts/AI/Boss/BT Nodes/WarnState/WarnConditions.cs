using System.Collections.Generic;
using UnityEngine;

public class WarnConditions : BossBTNode
{

    public override NodeState Evaluate(BossManager agent)
    {
        
        if (StateConditions(agent))
        {
            if (!ChooseWarnDialogue(agent))
            {
                return NodeState.FAILURE;
            }
  
            agent.Functions.WarnStateResetFlags();
            agent.BB.StoreNav.reachedPlayerDestination = false;
            agent.BB.Warn.stateActivated = true;
            agent.navigation.speed = agent.runSpeed;

            return NodeState.SUCCESS;

        }
        else if (agent.BB.Warn.stateActivated && !PlayerState.Instance.currentlyBeingFollowed)
        {
            return NodeState.SUCCESS;
        }
        else if (agent.BB.Warn.isCurrWarningPlayer)
        {
            return NodeState.SUCCESS;
        }
        else
        {
            agent.BB.Warn.stateActivated = false;
            return NodeState.FAILURE;
        }
        
    }

    private bool StateConditions(BossManager agent)
    {

        if (agent.BB.Warn.stateAllowed && !agent.BB.Warn.stateActivated && !PlayerState.Instance.currentlyBeingFollowed)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private bool ChooseWarnDialogue(BossManager agent)
    {
        //if (AllWarnFlagsSet(agent))
        //{
        //    ResetWarnFlags(agent);
        //}
        List<string> typeList = GetAvailableWarningDialogue(agent);

        if (typeList.Count == 0)
            return false;

        string chosen = typeList[Random.Range(0, typeList.Count)];
        agent.BB.Warn.chosenDialogue = chosen;
        return true;
    }

    private List<string> GetAvailableWarningDialogue(BossManager agent)
    {
        var tracker = BossDataTracker.Instance;
        List<string> list = new List<string>();

        if (tracker.nrTrashOnGround >= agent.trashOnFloorWarnLimit && !agent.BB.Warn.warnedAboutTrash)
            list.Add("trash");
        if (tracker.nrTimesBossGotHit >= agent.hitBossWarnLimit && !agent.BB.Warn.warnedAboutBossHits)
            list.Add("hitBoss");
        if (tracker.nrTimesCustomersGotHit >= agent.hitCustomersWarnLimit && !agent.BB.Warn.warnedAboutCustomerHits)
            list.Add("hitCustomers");

        return list;
    }

    private void ResetWarnFlags(BossManager agent)
    {
        agent.BB.Warn.warnedAboutBossHits = false;
        agent.BB.Warn.warnedAboutCustomerHits = false;
        agent.BB.Warn.warnedAboutTrash = false;
    }

    private bool AllWarnFlagsSet(BossManager agent)
    {
        if (agent.BB.Warn.warnedAboutBossHits && agent.BB.Warn.warnedAboutCustomerHits && agent.BB.Warn.warnedAboutTrash)
        {
            return true;
        }
        else
        {
            return false;
        }

    }
}
