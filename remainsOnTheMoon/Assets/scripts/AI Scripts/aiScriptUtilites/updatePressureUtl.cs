

public  class PressureUpdate
{
     baseColonyAI ownerColonyAI
     colonyScript thisColonyScript;

     PressureUpdate(baseColonyAI ownerAI)
     {
        ownerColonyAI = ownerAI;
        thisColonyScript = ownerAI.thisColonyScript;
     }






    void updateFear()
        {

            Vector3 GetAveragePosition()
            {
                Vector3 averagePosition = Vector3.zero;
                foreach(GameObject tile in thisColonyScript.allTilesOwned)
                {
                    averagePosition += tile.transform.position;
                }
                return averagePosition /= thisColonyScript.allTilesOwned.Count;
            }   

            Vector3 colonyCenter = GetAveragePosition();
             float totalMilitaryOfSelf = 0f;
                foreach(GameObject indivdualBuildable in thisColonyScript.ownedBuildables)
                {
                     buildableScript indivdualBuildableScript = indivdualBuildable.GetComponent<buildableScript>();
                    foreach (buildableScript.AIBuildableInfo.biInfoStuct infoStuct in indivdualBuildableScript.purposes)
                    {
                       if (infoStuct.purpose == buildableScript.AIBuildableInfo.buildablePurposes.offensive)
                       {
                           float distanceToCenter = Vector3.Distance(colonyCenter,indivdualBuildable.transform.position);// entire moon is 2 units across

                           totalMilitaryOfSelf += infoStuct.strength * (2-distanceToCenter);


                       }

                   }
                }
            float totalFear = 0f;
            foreach(var colonyInfo in otherColonyInfos)
            {
                colonyInfo.evaluateThreatLevel(thisColonyScript,totalMilitaryOfSelf);
                totalFear+= colonyInfo.threatLevel;
            }
            totalFear /= otherColonyInfos.Count;
            if





             valueOfBuildables[buildableScript.AIBuildableInfo.buildablePurposes.offensive] = totalFear *0.5f;

            valueOfBuildables[buildableScript.AIBuildableInfo.buildablePurposes.suicidieOffensive] = totalFear *0.40f;


        }

      public  float economicPressureCalc()
        {
            TriValueStruct incomeRatios = thisColonyScript.incomeToExpensesRatios();
            float totalRatio = incomeRatios.Average();
            Debug.LogError(totalRatio +"fdsssssssssssss");
            TriValueStruct ticksTillBankruptcy = thisColonyScript.resourcesOwned.divide(thisColonyScript.totalIncome());
            TriValueStruct scarcity =ticksTillBankruptcy.divide(TriValueStruct.one.multiply(30));

             float totalScarcity = Mathf.Clamp01(scarcity.Average());

            float pressure = 0.5f * (1 - totalRatio) + 0.5f * totalScarcity;
            Debug.LogError($"total ratio is {totalRatio} and total scarcity is {totalScarcity} so economic pressure is {pressure}");



            return pressure;


        }
        void updateGoalPressure()
        {
        
        
            foreach(AgentGoal goal in goals)
            {
                Debug.Log("im about to eval");
                switch (goal.Name)
                {
                    case "militaryPressure":

                        goal.priority = Mathf.Clamp01((otherColonyInfos.Sum(x=>x.threatLevel) * aggression)/ otherColonyInfos.Count);

                        break;
                    case "economicPressure":
                      float economicPressure = economicPressureCalc();
                        goal.priority = Mathf.Clamp01(economicPressure);
                        break;
                    case "expansionPressure":
                        goal.priority = Mathf.Clamp01 (1 - thisColonyScript.totalIncome().populationValue / (thisColonyScript.allTilesOwned.Count * 10));
                        break;
                }
                Debug.Log($"goal is: {goal.Name} and the priotry is {goal.priority}");
            }

        }
}
    