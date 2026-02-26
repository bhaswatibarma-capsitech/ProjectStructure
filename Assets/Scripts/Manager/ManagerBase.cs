using UnityEngine;

public abstract class ManagerBase<T> : MonoBehaviour where T: MonoBehaviour
{
    public static T Instance { get; private set; }

    protected virtual bool ShouldPersist => false;

    protected virtual void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this as T;

        if (ShouldPersist)
            DontDestroyOnLoad(gameObject);
    }
}
