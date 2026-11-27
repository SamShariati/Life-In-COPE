using UnityEngine;

public class AnnoyPlayerConditions : BossBTNode
{

    public override NodeState Evaluate(BossManager agent)
    {

        if (!agent.BB.Complain.complainDialogueChosen)
        {
            agent.BB.Complain.complainDialogueChosen = true;
            MarkAsComplained(agent, agent.BB.Complain.chosenDialogue);

            return NodeState.SUCCESS;
        }
        else if (agent.BB.Complain.complainDialogueChosen)
        {
            return NodeState.SUCCESS;
        }
        else //Cannot Enter, and should not
        {

            return NodeState.FAILURE;
        }
    }

    private void MarkAsComplained(BossManager agent, string type)
    {
        switch (type)
        {
            case "trash": agent.BB.Complain.complainedAboutTrash = true; break;
            case "shelf": agent.BB.Complain.complainedAboutShelves = true; break;
            case "hitBoss": agent.BB.Complain.complainedAboutBossHits = true; break;
            case "hitCustomers": agent.BB.Complain.complainedAboutCustomerHits = true; break;
            case "register": agent.BB.Complain.complainedAboutRegister = true; break;
        }
    }
}
