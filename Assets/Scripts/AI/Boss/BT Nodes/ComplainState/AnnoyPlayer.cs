using UnityEngine;

public class AnnoyPlayer : BossBTNode
{
    float distanceToPlayer;
    float distanceToChosenArrow;
    Vector3 arrowPosition;
    private enum Phase { Instansiate, FollowPlayer, IdleStare }
    private Phase phase = Phase.Instansiate;


    // Push away settings
    private const float minPlayerDistance = 1f; // AI gets pushed back until it is this far from the player
    private const float pushSpeed = 3f;           // Minimum push speed (units/sec); player's speed is used if higher

    public override NodeState Evaluate(BossManager agent)
    {
        agent.currentBehavior = BossManager.CurrentBehaviour.AnnoyPlayer;

        switch (phase)
        {
            case Phase.Instansiate:

                string chosenText = BossDialogueData.Instance.GetComplainDialogue(agent.BB.Complain.chosenComplainType);
                agent.Speech.Speak(chosenText, agent.dialogueTimeFrame);
                agent.Functions.SetTimer(agent.dialogueTimeFrame);

                phase = Phase.FollowPlayer;

                return NodeState.RUNNING;


            case Phase.FollowPlayer:

                agent.navigation.isStopped = false;
                distanceToPlayer = Vector3.Distance(agent.player.position, agent.transform.position);
                agent.navigation.speed = agent.playerMovement.currentSpeed;
                agent.Functions.SetPlayerDestination();

                SetAnimation(agent);

                if (agent.Functions.TickTimer(Time.deltaTime))
                {
                    agent.Functions.SetTimer(2f);
                    phase = Phase.IdleStare;
                }
                return NodeState.RUNNING;

            case Phase.IdleStare:

                agent.navigation.isStopped = true;
                agent.animator.SetState(AnimState.Idle);
                agent.Functions.RotateTowardsTarget(agent.player.position);

                if (agent.Functions.TickTimer(Time.deltaTime))
                {
                    agent.BB.Complain.isCurrAnnoyingPlayer = false;
                    agent.BB.Complain.stateActivated = false;
                    phase = Phase.Instansiate;
                    agent.Functions.ResetComplainStateCD();

                    return NodeState.SUCCESS;

                }

                return NodeState.RUNNING;
        }


        return NodeState.RUNNING;
    }


    private void SetAnimation(BossManager agent)
    {
        if (distanceToPlayer < 1.5f)
        {
            agent.navigation.isStopped = true;
            agent.animator.SetState(AnimState.Idle);
            agent.Functions.RotateTowardsTarget(agent.player.position);


        }
        else
        {
            agent.navigation.isStopped = false;
            if (agent.playerMovement.currentSpeed == agent.playerMovement.walkSpeed)
            {
                agent.animator.SetState(AnimState.Walk);
            }
            else
            {
                {
                    agent.animator.SetState(AnimState.Chase);
                }
            }

        }
    }
}
