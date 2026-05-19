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

    UInt64 cubey_mask = 0b0000000000000000000000001111100000000000000000000000000000000000;
    public void updateCube(UInt64 permutation)
    {
        UInt64 current_permutation = permutation;

        foreach (var piece in GetComponentsInChildren<TileColour>())
        {
            piece.updateColours((byte)((current_permutation & cubey_mask)>>35));
            current_permutation = current_permutation << 5;
        }
    }
}
