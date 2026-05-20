using com.cyborgAssets.inspectorButtonPro;
using System;
using UnityEngine;

public class UpdatePieces : MonoBehaviour
{
    [ProButton]
    public void updateCube()
    {
        foreach(var piece in GetComponentsInChildren<TileColour>())
        {
            piece.updateColours();
        }
    }

    UInt64 cubey_mask = 0b0000000000000000000000000000000000000000000000000000000000011111;
    public void updateCube(UInt64 permutation)
    {
        UInt64 current_permutation = permutation;

        var pieces = GetComponentsInChildren<TileColour>();

        for(int i = 7; i >= 0; i--)
        {
            pieces[i].updateColours((byte)((current_permutation & cubey_mask)));
            current_permutation = current_permutation >> 5;
        }
    }
}
