using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DownAttack : MonoBehaviour
{
    public GameObject player;
    private PlayerStateMachine PSM;
    private Player playerChara;
    private void Awake()
    {
        PSM = player.GetComponent<PlayerStateMachine>();
        playerChara = player.GetComponent<Player>();
    }

    private void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag=="Enemy")
        {
            Debug.Log("mmmmm");
            PSM.isDown = true;
            PSM.RefreshDash();
            PSM.RefreshJump(1);
            PSM.SwitchState("downSlash");
        }
        if (collision.tag == "Trap")
        {
            if (collision.GetComponent<Trap>().type != TrapType.Default)
            {
                PSM.isDown = true;
                PSM.RefreshDash();
                PSM.RefreshJump(1);
                PSM.SwitchState("downSlash");

                CharaAudios.PlayAudioWithName(playerChara, "parry", false);
            }
        }
    }
}
