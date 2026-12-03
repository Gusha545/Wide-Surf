using UnityEngine;

public class Wide : MonoBehaviour
{
    // 在Inspector中关联需要操作的物体
    [SerializeField] private GameObject[] objectsToScale = new GameObject[4];
    [SerializeField] private GameObject objectDWithTrack;
    [SerializeField] private GameObject objectE;
    [SerializeField] private GameObject objectF;
    [SerializeField] private CharacterController characterControllerG;
    [SerializeField] private GameObject objectH;
    [SerializeField] private Character characterScript; // 假设Running脚本类名为Running
    public int iswide;

    // 为了访问物体D上的Track脚本，我们需要先定义其类型
    [SerializeField] private Track trackScriptOnD;

    public void CheckWide()
    {
        if (iswide == 0)
        {
            characterScript.ColliderTrackWidth = 12;
            characterControllerG.radius = 2;
            characterControllerG.height = 9;
            CapsuleCollider colliderH = objectH.GetComponent<CapsuleCollider>();
            colliderH.radius = 3;
            colliderH.height = 10;
            // 设置四个物体A、B、C、D的scale x值为1
            for (int i = 0; i < 4 && i < objectsToScale.Length; i++)
            {
                if (objectsToScale[i])
                {
                    Vector3 scale = objectsToScale[i].transform.localScale;
                    scale.x = 1f;
                    objectsToScale[i].transform.localScale = scale;
                }
            }

            // 设置物体D上Track脚本中的Num变量为3
            if (objectDWithTrack && trackScriptOnD)
            {
                trackScriptOnD.numberOfTracks = 11;
            }

            // 设置物体E的位置x值为-20
            if (objectE)
            {
                Vector3 position = objectE.transform.position;
                position.x = -100f;
                objectE.transform.position = position;
            }

            // 设置物体F的位置x值为20
            if (objectF)
            {
                Vector3 positionF = objectF.transform.position;
                positionF.x = 100f;
                objectF.transform.position = positionF;
            }
        }
        else
        {
            characterScript.ColliderTrackWidth = 2;
            characterControllerG.radius = 0.5f;
            characterControllerG.height = 1;
            CapsuleCollider colliderH = objectH.GetComponent<CapsuleCollider>();
            colliderH.radius = 0.5f;
            colliderH.height = 1;
            // 设置四个物体A、B、C、D的scale x值为1
            for (int i = 0; i < 4 && i < objectsToScale.Length; i++)
            {
                if (objectsToScale[i])
                {
                    Vector3 scale = objectsToScale[i].transform.localScale;
                    scale.x = 5f;
                    objectsToScale[i].transform.localScale = scale;
                }
            }

            // 设置物体D上Track脚本中的Num变量为3
            if (objectDWithTrack && trackScriptOnD)
            {
                trackScriptOnD.numberOfTracks = 21;
            }

            // 设置物体E的位置x值为-20
            if (objectE)
            {
                Vector3 position = objectE.transform.position;
                position.x = -500f;
                objectE.transform.position = position;
            }

            // 设置物体F的位置x值为20
            if (objectF)
            {
                Vector3 positionF = objectF.transform.position;
                positionF.x = 500f;
                objectF.transform.position = positionF;
            }
        }
    }
}
