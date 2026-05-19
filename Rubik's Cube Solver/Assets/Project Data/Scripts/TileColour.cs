using com.cyborgAssets.inspectorButtonPro;
using System;
using System.Collections;
using System.Linq;
using System.Net.Mime;
using Unity.Collections;
using UnityEditor.Rendering;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.Rendering;

public class TileColour : MonoBehaviour
{
    [SerializeField] Renderer[] tiles = new Renderer[3];

    // unused bits - used for rotation - used for position
    //      000------------00-----------------000
    public byte permutation;

    [SerializeField, ReadOnly] byte rotation = 0;
    [SerializeField, ReadOnly] byte position = 0;

    [Header("Materials")]
    [SerializeField] Material white;
    [SerializeField] Material yellow;
    [SerializeField] Material red;
    [SerializeField] Material orange;
    [SerializeField] Material green;
    [SerializeField] Material blue;

    byte rotation_mask = 0b00011000;
    byte position_mask = 0b00000111;

    public string bits;

    [ProButton]
    public void updateColours()
    {
        if(permutation > 23)
        {
            Debug.LogError($"Permutation larger than possible... \n\tpermutation: {bitString(permutation)} \n\trotation: {rotation} \n\tposition: {position}");
        }


        rotation = getRotationIndex();
        position = getPositionIndex();

        for (int i = 0; i < 3; i++)
        {
            tiles[(rotation+i)%3].material = positionToColours(position)[i];
        }

        bits = bitString(permutation);
    }

    public void updateColours(byte new_permutation)
    {
        permutation = new_permutation;
        if (permutation > 23)
        {
            Debug.LogError($"Permutation larger than possible... \n\tpermutation: {bitString(permutation)} \n\trotation: {rotation} \n\tposition: {position}");
        }


        rotation = getRotationIndex();
        position = getPositionIndex();

        for (int i = 0; i < 3; i++)
        {
            tiles[(rotation + i) % 3].material = positionToColours(position)[i];
        }

        bits = bitString(permutation);
    }

    private byte getRotationIndex()
    {
        return (byte)((permutation & rotation_mask) >> 3);
    }

    private byte getPositionIndex()
    {
        return (byte)(permutation & position_mask);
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
    private Material[] positionToColours(byte idx)
    {
        switch(idx)
        {
            case 0: return new Material[]{ white,  blue,   orange  };
            case 1: return new Material[]{ white,  red,    blue  };
            case 2: return new Material[]{ white,  green,  red };
            case 3: return new Material[]{ white,  orange, green };
            case 4: return new Material[]{ yellow, orange, blue  };
            case 5: return new Material[]{ yellow, blue,   red  };
            case 6: return new Material[]{ yellow, red,    green };
            case 7: return new Material[]{ yellow, green,  orange };
            default: return null;
        }
    }
}
