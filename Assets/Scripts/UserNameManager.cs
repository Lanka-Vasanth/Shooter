using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Photon.Pun;

public class UserNameManager : MonoBehaviour
{
    [SerializeField] TMP_InputField userNameInput;

    void Start()
    {
        if (PlayerPrefs.HasKey("username"))
        {
            userNameInput.text=PlayerPrefs.GetString("username");
            PhotonNetwork.NickName=PlayerPrefs.GetString("username");
        }
        else
        {
            userNameInput.text="Player_"+Random.Range(0,10000).ToString("0000");
            OnUserNameInputChanged();
        }
    }

    public void OnUserNameInputChanged() 
    {
        PhotonNetwork.NickName=userNameInput.text;
        PlayerPrefs.SetString("username", userNameInput.text);
    }
}
