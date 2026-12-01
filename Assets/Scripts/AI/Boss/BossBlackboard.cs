using System.Collections.Generic;
using UnityEngine;

public class BossBlackboard
{

    public InspectionData Inspection = new InspectionData();
    public StoreNavigationData StoreNav = new StoreNavigationData();
    public ComplainData Complain = new ComplainData();
    public WarnData Warn = new WarnData();
    public GetHitData GetHit = new GetHitData();
    public RageData Rage = new RageData();

    public class InspectionData
    {

        public bool stateAllowed = true;
        public bool stateActivated = false;
        public Dictionary<Shelf, Vector3> allShelfArrowPositions = new Dictionary<Shelf, Vector3>();
        public Dictionary<Shelf, Vector3> allShelfPositions = new Dictionary<Shelf, Vector3>();
        public Dictionary<Shelf, bool> shelvesFullyStockedStatus = new Dictionary<Shelf, bool>();
        public Shelf chosenShelf;

        public bool shelfToInspectChosen = false;
        public bool isCurrInspectingShelf = false;
        public bool trashToInspectChosen = false;
        public bool isCurrInspectingTrash = false;
        public bool isCurrInspectingRegister = false;
        public Transform chosenTrash;

        //public bool inspectRegLineChosen = false;

        public GameObject trashParent;
    }

    public class StoreNavigationData
    {
        public Transform inspectTrashPos;
        public Transform inspectTrashRotPos;
        public Transform inspectRegisterPos;
        public Transform inspectRegisterRotPos;
        public Vector3 chosenTarget;
        public bool reachedPlayerDestination = true;
    }

    public class ComplainData
    {
        public bool stateAllowed = true;
        public bool stateActivated = false;
        public string chosenDialogue;
        public bool complainDialogueChosen = false;

        public bool complainedAboutTrash = false;
        public bool complainedAboutShelves = false;
        public bool complainedAboutRegister = false;
        public bool complainedAboutCustomerHits = false;
        public bool complainedAboutBossHits = false;

    }

    public class WarnData
    {

        public bool stateAllowed = true;
        public bool stateActivated = false;
        public string chosenDialogue;
        public bool warnDialogueChosen = false;

        public bool isCurrWarningPlayer = false;
        public bool warnedAboutTrash = false;
        public bool warnedAboutCustomerHits = false;
        public bool warnedAboutBossHits = false;
        public Transform headObject;

    }

    public class GetHitData
    {
        public bool stateAllowed = true;
        public bool stateActivated = false;

    }

    public class RageData
    {
        public bool stateAllowed = true;
        public bool stateActivated = false;
        public string chosenDialogue;
        public bool rageDialogueChosen = false;
    }
}
