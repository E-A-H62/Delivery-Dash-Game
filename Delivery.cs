// references:
// https://discussions.unity.com/t/instantiate-an-object-to-a-specific-position/31993
// https://discussions.unity.com/t/get-the-position-of-the-gameobject-the-script-is-attached-to/486134
// https://stackoverflow.com/questions/4495698/c-sharp-using-listt-find-with-custom-objects
// https://docs.unity3d.com/6000.3/Documentation/ScriptReference/LineRenderer.html
// https://discussions.unity.com/t/elegant-way-to-pick-a-random-element-out-of-an-array/428919/2

using UnityEngine;
using UnityEditor;
using TMPro;
using System.Collections.Generic;

/* This script is used to track the deliveries of packages to customers */
public class Delivery : MonoBehaviour
{
    // fields for the custom order object
    [System.Serializable]
    public class Order
    {
        public GameObject customer;
        public GameObject package;
        public LineRenderer routeLine;
        public bool pickedUp;
    }

    // list to track the orders
    List<Order> orders = new List<Order>();
    // flag to track if the player has a package
    bool hasPackage = false;

    // fields for the delivery locations
    [Header("Delivery")]
    //[SerializeField] float destroyDelay = 2f;
    [SerializeField] Transform[] packagePickupLocations;
    [SerializeField] Transform[] deliveryLocations;
    bool orderInProgress = false;

    // fields for the UI
    [Header("UI")]
    [SerializeField] TMP_Text scoreText;
    public int score = 0;

    // fields for the prefabs
    [Header("Prefabs")]
    [SerializeField] GameObject packagePrefab;
    [SerializeField] GameObject customerPrefab;

    // creates a new order
    void NewOrder()
    {
        // checks if the delivery locations are assigned
        if (deliveryLocations.Length == 0 || deliveryLocations == null)
        {
            Debug.LogError("No delivery locations assigned");
            return;
        }
        // checks if the package pickup locations are assigned
        if (packagePickupLocations.Length == 0 || packagePickupLocations == null)
        {
            Debug.LogError("No package pickup locations assigned");
            return;
        }

        // creates a new order
        Order newOrder = new Order();
        // instantiates the customer
        newOrder.customer = Instantiate(customerPrefab, deliveryLocations[Random.Range(0, deliveryLocations.Length)].position, Quaternion.identity);
        //Debug.Log("Customer index: " + newOrder.customer.GetInstanceID());
        // instantiates the package
        newOrder.package = Instantiate(packagePrefab, packagePickupLocations[Random.Range(0, packagePickupLocations.Length)].position, Quaternion.identity);
        //Debug.Log("Package index: " + newOrder.package.GetInstanceID());

        // creates a new line
        GameObject line = new GameObject("Line");
        // adds a line renderer to the line
        LineRenderer lr = line.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.startWidth = 0.2f;
        lr.endWidth = 0.2f;
        lr.startColor = Color.blue;
        lr.endColor = Color.green;
        // Vector3 p0 = newOrder.package.transform.position;
        // Vector3 p1 = newOrder.customer.transform.position;
        // p0.z = -1f;
        // p1.z = -1f;
        // lr.SetPosition(0, p0);
        // lr.SetPosition(1, p1);

        // sets the route line
        newOrder.routeLine = lr;
        // sets the picked up flag
        newOrder.pickedUp = false;

        // adds the order to the list
        orders.Add(newOrder);
        // sets the order in progress flag
        orderInProgress = true;
    }

    // handles collision events
    void OnTriggerEnter2D(Collider2D collision)
    {
        // checks if the collision is with a package and the player does not have a package
        if (collision.CompareTag("Package") && !hasPackage)
        {
            // finds the order
            Order order = orders.Find(o => o.package == collision.gameObject);
            // checks if the order is found
            if (order != null)
            {
                order.pickedUp = true;
                // destroys the package
                Destroy(order.package);
                // sets the position of the line
                Vector3 p0 = transform.position;
                p0.z = -1f;
                Vector3 p1 = order.customer.transform.position;
                p1.z = -1f;
                order.routeLine.SetPosition(0, p0);
                order.routeLine.SetPosition(1, p1);
                // sets the has package flag
                hasPackage = true;
                // destroys the collision object
                Destroy(collision.gameObject);
            }

            // Debug.Log("Picked up package");
            // packageIndex = collision.gameObject.GetInstanceID();
            // Debug.Log("Package index: " + packageIndex);
            // hasPackage = true;
            // Destroy(collision.gameObject);
        }
        
        // checks if the collision is with a customer and the player has a package
        if (collision.CompareTag("Customer") && hasPackage)
        {
            // finds the order
            Order order = orders.Find(o => o.customer == collision.gameObject);
            // checks if the order is found and the package has been picked up
            if (order != null && order.pickedUp)
            {
                // adds to the score
                score += 100;
                // updates the score UI
                scoreText.text = "Score: " + score;

                // sets the has package flag
                hasPackage = false;
                // destroys the route line
                if (order.routeLine != null) Destroy(order.routeLine.gameObject);
                // removes the order from the list
                orders.Remove(order);
                // destroys the collision object
                Destroy(collision.gameObject);
                orderInProgress = false;
                Debug.Log("Delivered package!");
            }
            else Debug.Log("Incorrect package!");

            // customerIndex = collision.gameObject.GetInstanceID();
            // Debug.Log("Customer index: " + customerIndex);
            // if (orders.TryGetValue(customerIndex, out packageIndex)) // autogenerated for debugging
            // {
            //     orders.Remove(customerIndex);

            //     score += 100;
            //     UpdateScoreUI();

            //     Debug.Log("Delivered package!");
            //     hasPackage = false;
            //     Destroy(collision.gameObject, destroyDelay);
            // }
            // else
            // {
            //     Debug.Log("Incorrect package!");
            // }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        NewOrder(); // creates a new order
    }

    // Update is called once per frame
    void Update()
    {
        // checks if an order is in progress
        if (!orderInProgress)
        {
            NewOrder();
        }


        // finds the order
        Order order = orders.Find(o => o.pickedUp);
        // checks if the order is found and the package has been picked up
        if (order != null && order.pickedUp)
        {
            // sets the position of the line
            Vector3 p0 = transform.position;
            p0.z = -1f;
            Vector3 p1 = order.customer.transform.position;
            p1.z = -1f;
            order.routeLine.SetPosition(0, p0);
            order.routeLine.SetPosition(1, p1);
        }
    }
}
