using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Enemies
{
    public class ClowlidWalk : ClowlidStates
    {
        private float speed;
        private Vector2 dirRight = new Vector2(1, 0);
        private Vector2 dirLeft = new Vector2(-1, 0);
        private Vector2 dir;
        public ClowlidWalk(float speed,StateMachine SM) : base(SM)
        {
            this.speed = speed;
        }

        public override void UpDate(Chara chara)
        {
            dir = SM.ai.FaceDir > 0 ? dirRight : dirLeft;
            chara.rb.velocity = dir * speed;
        }
    }
}

