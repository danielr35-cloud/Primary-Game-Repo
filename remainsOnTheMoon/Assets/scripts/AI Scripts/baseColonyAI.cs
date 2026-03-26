 using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using Unity.Jobs;
using Unity.Collections;
using Unity.Mathematics;
using UnityEditor.PackageManager;

public class baseColonyAI : MonoBehaviour// high level decision maker for colony, does not directly control buildable but instead guides them
{
   
    
    public GameObject theGameManager;
   
    public Dictionary<buildableScript.AIBuildableInfo.buildablePurposes, float> valueOfBuildables = new Dictionary<buildableScript.AIBuildableInfo.buildablePurposes, float>();//how much the ai will priorities the buildable



    public float aggression; // how much will the ai consider other colonies when making decisions



    public colonyScript thisColonyScript;


// all variables below are for goap, don't mess with them willy nilly
    AgentGoal lastGoal;
    public AgentGoal currentGoal;
    public ActionPlan actionplan;
    public agentAction currentAction;

    public Dictionary<string, agentBelief> beliefs;
    public HashSet<agentAction> actions;
    public HashSet<AgentGoal> goals;
    CountDownTimer statsTimer;
    IGoapPlanner goapPlanner;
    

         
  

public List<otherColonyInfo> otherColonyInfos = new List<otherColonyInfo>();
    


    void Awake()
    {

        thisColonyScript = GetComponent<colonyScript>();

        goapPlanner = new GoapPlanner();
    }
    void Start()
    {
        
        setupBuildableAIValues();
        setupTimers();
        setupBeliefs();
        setupActions();
        setupGoals();
        setupJudgementSystem();
        updateValues();
   
    

        
        gameManagerScript.GameTick += colonyAiTick;
        
    }
    void setupJudgementSystem()
    {
        colonyScript[] allColonies = transform.parent.GetComponent<gameSetup1>().allColonieScripts.ToArray();
        foreach(colonyScript otherColony in allColonies)
        {
            if(otherColony == thisColonyScript)
            {
                continue;
            }
            otherColonyInfos.Add(new otherColonyInfo{colony =otherColony});
        }
        
    }
    /// <summary>
    /// assigns how much the ai will care about building this particular buildable, theses values should change as the game progress to reflect how important having that thing at that time is
    /// </summary>
    void setupBuildableAIValues()
    {
      
        foreach(buildableScript.AIBuildableInfo.buildablePurposes purposes in buildablesPurposesGrouped.buildablePurposeDictonary.Keys)  //assign all purposes the same value just in case
        {
            valueOfBuildables.Add(purposes,0.01f);
        }

    }

    void setupTimers()
    {
        InvokeRepeating(nameof(updateValues),0f,5);
        /*
        statsTimer = new CountDownTimer(2f);
        statsTimer.onTimerEnd += () =>
        {
            Debug.LogError("about to update values");
           
            statsTimer.Start();
        };
        statsTimer.Start();
        */
    }
    
  
    void updateValues()
    {
        updateFear();
        updateGoalPressure();
 
    }

   
    
  
   
    void setupBeliefs()
    
    {
        beliefs = new Dictionary<string, agentBelief>();
        beliefFactory factory = new beliefFactory(this, beliefs);

        factory.addBeliefs("Nothing", () => false);
        factory.addBeliefs("is feeling safe", () => false);// maybe make it an actual conditional at some point? 
        factory.addBeliefs("has good economy", () => false);
        factory.addBeliefs("satisfied with size", () => false);
 
        factory.addBeliefs("has space to build", hasSpaceToBuild);
        bool hasSpaceToBuild()
        {
          
            foreach(GameObject tile in thisColonyScript.allTilesOwned)
            {
                tileInfo tileInfo = tile.GetComponent<tileInfo>();

                if(tileInfo.occupid ==false)
                {
                    return true;
                }
            }

            return false;
        }

   ////////////////////////////////////////////////////////////////////////// purpose specific beliefs
   bool hasPurposeNeeded(buildableScript.AIBuildableInfo.buildablePurposes purposeWanted)
    {
            foreach(buildableScript buildable in thisColonyScript.ownedBuildables.Select(x=>x.GetComponent<buildableScript>()))
            {
                if(buildable.isPerformingActions == true)
                {
                    continue;
                }
                return buildable.purposes.Select(x=> x.purpose).Contains(purposeWanted); 
            }
            return false;

    }
        
     factory.addBeliefs("has settlers", () => hasPurposeNeeded(buildableScript.AIBuildableInfo.buildablePurposes.expansion));

      factory.addBeliefs("has missiles", () => hasPurposeNeeded(buildableScript.AIBuildableInfo.buildablePurposes.suicidieOffensive));

        
         
       




    }
    
