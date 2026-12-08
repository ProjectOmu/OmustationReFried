using System.Collections;
using System.Diagnostics.Metrics;
using System.Linq;
using Content.Shared._BSD.CompoundStructures.Components;
using Content.Shared._BSD.CompoundStructures.OtherDataTypes;
using Content.Shared._BSD.CompoundStructures.Prototypes;
using Robust.Shared.Prototypes;

namespace Content.Shared._BSD.CompoundStructures;

public sealed partial class SharedCompoundStructureSystem : EntitySystem
{
    public override void Initialize()
    {

    }
    public void AddCompositToControll(Entity<CompoundStructureCompositEntityComponent> ent, Entity<CompoundStructureControlEntityComponent> controlEnt)
    {
        bool changeInBitarray = false;
        foreach (var type in ent.Comp.CompositTypes)
        {
            if (!controlEnt.Comp.DynamicLinkOfCompositStructTypeToBitarrayPos.ContainsKey(type))
            {
                changeInBitarray = true;
                //.count works here due to a Dict of size 0 having the intended link of a new element be 0 on the bitarray
                controlEnt.Comp.DynamicLinkOfCompositStructTypeToBitarrayPos.Add(type, controlEnt.Comp.DynamicLinkOfCompositStructTypeToBitarrayPos.Count);
            }
        }
        //In case we edit the length of the bit array, needed in case we add a new datatype to the thing
        if (changeInBitarray)
        {
            controlEnt.Comp.InternalMapOfExistance = UpdateBitarryChangeInBitArrayLength(controlEnt.Comp.InternalMapOfExistance, controlEnt.Comp.DynamicLinkOfCompositStructTypeToBitarrayPos.Count);
        }
        var transformComp = Transform(ent);
        bool changeInReferencePos = false;
        int deltaX = 0;
        int deltaY = 0;
        if (transformComp.Coordinates.X < controlEnt.Comp.RelativeWorldPos.X)
        {
            changeInReferencePos = true;
            deltaX = (int)(controlEnt.Comp.RelativeWorldPos.X - transformComp.Coordinates.X);
            controlEnt.Comp.RelativeWorldPos.X = transformComp.Coordinates.X;
        }
        if (transformComp.Coordinates.Y < controlEnt.Comp.RelativeWorldPos.Y)
        {
            changeInReferencePos = true;
            deltaY = (int)(controlEnt.Comp.RelativeWorldPos.Y - transformComp.Coordinates.Y);
            controlEnt.Comp.RelativeWorldPos.Y = transformComp.Coordinates.Y;
        }
        if (changeInReferencePos)
        {
            controlEnt.Comp.InternalMapOfExistance = UpdateMapChangeInWorldReference(controlEnt.Comp.InternalMapOfExistance, deltaX, deltaY);
            controlEnt.Comp.InternalMapOfExistanceEntityUids = UpdateMapChangeInWorldReferenceUidMap(controlEnt.Comp.InternalMapOfExistanceEntityUids, deltaX, deltaY);
        }
        //now write the new data into its location

        return;
    }
    private List<List<BitArray>> UpdateBitarryChangeInBitArrayLength(List<List<BitArray>> input, int newLengthOfBitarray)
    {
        List<List<BitArray>> returnValue = new();
        foreach (var outerlist in input)
        {
            List<BitArray> subList = new();
            foreach (var bitarrayIterator in outerlist)
            {
                BitArray newElement = new(newLengthOfBitarray);
                if (bitarrayIterator == null) continue;//if this happens are have a issue anyway...
                for (int counter = 0; counter <= bitarrayIterator.Count - 1; counter++)
                {
                    newElement[counter] = bitarrayIterator[counter];
                }
                subList.Add(newElement);
            }
            returnValue.Add(subList);
        }
        return returnValue;
    }
    private List<List<BitArray>> UpdateMapChangeInWorldReference(List<List<BitArray>> input, int deltaX, int deltaY)
    {
        List<List<BitArray>> returnValue = new();
        if (input == null || input[0] == null || input[0][0] == null) return returnValue;
        for (int outerListIterator = 0; outerListIterator <= input.Count - deltaY; outerListIterator++)
        {
            for (int innerListIterator = 0; outerListIterator <= input[outerListIterator].Count - deltaX; innerListIterator++)
            {
                returnValue[outerListIterator][innerListIterator] = new(input[0][0].Count);//DANGER ZONE, if we somehow have no 0 0 declared we could run into issues
                if (input.Count < outerListIterator - deltaY || 0 > outerListIterator - deltaY) continue;
                if (input[outerListIterator - deltaY].Count < innerListIterator - deltaX || 0 > innerListIterator - deltaX) continue;
                returnValue[outerListIterator][innerListIterator] = input[outerListIterator - deltaY][innerListIterator - deltaX];
            }
        }
        return returnValue;
    }
    private List<List<EntityUid?>> UpdateMapChangeInWorldReferenceUidMap(List<List<EntityUid?>> input, int deltaX, int deltaY)
    {
        List<List<EntityUid?>> returnValue = new();
        for (int outerListIterator = 0; outerListIterator <= input.Count - deltaY; outerListIterator++)
        {
            for (int innerListIterator = 0; outerListIterator <= input[outerListIterator].Count - deltaX; innerListIterator++)
            {
                returnValue[outerListIterator][innerListIterator] = null;
                if (input.Count < outerListIterator - deltaY || 0 > outerListIterator - deltaY) continue;
                if (input[outerListIterator - deltaY].Count < innerListIterator - deltaX || 0 > innerListIterator - deltaX) continue;
                returnValue[outerListIterator][innerListIterator] = input[outerListIterator - deltaY][innerListIterator - deltaX];
            }
        }
        return returnValue;
    }
    public void RemoveCompositFromControll()
    {
        return;
    }
    public void CheckStructureIntegrity()
    {
        return;
    }
    public void UnifyStructures()
    {
        return;
    }
    public void EnableStructureSuperposition()
    {
        return;
    }
    public void DisableStructureSuperposition()
    {
        return;
    }
}