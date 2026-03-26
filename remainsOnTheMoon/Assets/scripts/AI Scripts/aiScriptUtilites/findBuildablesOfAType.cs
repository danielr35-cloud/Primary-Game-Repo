 
 
public static class findBuildablesOfAType
{
    public buildableScript[] getTypeOfBuildableOwned(buildableScript.AIBuildableInfo.buildablePurposes dog, float strengthRequired = 0)
    {
        List<buildableScript> allBuildables = new List<buildableScript>();
        List<buildableScript> selectedBuildables = new List<buildableScript>();
        foreach (GameObject currentBuildable in thisColonyScript.ownedBuildables)
        {
            buildableScript currentscript = currentBuildable.GetComponent<buildableScript>();
            foreach (buildableScript.AIBuildableInfo.biInfoStuct infoStuct in currentscript.purposes)
            {
                if (infoStuct.purpose == dog && infoStuct.strength > strengthRequired)
                {
                    selectedBuildables.Add(currentscript);
                   

                }

            }


        }
        return selectedBuildables.ToArray();
        
    }
    public buildableScript[] getTypeOfBuildable(buildableScript.AIBuildableInfo.buildablePurposes dog)
    {
    
        List<buildableScript> selectedBuildables = new List<buildableScript>();
        var dic = buildablesPurposesGrouped.buildablePurposeDictonary;
       List<buildableGameObject> listOfBuildablesObjects =  dic[dog];
    
       foreach(buildableGameObject current in listOfBuildablesObjects)
        {
            buildableScript dsafjdbsnfn = current.buildableObject.GetComponent<buildableScript>();
            selectedBuildables.Add(dsafjdbsnfn);
        }

       
        return selectedBuildables.ToArray();
    }
    public buildableGameObject[] getTypeOfBuildableObject(buildableScript.AIBuildableInfo.buildablePurposes dog)
    {
    
        List<buildableGameObject> selectedBuildables = new List<buildableGameObject>();
        var dic = buildablesPurposesGrouped.buildablePurposeDictonary;
       List<buildableGameObject> listOfBuildablesObjects =  dic[dog];
    
       foreach(buildableGameObject current in listOfBuildablesObjects)
        {
            
            selectedBuildables.Add(current);
        }

       
        return selectedBuildables.ToArray();
    }
}
 
 
 