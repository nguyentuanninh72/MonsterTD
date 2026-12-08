using UnityEngine;

public class Path : MonoBehaviour
{
    void OnDrawGizmos()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform point = transform.GetChild(i);

            // vẽ chấm tròn tại mỗi điểm
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(point.position, 0.2f);

            // vẽ đường nối tới điểm kế tiếp
            if (i < transform.childCount - 1)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(point.position, transform.GetChild(i + 1).position);
            }
        }
    }
}