using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Photon.Realtime;
using Photon.Pun;
using Hashtable=ExitGames.Client.Photon.Hashtable;

public class ScoreBoardItem : MonoBehaviourPunCallbacks
{
    public TMP_Text userNameText;
    public TMP_Text killsText;
    public TMP_Text deathsText;

    public Player player;
    ScoreBoard parentScoreBoard;

    public void Initialize(Player player, ScoreBoard scoreBoard)
    {
        this.player=player;
        this.parentScoreBoard=scoreBoard;
        userNameText.text=player.NickName;

        UpdateStats();
    }

    void UpdateStats()
    {
        if(player.CustomProperties.TryGetValue("kills", out object kills))
        {
            killsText.text=kills.ToString();
        }
        if(player.CustomProperties.TryGetValue("deaths", out object deaths))
        {
            deathsText.text=deaths.ToString();
        }
    }

    public override void OnPlayerPropertiesUpdate(Player targetPlayer,Hashtable changedProps)
    {
        if (targetPlayer == player)
        {
            if (changedProps.ContainsKey("kills") || changedProps.ContainsKey("deaths"))
            {
                UpdateStats();
                parentScoreBoard.SortItems();
            }
        }
    }
}
