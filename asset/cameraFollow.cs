using UnityEngine;

public class cameraFollow : MonoBehaviour
{
    public Vector3 offset;
    public Vector3 velocity;
    public float smoothTime;


    public GameObject[] player_follow;
    public Vector3[] tmp_playerFollow;
    public Vector3 targetPosition;
    public float min_follow, max_follow;

    //[SerializeField] public Transform target;

    private void Start()
    {

    }

    private void FixedUpdate()
    {
        if (GameObject.FindGameObjectsWithTag("Player").Length > 0)
        {
            //if (target.localPosition.y < 6)
            //{
            //    Vector3 targetPosition = target.position + offset;
            //    transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
            //}
            player_follow = GameObject.FindGameObjectsWithTag("Player");

            if (player_follow[0].transform.position.y > player_follow[1].transform.position.y)
            {
                if (player_follow[0].transform.localPosition.y > min_follow &&
                    player_follow[0].transform.localPosition.y < max_follow)
                {
                    Vector3 vec = new Vector3(0, player_follow[0].transform.position.y, player_follow[0].transform.position.z);
                    targetPosition = vec + offset;

                    //transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
                    if (transform.position.y < max_follow)
                    {
                        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
                    }
                    else
                    {
                        transform.position = Vector3.SmoothDamp(transform.position,
                            new Vector3(0, max_follow, player_follow[0].transform.position.z),
                            ref velocity, smoothTime);
                    }
                }
            }
            else if (player_follow[0].transform.position.y < player_follow[1].transform.position.y)
            {
                if (player_follow[1].transform.localPosition.y > min_follow &&
                    player_follow[1].transform.localPosition.y < max_follow)
                {
                    Vector3 vec = new Vector3(0, player_follow[1].transform.position.y, player_follow[1].transform.position.z);
                    targetPosition = vec + offset;

                    //transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
                    if (transform.position.y < max_follow)
                    {
                        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
                    }
                    else
                    {
                        transform.position = Vector3.SmoothDamp(transform.position,
                            new Vector3(0, max_follow, player_follow[0].transform.position.z),
                            ref velocity, smoothTime);
                    }
                }
            }
            else
            {
                Vector3 vec = new Vector3(0, min_follow, player_follow[0].transform.position.z);
                targetPosition = vec + offset;
                transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
            }
        }
        else
        {
            if (player_follow[0] != null)
            {
                Vector3 vec = new Vector3(0, min_follow, player_follow[0].transform.position.z);
                targetPosition = vec + offset;
                //transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);

                transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);

            }
        }


    }
}
