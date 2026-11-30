using UnityEngine;
using Unity.Robotics.ROSTCPConnector;
using RosMessageTypes.Std;

public class RosTestClient : MonoBehaviour
{
    private ROSConnection ros;
    private float timer = 0f;
    private int count = 0;

    [SerializeField] private string pubTopic = "/unity_to_ros";
    [SerializeField] private string subTopic = "/ros_to_unity";

    void Start()
    {
        ros = ROSConnection.GetOrCreateInstance();
        ros.RegisterPublisher<StringMsg>(pubTopic);
        ros.Subscribe<StringMsg>(subTopic, OnMessageReceived);
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 0.5f)
        {
            timer = 0f;
            var msg = new StringMsg($"Ping from Pixel 6a: {count++}");
            ros.Publish(pubTopic, msg);
        }
    }

    void OnMessageReceived(StringMsg msg)
    {
        Debug.Log($"[ROS 2 Received] {msg.data}");
    }
}