    void setupActions()
    {
        actions = new HashSet<agentAction>();


        
        //globally used beliefs
        ///////////////////////////////////////////////////////////////////
        

        actions.Add(new agentAction.Builder("make space")
        .WithStrat(new makeSpaceStrat(thisColonyScript))
        .AddEffect(beliefs["has space to build"])
        .Build());
        
        actions.Add(new agentAction.Builder("do nothing")
        .WithStrat(new waitTickStrat(2))
        .AddEffect(beliefs["Nothing"])
        .Build());

        
 
        
    

        ////////////////////////////////////////////////////////////////////////
      

        //purpose specific actions
        ////////////////////////////////////////////////////////////////////////
        
        /// expansion
        actions.Add(new agentAction.Builder("build settlers")
        .WithStrat(new chooseAndBuildBuildableStrat(this,buildableScript.AIBuildableInfo.buildablePurposes.expansion))
        .addPreCondition(beliefs["has space to build"])
        .AddEffect(beliefs["has settlers"])
        .Build());


       actions.Add(new agentAction.Builder("settle new land")
        .WithStrat(new settlerUseStrat(this,buildableScript.AIBuildableInfo.buildablePurposes.expansion,buildableScript.buildableActions.GenericAction,5,thingsToTargetEnum.tiles))
        .AddEffect(beliefs["satisfied with size"])
        .addPreCondition(beliefs["has settlers"])
        .Build());


        /// Missiles
         actions.Add(new agentAction.Builder("build missiles")
        .WithStrat(new chooseAndBuildBuildableStrat(this,buildableScript.AIBuildableInfo.buildablePurposes.suicidieOffensive))
        .addPreCondition(beliefs["has space to build"])
        .AddEffect(beliefs["has missiles"])
        .Build());

         actions.Add(new agentAction.Builder("bomb enemy to ashes")
        .WithStrat(new bombEnemiesStrat(this,buildableScript.AIBuildableInfo.buildablePurposes.suicidieOffensive,buildableScript.buildableActions.launch,thingsToTargetEnum.both,0.45f))
        .AddEffect(beliefs["is feeling safe"])
        .addPreCondition(beliefs["has missiles"])
        .Build());

        ///economy
         actions.Add(new agentAction.Builder("build economy")
         .WithStrat(new chooseAndBuildBuildableStrat(this,buildableScript.AIBuildableInfo.buildablePurposes.economy))
         .AddEffect(beliefs["has good economy"])
         .Build());


        
        
        

       
        
        
        
        
        
        
       //.Build());


    }

   
    void setupGoals()
    {

        goals = new HashSet<AgentGoal>();
        

        // how to change goal pressure: you have to 
        
        goals.Add(new AgentGoal.Builder("militaryPressure")
        .withPriority(1f)
        .withdesiredEffects(beliefs["is feeling safe"])
        .Build());

        goals.Add(new AgentGoal.Builder("economicPressure")
        .withPriority(0.30f)
        .withdesiredEffects(beliefs["has good economy"])
        .Build());

        goals.Add(new AgentGoal.Builder("expansionPressure")
        .withPriority(0f)
        .withdesiredEffects(beliefs["satisfied with size"])
        .Build());

    }
    






    void colonyAiTick()
    {
        
        
        
            //statsTimer.tick(Time.deltaTime);
        if (currentAction == null)
        {
            Debug.Log("calculating any potential new plan");
            calculatePlan();
            if (actionplan != null && actionplan.Actions.Count > 0)
            {
                currentGoal = actionplan.AgentGoal;
               
                Debug.Log($"Goal: {currentGoal.Name} with {actionplan.Actions.Count} actions in plan");
                currentAction = actionplan.Actions.Pop();
                Debug.Log($"Popped action {currentAction.name}");
                if(currentAction.preconditions.All(b => b.Evaluate()))
                {
                    currentAction.Start();
                }
                else
                {
                    Debug.Log("preconditions are not met, clearing current action and goal");
                    currentAction = null;
                    currentGoal = null;
                }
            }

        }
        
        if (actionplan != null && currentAction != null)
        {
            currentAction.Update(Time.deltaTime);
            if (currentAction.complete)
            {
                Debug.Log($"{currentAction.name} complete");
                currentAction.stop();
                currentAction = null;

                if(actionplan.Actions.Count == 0)
                {
                    Debug.Log("plan complete");
                    
                    lastGoal = currentGoal;
                    currentGoal = null;
                }
            }
        }


    }


  

    
    
   
    void calculatePlan()
    {
       
        

        var priortyLevel = currentGoal?.priority ?? 0;
        HashSet<AgentGoal> goalsToCheck = goals;

        if (currentGoal != null)
        {
            Debug.Log("current goal exists, checking goal with higher priority");
            goalsToCheck = new HashSet<AgentGoal>(goals.Where(g => g.priority > priortyLevel));
        }
        
    

        var potentialPlan = goapPlanner.Plan(this, goalsToCheck, lastGoal);
        if (potentialPlan != null)
        {
            
            actionplan = potentialPlan;
        }
    }

  

}
public class CountDownTimer
{
    public event Action onTimerStart;
    public event Action onTimerEnd;
    bool isCounting;
    float timeToWait;
    float timeLeft;
    
    public CountDownTimer(float timeAmt)
    {
        timeToWait = timeAmt;


    }
    public void Start()
    {
        
        isCounting = true;
        timeLeft = timeToWait;

        onTimerStart?.Invoke();
    }
    public void Stop()
    {
        isCounting = false;
    }

    public void tick(float timeElapsed)
    {
        

        if (isCounting == false)
        {
            return;
        }

        
        timeLeft -= timeElapsed;
        if (timeLeft <= 0)
        {
            timerEnd();
        }
    }


    void timerEnd()
    {
        Debug.Log(timeToWait + " FDF " + timeLeft);
        onTimerEnd?.Invoke();

        isCounting = false;

    }
   
}





    



