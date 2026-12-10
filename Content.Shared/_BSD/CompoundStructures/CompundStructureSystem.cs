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
        Vector2i internalPos = new((int)(transformComp.Coordinates.X - controlEnt.Comp.RelativeWorldPos.X), (int)(transformComp.Coordinates.Y - controlEnt.Comp.RelativeWorldPos.Y));
        controlEnt.Comp.InternalMapOfExistanceEntityUids[internalPos.Y][internalPos.X] = ent.Owner;
        controlEnt.Comp.InternalMapOfExistance[internalPos.Y][internalPos.X] = GenerateBitArray(ent, controlEnt.Comp.DynamicLinkOfCompositStructTypeToBitarrayPos);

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
    /// <summary>
    /// 
    /// </summary>
    /// <param name="input"></param>
    /// <param name="deltaX">negative for a expanding grid</param>
    /// <param name="deltaY">negative for a expanding grid</param>
    /// <returns></returns>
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
    /// <summary>
    /// Generats the bit array based on a given dictonary, sets all values as followes:
    ///  if the type matches between the dict and the comps composit types it will take the value of the dict and set that position to true
    /// </summary>
    /// <param name="comp"></param>
    /// <param name="dict"></param>
    /// <returns></returns>
    private BitArray GenerateBitArray(CompoundStructureCompositEntityComponent comp, Dictionary<ProtoId<CompositTypePrototype>, int> dict)
    {
        BitArray returnValue = new(dict.Count);
        foreach (var type in comp.CompositTypes)
        {
            if (dict.ContainsKey(type))
            {
                returnValue[dict[type]] = true;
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
    public void UnifyStructures(Entity<CompoundStructureControlEntityComponent> controlEntPersistant, Entity<CompoundStructureControlEntityComponent> controlEntSlatedForDeletion)
    {
        bool changeInBitarray = false;
        foreach (var types in controlEntSlatedForDeletion.Comp.DynamicLinkOfCompositStructTypeToBitarrayPos)
        {
            if (controlEntPersistant.Comp.DynamicLinkOfCompositStructTypeToBitarrayPos.ContainsKey(types.Key)) continue;
            changeInBitarray = true;
            controlEntPersistant.Comp.DynamicLinkOfCompositStructTypeToBitarrayPos.Add(types.Key, controlEntPersistant.Comp.DynamicLinkOfCompositStructTypeToBitarrayPos.Count);
        }
        if (changeInBitarray)
        {
            controlEntPersistant.Comp.InternalMapOfExistance = UpdateBitarryChangeInBitArrayLength(controlEntPersistant.Comp.InternalMapOfExistance, controlEntPersistant.Comp.DynamicLinkOfCompositStructTypeToBitarrayPos.Count);
        }
        bool changeInReferencePos = false;
        int deltaX = 0;
        int deltaY = 0;
        if (controlEntPersistant.Comp.RelativeWorldPos.X != controlEntSlatedForDeletion.Comp.RelativeWorldPos.X || controlEntPersistant.Comp.RelativeWorldPos.Y != controlEntSlatedForDeletion.Comp.RelativeWorldPos.Y)
        {
            changeInReferencePos = true;

        }
        if (changeInReferencePos)
        {
            controlEntPersistant.Comp.InternalMapOfExistance = UpdateMapChangeInWorldReference(controlEntPersistant.Comp.InternalMapOfExistance, deltaX, deltaY);
            controlEntPersistant.Comp.InternalMapOfExistanceEntityUids = UpdateMapChangeInWorldReferenceUidMap(controlEntPersistant.Comp.InternalMapOfExistanceEntityUids, deltaX, deltaY);
        }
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