using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IInteractable
{
    void OnInteractEnter(Ball ball);

    void OnInteractExit(Ball ball);


}
