using JetBrains.Annotations;
using System.Collections.Generic;
using UnityEngine;

public class WarnPlayerConditions : BossBTNode
{
    public override NodeState Evaluate(BossManager agent)
    {
        
        if (!agent.BB.Warn.warnDialogueChosen)
        {
            agent.BB.Warn.isCurrWarningPlayer = true;
            agent.BB.Warn.warnDialogueChosen = true;
            MarkAsWarned(agent, agent.BB.Warn.chosenDialogue);
            PlayerState.Instance.currentlyBeingFollowed = true;
            agent.BB.GetHit.stateAllowed = false;

            return NodeState.SUCCESS;
        }
        else if (agent.BB.Warn.warnDialogueChosen)
        {
            return NodeState.SUCCESS;
        }
        else //Cannot Enter, and should not
        {
            
            return NodeState.FAILURE;
        }
    }

    private void MarkAsWarned(BossManager agent, string type)
    {
        switch (type)
        {
            case "trash": agent.BB.Warn.warnedAboutTrash = true; break;
            case "hitBoss": agent.BB.Warn.warnedAboutBossHits = true; break;
            case "hitCustomers": agent.BB.Warn.warnedAboutCustomerHits = true; break;
        }
    }

}
