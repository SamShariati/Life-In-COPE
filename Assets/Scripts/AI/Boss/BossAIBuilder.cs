using UnityEngine;
using System.Collections.Generic;

public class BossAIBuilder
{

    public bool BTActivated = true;
    public bool FSMActivated = false;

    public BossFiniteStateMachine FSM = new BossFiniteStateMachine();
    public BossBehaviourTree BT = new BossBehaviourTree();


}

public class BossFiniteStateMachine
{

}

public class BossBehaviourTree
{
    public BossBTNode rootNode;

    //----GOTOPLAYER SCRIPTS------

    GoToPlayerConditions goToPlayerConditions = new GoToPlayerConditions();
    GoToPlayer goToPlayer = new GoToPlayer();

    //----RAGE SCRIPTS------

    RageConditions rageConditions = new RageConditions();
    ScreamConditions screamConditions = new ScreamConditions();
    Scream scream = new Scream();

    //----WARN SCRIPTS------

    WarnConditions warnConditions = new WarnConditions();
    WarnPlayerConditions warnPlayerConditions = new WarnPlayerConditions();
    public WarnPlayer warnPlayer = new WarnPlayer();


    //----COMPLAIN SCRIPTS------

    ComplainConditions complainConditions = new ComplainConditions();
    AnnoyPlayerConditions annoyPlayerConditions = new AnnoyPlayerConditions();
    AnnoyPlayer annoyPlayer = new AnnoyPlayer();

    //----INSPECTION SCRIPTS------

    InspectionConditions inspectionConditions = new InspectionConditions();
    InspectShelfConditions inspectShelfConditions = new InspectShelfConditions();
    public InspectShelf inspectShelf = new InspectShelf();
    InspectTrashConditions inspectTrashConditions = new InspectTrashConditions();
    public InspectTrash inspectTrash = new InspectTrash();
    InspectRegisterConditions inspectRegisterConditions = new InspectRegisterConditions();
    public InspectRegister inspectRegister = new InspectRegister();

    



    public void ConstructBT()
    {
        //---GOTOPLAYER BRANCH-------

        BossSequence goToPlayerState = new BossSequence(new List<BossBTNode>() { goToPlayerConditions, goToPlayer } );

        //---RAGE BRANCH------

        BossSequence screamState = new BossSequence(new List<BossBTNode>() { screamConditions, scream });
        BossSelector rageBehaviour = new BossSelector(new List<BossBTNode>() { goToPlayer, screamState });
        BossSequence rage = new BossSequence(new List<BossBTNode>() { rageConditions, rageBehaviour });

        //---WARN BRANCH------

        BossSequence warnPlayerState = new BossSequence(new List<BossBTNode>() { warnPlayerConditions, warnPlayer });
        BossSelector warnBehaviour = new BossSelector(new List<BossBTNode>() { goToPlayerState, warnPlayerState });
        BossSequence warn = new BossSequence(new List<BossBTNode>() { warnConditions, warnBehaviour });


        //---COMPLAIN BRANCH------
        BossSequence annoyPlayerState = new BossSequence(new List<BossBTNode>() { annoyPlayerConditions, annoyPlayer });
        BossSelector complainBehaviour = new BossSelector(new List<BossBTNode>() { goToPlayerState, annoyPlayerState });
        BossSequence complain = new BossSequence(new List<BossBTNode>() { complainConditions, complainBehaviour });

        //---INSPECTION BRANCH------
        BossSequence inspectShelfState = new BossSequence(new List<BossBTNode>() { inspectShelfConditions, inspectShelf });
        BossSequence inspectTrashState = new BossSequence(new List<BossBTNode>() { inspectTrashConditions, inspectTrash });
        BossSequence inspectRegisterState = new BossSequence(new List<BossBTNode>() { inspectRegisterConditions, inspectRegister });

        BossSelector inspectionBehaviour = new BossSelector(new List<BossBTNode>() { inspectShelfState, inspectTrashState, inspectRegisterState });
        BossSequence inspection = new BossSequence(new List<BossBTNode>() { inspectionConditions, inspectionBehaviour });

        rootNode = new BossSelector(new List<BossBTNode>() { rage, warn, complain, inspection });
    }
}
