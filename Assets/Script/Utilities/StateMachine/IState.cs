
using UnityEngine;

public interface IState 
{
    public void Enter( Chara chara);
    public void UpDate( Chara chara);
    public void Exit( Chara chara);
}
