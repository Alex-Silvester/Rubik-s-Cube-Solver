using com.cyborgAssets.inspectorButtonPro;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.UI;
using UnityEditor.Rendering;
using UnityEditor.Search.Providers;
using UnityEngine;
using UnityEngine.Rendering;

public class RotateSides : MonoBehaviour
{
    [SerializeField, Range(0.0f, 1.0f)] float window_size_x = 0.5f;
    [SerializeField, Range(0.0f, 1.0f)] float window_size_y = 0.5f;

    Rect screen;

    UInt64 permutation;
    //decimal representation of the solved bit map
    readonly UInt64 solved_permutation = 1144132807;

    UpdatePieces updater;

    void Start()
    {
        cubeyToFullPermutation();

        updater = GetComponent<UpdatePieces>();
    }

    private string bitString(UInt64 num, bool log = false)
    {
        string str = "";
        for (int i = 0; i < 64; i++)
        {
            str += (((num >> i) %2)).ToString();
        }

        // since there are 8 pieces with 5 bits to identify them, the total number of bits is 40
        string r_str = "";
        for(int i = 39; i >= 0; i--)
        {
            r_str += str[i];
            if (i % 5 == 0) r_str += " ";
        }

        if(log)
            Debug.Log(r_str);

        return r_str;
    }

    private string bitString(byte num)
    {
        string str = "";
        for (int i = 0; i < 8; i++)
        {
            str += ((int)((byte)(num << i) / 128)).ToString();
        }

        return str;
    }

    private void cubeyToFullPermutation(bool logs = false)
    {
        int i = 0;
        foreach (var cubey in GetComponentsInChildren<TileColour>())
        {
            permutation = permutation << 5;
            permutation += cubey.permutation;

            if (logs)
            {
                Debug.Log(++i);
                Debug.Log($"{bitString(cubey.permutation)} : {bitString(permutation)}");
            }
        }
    }

    //                                                                end    1    2    3    4    5    6    7    8
    readonly static UInt64 UBL_position_mask = 0b0000000000000000000000001111100000000000000000000000000000000000;
    readonly static UInt64 UBR_position_mask = 0b0000000000000000000000000000011111000000000000000000000000000000;
    readonly static UInt64 UFR_position_mask = 0b0000000000000000000000000000000000111110000000000000000000000000;
    readonly static UInt64 UFL_position_mask = 0b0000000000000000000000000000000000000001111100000000000000000000;
    readonly static UInt64 DBL_position_mask = 0b0000000000000000000000000000000000000000000011111000000000000000;
    readonly static UInt64 DBR_position_mask = 0b0000000000000000000000000000000000000000000000000111110000000000;
    readonly static UInt64 DFR_position_mask = 0b0000000000000000000000000000000000000000000000000000001111100000;
    readonly static UInt64 DFL_position_mask = 0b0000000000000000000000000000000000000000000000000000000000011111;

    readonly static UInt64 rotation_mask =     0b0000000000000000000000001100011000110001100011000110001100011000;



    readonly static List<UInt64> left_positions = new List<UInt64>  { UBL_position_mask, DBL_position_mask, DFL_position_mask, UFL_position_mask };
    readonly static List<UInt64> right_positions = new List<UInt64> { UBR_position_mask, UFR_position_mask, DFR_position_mask, DBR_position_mask };
    readonly static List<UInt64> up_positions =   new List<UInt64>  { UBL_position_mask, UBR_position_mask, UFR_position_mask, UFL_position_mask };
    readonly static List<UInt64> down_positions = new List<UInt64>  { DBL_position_mask, DBR_position_mask, DFR_position_mask, DFL_position_mask };
    readonly static List<UInt64> front_positions = new List<UInt64> { UFL_position_mask, UFR_position_mask, DFR_position_mask, DFL_position_mask };
    readonly static List<UInt64> back_positions = new List<UInt64>  { UBL_position_mask, DBL_position_mask, DBR_position_mask, UBR_position_mask };

    private void Up()
    {
        rotate(up_positions, new int[] { -5, -5, -5, 15 });
    }

    private void UpPrime()
    {
        rotate(up_positions, new int[] { -15, 5, 5, 5 });
    }

    private void Down()
    {
        rotate(down_positions, new int[] { -15, 5, 5, 5 });
    }

    private void DownPrime()
    {
        rotate(down_positions, new int[] { -5,-5,-5,15 });
    }

    private void Left()
    {
        rotate(left_positions, new int[] { -20, -15, 20, 15 }, 1);
    }

    private void rotate(List<UInt64> position_masks, int[] shifts, int side_rotation = 0)
    {
        UInt64 pos1, pos2, pos3, pos4;

        pos1 = (permutation & position_masks[0]);
        pos2 = (permutation & position_masks[1]);
        pos3 = (permutation & position_masks[2]);
        pos4 = (permutation & position_masks[3]);

        pos1 = shift(pos1, shifts[0]);
        pos2 = shift(pos2, shifts[1]);
        pos3 = shift(pos3, shifts[2]);
        pos4 = shift(pos4, shifts[3]);

        UInt64 current = pos1 | pos2 | pos3 | pos4;

        UInt64 rotations = current & rotation_mask;

        rotations = side_rotation switch
        {
            0 => (rotations << 1) | (rotations >> 1),
            1 => rotations ^ ((~rotations & rotation_mask) >> 1),
            2 => rotations ^ ((~rotations & rotation_mask) << 1),
            _ => rotations
        };

        UInt64 pieces_mask = position_masks[0] |
                             position_masks[1] |
                             position_masks[2] |
                             position_masks[3];

        UInt64 masked_rotations = (rotations & rotation_mask)&pieces_mask;


        UInt64 masked_positions = current & ~(rotation_mask & pieces_mask);


        UInt64 shifted_layer = masked_positions | masked_rotations;


        permutation = (permutation & ~pieces_mask) | shifted_layer;


        updater.updateCube(permutation);

    }

    //positive = left : negative = right
    UInt64 shift(UInt64 num, int shift)
    {
        return shift > 0 ? num << shift : num >> -shift;
    }

    #region buttons

    void OnGUI()
    {
        Cursor.visible = true;

        screen = new Rect(0, 0, Display.main.systemWidth * window_size_x, Display.main.systemHeight * window_size_y);

        GUILayout.BeginArea(screen, "Test");

        newHorizontalSection("R");
        newHorizontalSection("L", Left);
        newHorizontalSection("U", Up, UpPrime);
        newHorizontalSection("D", Down, DownPrime);
        newHorizontalSection("F");
        newHorizontalSection("B");

        GUILayout.BeginHorizontal();
        newButton("Reset", () => { permutation = solved_permutation; updater.updateCube(permutation); });
        GUILayout.EndHorizontal();

        GUILayout.EndArea();
    }

    private void newButton(string name, Action function = null)
    {
        if(GUILayout.Button(name) && function != null)
        {
            function.Invoke();
        }
    }

    private void newHorizontalSection(string side, Action regular = null, Action prime = null)
    {
        GUILayout.BeginHorizontal();

        newButton(side, regular);
        newButton($"{side}'", prime);

        GUILayout.EndHorizontal();
    }

    #endregion
}
