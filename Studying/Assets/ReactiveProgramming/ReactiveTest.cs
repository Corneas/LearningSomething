using System;
using UnityEngine;
using R3;

public class ReactiveTest : MonoBehaviour
{
    // TODO : 더블클릭, 마우스 드래그

    private void Start()
    {
        Observable.EveryUpdate()
            .Where(_ => Input.GetMouseButtonDown(0))
            .Chunk(TimeSpan.FromMilliseconds(250))
            .Where(clicks => clicks.Length >= 2)
            .Subscribe(_ =>
            {
                Debug.Log("Double Click!");
            }).AddTo(this);
        
        // Observable.EveryUpdate
    }
}
