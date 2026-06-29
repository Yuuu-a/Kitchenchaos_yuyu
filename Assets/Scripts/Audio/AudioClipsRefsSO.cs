using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu()]
public class AudioClipsRefsSO : ScriptableObject
{
    
    public AudioClip[] chop;    //切
    public AudioClip[] deliveryFail;
    public AudioClip[] deliverySuccess;
    public AudioClip[] footstep; //角色脚步
    public AudioClip[] objectDrop;
    public AudioClip[] objectPickup;
    public AudioClip   stoveSizzle;
    public AudioClip[] trash;
    public AudioClip[] warning;

}
