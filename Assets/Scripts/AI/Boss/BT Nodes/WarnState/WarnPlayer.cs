using UnityEngine;

public class WarnPlayer : BossBTNode
{
    float distanceToPlayer;
    public enum Phase { Initiate, RotatePlayer, IdleDialogue, FollowPlayer, IdleLook }
    public Phase phase = Phase.Initiate;


    // Push away settings
    private const float minPlayerDistance = 1f; // AI gets pushed back until it is this far from the player
    private const float pushSpeed = 3f;           // Minimum push speed (units/sec); player's speed is used if higher

    public override NodeState Evaluate(BossManager agent)
    {

        agent.currentBehavior = BossManager.CurrentBehaviour.WarnPlayer;

        switch (phase)
        {

            case Phase.Initiate:

                agent.BB.Rage.stateAllowed = false;
                agent.Functions.SetTimer(4f);
                PlayerState.Instance.CaughtPlayer(agent.BB.Warn.headObject);

                phase = Phase.RotatePlayer;

                return NodeState.RUNNING;


            case Phase.RotatePlayer:


                PushAwayFromPlayer(agent);
                distanceToPlayer = Vector3.Distance(agent.player.position, agent.transform.position);

                if (distanceToPlayer < 1.5f)
                {
                    agent.navigation.isStopped = true;
                    agent.animator.SetState(AnimState.Idle);
                    agent.Functions.RotateTowardsTarget(agent.player.position);
                }

                if (PlayerState.Instance._activeCaught.isFacingTarget)
                {
                    phase = Phase.IdleDialogue;
                    string chosenText = BossDialogueData.Instance.GetWarnDialogue(agent.BB.Warn.chosenDialogue);
                    agent.Speech.Speak(chosenText, agent.dialogueTimeFrame);
                }
                return NodeState.RUNNING;


            case Phase.IdleDialogue:


                PushAwayFromPlayer(agent);


                distanceToPlayer = Vector3.Distance(agent.player.position, agent.transform.position);

                agent.navigation.isStopped = true;
                agent.animator.SetState(AnimState.Frustrated);
                agent.Functions.RotateTowardsTarget(agent.player.position);

                if (agent.Functions.TickTimer(Time.deltaTime))
                {
                    agent.Functions.SetTimer(3f);
                    phase = Phase.FollowPlayer;
                    PlayerState.Instance.ReleasePlayer();
                    agent.BB.GetHit.stateAllowed = true;
                }
                return NodeState.RUNNING;


            case Phase.FollowPlayer:

                
                distanceToPlayer = Vector3.Distance(agent.player.position, agent.transform.position);

                agent.navigation.speed = agent.playerMovement.currentSpeed;

                agent.Functions.SetPlayerDestination();

                SetAnimation(agent);

                if (agent.Functions.TickTimer(Time.deltaTime))
                {
                    PlayerState.Instance.currentlyBeingFollowed = false;
                    agent.Functions.SetTimer(3f);

                    phase = Phase.IdleLook;


                }

                return NodeState.RUNNING;


            case Phase.IdleLook:

                agent.navigation.isStopped = true;
                agent.animator.SetState(AnimState.Dissappoint);

                if (agent.Functions.TickTimer(Time.deltaTime))
                {
                    agent.BB.Warn.isCurrWarningPlayer = false;
                    agent.BB.Warn.stateActivated = false;
                    agent.BB.Warn.warnDialogueChosen = false;
                    agent.BB.Rage.stateAllowed = true;

                    phase = Phase.Initiate;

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


    /// <summary>
    /// Smoothly moves the agent away from the player if they are overlapping.
    /// Uses NavMeshAgent.Move so the agent stays on the NavMesh and it works even while isStopped = true.
    /// </summary>
    private void PushAwayFromPlayer(BossManager agent)
    {
        Vector3 away = agent.transform.position - agent.player.position;
        away.y = 0f;

        float dist = away.magnitude;
        if (dist >= minPlayerDistance) return;

        // If perfectly overlapping, fall back to pushing backwards
        away = dist > 0.001f ? away / dist : -agent.transform.forward;

        // Constant speed, but never further than needed to reach the minimum distance (no overshoot/jitter)
        float speed = Mathf.Max(pushSpeed, agent.playerMovement.currentSpeed);
        float step = Mathf.Min(speed * Time.deltaTime, minPlayerDistance - dist);

        agent.navigation.Move(away * step);
    }
}
