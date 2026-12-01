using System.Collections.Generic;
using UnityEngine;

public class BossDialogueData : MonoBehaviour
{
    
    public static BossDialogueData Instance;

    void Awake()
    {
        Instance = this;
    }

    public string GetComplainDialogue(string type)
    {
        string message = "";
        if (type == "trash")
        {
            message = $"I've spotted some trash near the foodstalls, pick that up! I've counted {BossDataTracker.Instance.nrTrashOnGround} items so far.";
        }
        else if (type == "shelf")
        {
            message = $"You're slacking with the shelves and are behind schedule, pick up the pace! I've counted {BossDataTracker.Instance.nrEmptyShelvesLeft} left" +
                $"so far.";
        }
        else if (type == "hitBoss")
        {
            message = $"I do not appreciate being hit by stuff, neither by you or anyone else! You do not want to piss me off, understood?";
        }
        else if (type == "hitCustomers")
        {
            message = $"I've received complains from our customers that you treat them with badly. Totally unacceptable, be more professional!";
        }
        else if (type == "register")
        {
            message = $"I do not appreciate that our customers have to wait long in line. {BossDataTracker.Instance.nrCustomersInLine} is already too many in line!";
        }
        return message;

    }

    public string GetWarnDialogue(string type)
    {
        string message = "";
        if (type == "trash")
        {
            message = "God Damnit, the store is an absolute dirty mess! Get rid of the trash on the floor, or I will start 'getting rid of' YOU instead, UNDERSTOOD?";
        }
        else if (type == "hitBoss")
        {
            message = "YOU ABSOLUTE IMBECILE! Hit me one more time with anything, and i'll swear to god I will be sending you home in a wheelchair. DO YOU UNDERSTAND?";
        }
        else if (type == "hitCustomers")
        {
            message = "In all my years I have never met anyone as unprofessional as you! STOP ASSAULTING OUR CUSTOMERS YOU IDIOT, OR YOU'RE DONE!";
        }
        return message;
    }

    public string GetRageDialogue(string type)
    {
        string message = "";
        if (type == "trash")
        {
            message = "LOOKS LIKE I HAVE TO TAKE CARE OF THE TRASH MYSELF, IN MY OFFICE NOW!!";
        }
        else if (type == "hitBoss")
        {
            message = "THAT'S IT, I WARNED YOU! OH YOU WILL FEEL MY BELT NOW BOY!!";
        }
        else if (type == "hitCustomers")
        {
            message = "YOU LIKE ASSAULTING OUR CUSTOMERS I SEE, OH I WILL SHOW YOU ASSAULT!!";
        }
        else if (type == "register")
        {
            message = "YOU DEAF MORON, DO YOU NOT HEAR THE REGISTER BELL?! GET IN MY OFFICE NOW!!";
        }
        return message;
    }
    
}
