using UnityEngine;

public class GameManager : ManagerBase<GameManager>
{
    protected override bool ShouldPersist => false; //you can set the value according to the need of dont destroy load or not

}
