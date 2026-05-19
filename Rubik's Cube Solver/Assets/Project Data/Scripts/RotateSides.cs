using com.cyborgAssets.inspectorButtonPro;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.PackageManager.UI;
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

    private string bitString(UInt64 num)
    {
        string str = "";
        for (int i = 0; i < 64; i++)
        {
            str += (((num >> i) %2)).ToString();
        }

        // since there are 8 pieces with 5 bits to identify them, the total number of bits is 40
        string r_str = "";
        for(int i = 40; i >= 0; i--)
        {
            r_str += str[i];
        }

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

    readonly UInt64 up_mask =      0b0000000000000000000000001111111111111111111100000000000000000000;
    readonly UInt64 U_shift_mask = 0b0000000000000000000000000000000000000000000011111000000000000000;
    private void Up()
    {
        UInt64 up = permutation & up_mask;
        up = up >> 5;
        UInt64 swap = up & U_shift_mask;
        swap = swap << 20;
        up = (up&up_mask) | swap;

        permutation = (permutation&~up_mask) | up;

        updater.updateCube(permutation);
    }

    readonly UInt64 UPrime_shift_mask = 0b0000000000000000000111110000000000000000000000000000000000000000;
    private void UpPrime()
    {
        UInt64 up = permutation & up_mask;
        up = up << 5;
        UInt64 swap = up & UPrime_shift_mask;
        swap = swap >> 20;
        up = up | swap;

        permutation = (permutation & ~up_mask) | up;

        updater.updateCube(permutation);
    }

    #region buttons

    void OnGUI()
    {
        Cursor.visible = true;

        screen = new Rect(0, 0, Display.main.systemWidth * window_size_x, Display.main.systemHeight * window_size_y);

        GUILayout.BeginArea(screen, "Test");

        newHorizontalSection("R");
        newHorizontalSection("L");
        newHorizontalSection("U", Up, UpPrime);
        newHorizontalSection("D");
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
