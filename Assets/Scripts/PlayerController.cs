//using GunSystem.Guns;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
	//public Currency currency; //testing this line
	//public RobotBuilder robotBuilder;

    [Header("Assignables:")]
	[SerializeField]
	Transform playerInputSpace = default;
	[SerializeField]
	Material normalMaterial = default, climbingMaterial = default;
	[SerializeField]
	LayerMask probeMask = -1, stairsMask = -1, climbMask = -1;
	[Space(20)]

	[Header("Movement:")]
	[SerializeField] float totalDensity;
    public float strengthClass;
    public float robotDensityClass;
    [SerializeField] float gunDensityClass;
	[Space(20)]

    [SerializeField, Range(0f, 10f)] float jumpHeight = 2f;
	[SerializeField, Range(0, 5)] int maxAirJumps = 0;
	[SerializeField, Range(0f, 100f)]
	float
		maxAcceleration, // = 10f, 
		maxAirAcceleration, // = 10f,
		maxClimbAcceleration; // = 20f;
	[SerializeField, Range(0f, 100f)]
	float
		maxSpeed = 10f,
		maxClimbSpeed = 2f;
	[Space(20)]

	[Header("Limitations:")]
	[SerializeField, Min(0f)] float probeDistance = 1f;
	[SerializeField, Range(0f, 100f)] float maxSnapSpeed = 100f;
	[SerializeField, Min(01f)] float alignSpeed = 20f;
	[SerializeField, Range(0, 90)] float maxGroundAngle = 25f, maxStairsAngle = 50f;
	[SerializeField, Range(90, 180)] float maxClimbAngle = 140f;
	[Space(20)]

	[SerializeField] private float maxHealth; //new
	private float currentHealth; //new
	//public healthBar healthBar; //new healthbar

    Rigidbody body, connectedBody, previousConnectedBody;

	Vector3 velocity, connectionVelocity;
	Vector3 upAxis, rightAxis, forwardAxis;
	Vector3 contactNormal, steepNormal, climbNormal, lastClimbNormal;
	Vector3 connectionWorldPosition, connectionLocalPosition;
	Vector2 playerInput;

	int groundContactCount, steepContactCount, climbContactCount;

	bool desiredJump, desiresClimbing;
	bool OnGround => groundContactCount > 0;
	bool OnSteep => steepContactCount > 0;
	bool Climbing => climbContactCount > 0 && stepsSinceLastJump > 2;

	float minGroundDotProduct, minStairsDotProduct, minClimbDotProduct;

	int stepsSinceLastGrounded, stepsSinceLastJump;
	int jumpPhase;

	MeshRenderer meshRenderer;

	void Start()
    {
		Cursor.lockState = CursorLockMode.Locked; //locks cursor to middle of screen

		currentHealth = maxHealth; //new serydrtudryudtyuj
		//healthBar.SetSliderMax(maxHealth); //new dyudyudrysrytjsry

		//BuildRobot(); //lets see if this updates the weight and strngth
    }

    public void takeDamage(float damage) //new aosdhg;klafhgpoairjgal;rjg;ldfkgjaoer;ijg
	{
		currentHealth -= damage;
		//healthBar.SetSlider(currentHealth);
	}

	public void Heal(float amount) //new
    {
		currentHealth += amount;
		//healthBar.SetSlider(currentHealth);
    }

	public void PreventSnapToGround()
    {
		stepsSinceLastJump = -1;
    }

	void OnValidate()
	{
		minGroundDotProduct = Mathf.Cos(maxGroundAngle * Mathf.Deg2Rad);
		minStairsDotProduct = Mathf.Cos(maxStairsAngle * Mathf.Deg2Rad);
		minClimbDotProduct = Mathf.Cos(maxClimbAngle * Mathf.Deg2Rad);
	}

	void Awake()
	{
		body = GetComponent<Rigidbody>();
		body.useGravity = false;
		meshRenderer = GetComponent<MeshRenderer>();
		OnValidate();
	}

	void Update()
	{
		if (currentHealth > maxHealth) //new
        {
			currentHealth = maxHealth;
        }

		if (currentHealth <= 0) //new
        {
			Die();
        }

		//if (PauseMenu.GameIsPaused || GunWorkbench.InventoryIsOpen || RobotWorkbench.InventoryIsOpen) //unlock cursor when in pause menu and relock it once you unpause
        //{
			//Cursor.lockState = CursorLockMode.None;
            //playerInput.x = 0;
            //playerInput.y = 0;
        //}
        else
        {
			Cursor.lockState = CursorLockMode.Locked;

            //trying this in here to see if it will prevent the player from moving while paused or in menu
            transform.rotation = Quaternion.Lerp(GameObject.Find("Player").transform.rotation, GameObject.Find("Orbit Camera").transform.rotation, alignSpeed * Time.deltaTime); //new	

            playerInput.x = Input.GetAxis("Horizontal"); //gives a +-1 value for weather or not the player is moving from side to side as a +-1 value
            playerInput.y = Input.GetAxis("Vertical"); //gives a +-1 value for weather or not the plater is going foward or back
            playerInput = Vector2.ClampMagnitude(playerInput, 1f); //clamps player input to 1 alowing for play inbetween

            if (playerInputSpace)
            {
                rightAxis = ProjectDirectionOnPlane(playerInputSpace.right, upAxis);
                forwardAxis = ProjectDirectionOnPlane(playerInputSpace.forward, upAxis);
            }
            else
            {
                rightAxis = ProjectDirectionOnPlane(Vector3.right, upAxis);
                forwardAxis = ProjectDirectionOnPlane(Vector3.forward, upAxis);
            }

            desiredJump |= Input.GetButtonDown("Jump");
            desiresClimbing = Input.GetButton("Climb");

            meshRenderer.material = Climbing ? climbingMaterial : normalMaterial;
        }

		totalDensity = robotDensityClass + gunDensityClass; //number from 15-125
		float invertedWeightScale = CalculateJumpHeight(totalDensity); //number from 1-5
		jumpHeight = invertedWeightScale;

		maxAcceleration = (2 * invertedWeightScale) + 10;
		maxAirAcceleration = (2 * invertedWeightScale) + 10;
		maxClimbAcceleration = 20f * invertedWeightScale; //PUT This in the right spot. here only for troubleshooting

		if (Input.GetKeyDown(KeyCode.I)) //testing the currency geature
		{
            //currency.IncreaseCredits(100);
        }
        if (Input.GetKeyDown(KeyCode.O)) //testing the currency geature
        {
            //currency.IncreaseScrap(1);
        }
        if (Input.GetKeyDown(KeyCode.P)) //testing the currency geature
        {
            //currency.IncreaseCodes(1);
        }
    }

	float CalculateJumpHeight(float height)
    {
		float NewValue = (((height - 15) * (1 - 5)) / (125 - 15)) + 5;

		return NewValue;
	}

	void FixedUpdate()
	{
		Vector3 gravity = CustomGravity.GetGravity(body.position, out upAxis);
		UpdateState();
		AdjustVelocity();

		if (desiredJump)
		{
			desiredJump = false;
			Jump(gravity);
		}

		if (Climbing)
		{
			velocity -= contactNormal * (maxClimbAcceleration * 0.9f * Time.deltaTime);
		}
		else if (OnGround && velocity.sqrMagnitude < 0.1f)
        {
			velocity += contactNormal * (Vector3.Dot(gravity, contactNormal) * Time.deltaTime);
        }
		else if (desiresClimbing && OnGround)
		{
			velocity += (gravity - contactNormal * (maxClimbAcceleration * 0.9f)) * Time.deltaTime;
		}
        else
        {
			velocity += gravity * Time.deltaTime;
		}

		body.linearVelocity = velocity;
		ClearState();
	}

	void ClearState()
	{
		groundContactCount = steepContactCount = climbContactCount = 0;
		contactNormal = steepNormal = climbNormal = Vector3.zero;
		connectionVelocity = Vector3.zero;
		previousConnectedBody = connectedBody;
		connectedBody = null;
	}

	void UpdateState()
	{
		stepsSinceLastGrounded += 1;
		stepsSinceLastJump += 1;
		velocity = body.linearVelocity;
		if (CheckClimbing() ||OnGround || SnapToGround() || CheckSteepContacts())
		{
			stepsSinceLastGrounded = 0;
			if (stepsSinceLastJump > 1)
			{
				jumpPhase = 0;
			}
			if (groundContactCount > 1)
			{
				contactNormal.Normalize();
			}
		}
		else
		{
			contactNormal = upAxis;
		}

		if (connectedBody)
        {
			if (connectedBody.isKinematic || connectedBody.mass >= body.mass)
            {
				UpdateConnectionState();
			}
        }
	}

	void UpdateConnectionState()
    {
		if (connectedBody == previousConnectedBody)
        {
			Vector3 connectionMovement = connectedBody.transform.TransformPoint(connectionLocalPosition) - connectionWorldPosition;
			connectionVelocity = connectionMovement / Time.deltaTime;
		}
		connectionWorldPosition = body.position;
		connectionLocalPosition = connectedBody.transform.InverseTransformPoint(connectionWorldPosition);
    }

	bool CheckClimbing()
    {
		if (Climbing)
        {
			if (climbContactCount > 1)
            {
				climbNormal.Normalize();
				float upDot = Vector3.Dot(upAxis, climbNormal);
				if (upDot >= minGroundDotProduct)
                {
					climbNormal = lastClimbNormal;
                }
            }
			groundContactCount = 1;
			contactNormal = climbNormal;
			return true;
        }
		return false;
    }

	bool SnapToGround()
	{
		if (stepsSinceLastGrounded > 1 || stepsSinceLastJump <= 2)
		{
			return false;
		}
		float speed = velocity.magnitude;
		if (speed > maxSnapSpeed)
		{
			return false;
		}
		if (!Physics.Raycast(
			body.position, -upAxis, out RaycastHit hit,probeDistance, probeMask))
		{
			return false;
		}

		float upDot = Vector3.Dot(upAxis, hit.normal);
		if (upDot < GetMinDot(hit.collider.gameObject.layer))
		{
			return false;
		}

		groundContactCount = 1;
		contactNormal = hit.normal;
		float dot = Vector3.Dot(velocity, hit.normal);
		if (dot > 0f)
		{
			velocity = (velocity - hit.normal * dot).normalized * speed;
		}
		connectedBody = hit.rigidbody;
		return true;
	}

	bool CheckSteepContacts()
	{
		if (steepContactCount > 1)
		{
			steepNormal.Normalize();
			float upDot = Vector3.Dot(upAxis, steepNormal);
			if (upDot >= minGroundDotProduct)
			{
				steepContactCount = 0;
				groundContactCount = 1;
				contactNormal = steepNormal;
				return true;
			}
		}
		return false;
	}

	void AdjustVelocity()
	{
		float acceleration, speed;
		Vector3 xAxis, zAxis;
		if (Climbing)
        {
			acceleration = maxClimbAcceleration;
			speed = maxClimbSpeed;
			xAxis = Vector3.Cross(contactNormal, upAxis);
			zAxis = upAxis;
        }
        else
        {
			acceleration = OnGround ? maxAcceleration : maxAirAcceleration;
			speed = OnGround && desiresClimbing ? maxClimbSpeed : maxSpeed;
			xAxis = rightAxis;
			zAxis = forwardAxis;
        }
		xAxis = ProjectDirectionOnPlane(xAxis, contactNormal);
		zAxis = ProjectDirectionOnPlane(zAxis, contactNormal);

		Vector3 relativeVelocity = velocity - connectionVelocity;
		float currentX = Vector3.Dot(relativeVelocity, xAxis);
		float currentZ = Vector3.Dot(relativeVelocity, zAxis);

		float maxSpeedChange = acceleration * Time.deltaTime;

		float newX =Mathf.MoveTowards(currentX, playerInput.x * speed, maxSpeedChange);
		float newZ =Mathf.MoveTowards(currentZ, playerInput.y * speed, maxSpeedChange);

		velocity += xAxis * (newX - currentX) + zAxis * (newZ - currentZ);
	}

	void Jump(Vector3 gravity)
	{
		Vector3 jumpDirection;
		if (OnGround)
		{
			jumpDirection = contactNormal;
		}
		else if (OnSteep)
		{
			jumpDirection = steepNormal;
			jumpPhase = 0;
		}
		else if (maxAirJumps > 0 && jumpPhase <= maxAirJumps)
		{
			if (jumpPhase == 0)
			{
				jumpPhase = 1;
			}
			jumpDirection = contactNormal;
		}
		else
		{
			return;
		}

		stepsSinceLastJump = 0;
		jumpPhase += 1;
		float jumpSpeed = Mathf.Sqrt(2f * gravity.magnitude * jumpHeight);
		jumpDirection = (jumpDirection + upAxis).normalized;
		float alignedSpeed = Vector3.Dot(velocity, jumpDirection);
		if (alignedSpeed > 0f)
		{
			jumpSpeed = Mathf.Max(jumpSpeed - alignedSpeed, 0f);
		}
		velocity += jumpDirection * jumpSpeed;
	}

	void OnCollisionEnter(Collision collision)
	{
		EvaluateCollision(collision);
	}

	void OnCollisionStay(Collision collision)
	{
		EvaluateCollision(collision);
	}

	void EvaluateCollision(Collision collision)
	{
		int layer = collision.gameObject.layer;
		float minDot = GetMinDot(layer);
		for (int i = 0; i < collision.contactCount; i++)
		{
			Vector3 normal = collision.GetContact(i).normal;
			float upDot = Vector3.Dot(upAxis, normal);
			if (upDot >= minDot)
			{
				groundContactCount += 1;
				contactNormal += normal;
				connectedBody = collision.rigidbody;
			}
            else
            {
				if (upDot > -0.01f)
				{
					steepContactCount += 1;
					steepNormal += normal;
					if (groundContactCount == 0)
					{
						connectedBody = collision.rigidbody;
					}
				}
				if (desiresClimbing && upDot >= minClimbDotProduct && (climbMask & (1 << layer)) != 0)
                {
					climbContactCount += 1;
					climbNormal += normal;
					lastClimbNormal = normal;
					connectedBody = collision.rigidbody;
                }
			}
		}
	}

	Vector3 ProjectDirectionOnPlane(Vector3 direction, Vector3 normal)
	{
		return (direction - normal * Vector3.Dot(direction, normal)).normalized;
	}

	float GetMinDot(int layer)
	{
		return (stairsMask & (1 << layer)) == 0 ? minGroundDotProduct : minStairsDotProduct;
	}

    private void Die() //new  fasgargadeghaerthaetrh
    {
        Debug.Log("You Died!");
		//this is where all other death things happen
    }

	public void SetGunWeight(float amount)
	{
		gunDensityClass = amount;
	}

	//public void BuildRobot()
	//{
		//robotBuilder = robotBuilder.GetComponentInChildren<RobotBuilder>();
		//strengthClass = robotBuilder.strengthClass;
		//robotDensityClass = robotBuilder.densityClass;
    //}
}