using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class ComplainConditions : BossBTNode
{

    public override NodeState Evaluate(BossManager agent)
    {

        if (StateConditions(agent))
        {
            if (!ChooseComplainType(agent))
            {
                return NodeState.FAILURE;
            }

            agent.BB.Complain.stateActivated = true;
            agent.BB.StoreNav.reachedPlayerDestination = false;
            agent.navigation.speed = agent.walkSpeed;

            return NodeState.SUCCESS;
        }
        else if (agent.BB.Complain.stateActivated)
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

        if (agent.BB.Complain.stateAllowed && !agent.BB.Complain.stateActivated && agent.Functions.CheckComplainStateCD())
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private bool ChooseComplainType(BossManager agent)
    {
        if (AllComplainFlagsSet(agent))
        {
            ResetComplainFlags(agent);
        }
        List<string> typeList = GetAvailableComplainTypes(agent);

        if (typeList.Count == 0)
            return false;

        string chosen = typeList[Random.Range(0, typeList.Count)];
        agent.BB.Complain.chosenDialogue = chosen;
        return true;
    }

    private List<string> GetAvailableComplainTypes(BossManager agent)
    {
        var tracker = BossDataTracker.Instance;
        List<string> list = new List<string>();

        if (tracker.nrTrashOnGround >= agent.trashOnFloorComplainLimit && !agent.BB.Complain.complainedAboutTrash)
            list.Add("trash");
        if (tracker.nrEmptyShelvesLeft > 0 && !agent.BB.Complain.complainedAboutShelves)
            list.Add("shelf");
        if (tracker.nrTimesBossGotHit >= agent.hitBossComplainLimit && !agent.BB.Complain.complainedAboutBossHits)
            list.Add("hitBoss");
        if (tracker.nrTimesCustomersGotHit >= agent.hitCustomersComplainLimit && !agent.BB.Complain.complainedAboutCustomerHits)
            list.Add("hitCustomers");
        if (tracker.nrCustomersInLine >= agent.customersInLineComplainLimit && !agent.BB.Complain.complainedAboutRegister)
            list.Add("register");

        return list;
    }

    private void ResetComplainFlags(BossManager agent)
    {
        agent.BB.Complain.complainedAboutTrash = false;
        agent.BB.Complain.complainedAboutShelves = false;
        agent.BB.Complain.complainedAboutBossHits = false;
        agent.BB.Complain.complainedAboutCustomerHits = false;
        agent.BB.Complain.complainedAboutRegister = false;
    }

    private bool AllComplainFlagsSet(BossManager agent)
    {
        if (agent.BB.Complain.complainedAboutTrash && agent.BB.Complain.complainedAboutShelves && agent.BB.Complain.complainedAboutBossHits
            & agent.BB.Complain.complainedAboutCustomerHits && agent.BB.Complain.complainedAboutRegister)
        {
            return true;
        }
        else
        {
            return false;
        }
        
    }
}
