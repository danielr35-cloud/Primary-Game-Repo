using UnityEngine;
using System.Linq;
 public class otherColonyInfo
    {
        public float threatLevel;
        
        public float friendliness = 0.5f;// how much the ai is friends with colony, higher levels will make it less afraid.
        //  this should change dpening on various things such as troops near border, large military
        public colonyScript colony {private set; public get}
        otherColonyInfo(colonyScript inputColony)
        {
            colony = inputColony;

        }

        public void evaluateThreatLevel(colonyScript ownerColony,float selfMilitaryStrength)
        {
           
             Vector3 GetAveragePosition()
            {
                Vector3 averagePosition = Vector3.zero;
                foreach(GameObject tile in ownerColony.allTilesOwned)
                {
                    averagePosition += tile.transform.position;
                }
                return averagePosition /= ownerColony.allTilesOwned.Count;
            }   
                
        
            Vector3 colonyCenter = GetAveragePosition();
            float totalMilitaryValue =0;

           foreach(GameObject indivdualBuildable in colony.ownedBuildables)
            {
                buildableScript indivdualBuildableScript = indivdualBuildable.GetComponent<buildableScript>();
                foreach (buildableScript.AIBuildableInfo.biInfoStuct infoStuct in indivdualBuildableScript.purposes)
                {
                   if (infoStuct.purpose == buildableScript.AIBuildableInfo.buildablePurposes.offensive)
                   {
                       float distanceToCenter = Vector3.Distance(colonyCenter,indivdualBuildable.transform.position);// entire moon is 2 units across
                       
                       totalMilitaryValue += infoStuct.strength * (2-distanceToCenter);
                      

                   }

               }
            }
            threatLevel = totalMilitaryValue;


        }
        
      
    }
