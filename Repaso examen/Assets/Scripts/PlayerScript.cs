using System.Transactions;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    // aqui se definen los componentes
    // estos son los que necesitaremos manipular
    //pero no basta solo con definirlos
    private Rigidbody2D rb;
    private PlayerInput playerInput;
    private Animator animator;
    Vector2 movementInput; //Definimos la variable para poder usarla en el update ******
    //public float speedX (vale pa lo mismo que abajo pero menos chido)
    [SerializeField] private float speedX;
    [SerializeField] private float jumpForce;
    [SerializeField] private bool isGrounded; // para que si no toca suelo no salte 


    void Start()
    {
       // SE INICIALIZAN AQUI
       // el esquema es :
       // VariableComponente = GetComponent<TipoComponente>();
       rb = GetComponent<Rigidbody2D>();
       playerInput = GetComponent<PlayerInput>();  
       animator = GetComponent<Animator>();

       isGrounded = false;//esto es para que si esta cayedo al iniciar el game no pueda saltar desde un principio

       //desactiva las colisiones del propio jugador con su collider para que no salte infinito
       Physics2D.queriesStartInColliders = false;

    }

    void Update()
    {
        // La variable playerinput tiene un actions 
        // en ese actions podemos acceder a las acciones definidas en el Input Action map
        // por ejemplo la accion "move"

        // si hacemos esto, no guardamos el resultado en ningun sitio
        //playerInput.actions["Move"].ReadValue<Vector2>();

        // haz esto definiendo la variable arriba: *******
        movementInput = playerInput.actions["Move"].ReadValue<Vector2>();

        animator.SetFloat("velocityX", Mathf.Abs(movementInput.x)); // esto es para que detecte que el player se esta moviendo

        if (movementInput.x> 0) // estos dos son para que cuando cambies de direccion se gire el player
        {
            transform.localScale = new Vector3(1, 1);
        }
        if (movementInput.x < 0)
        {
            transform.localScale = new Vector3(-1, 1);
        }
    }

    // Todo lo que tenga que ver con el rigidbody(RB) va en fixed update
    private void FixedUpdate()
    {
        // Como tenemos que hacer cosas con el rigidbody tenemos que usar la variable "rb"
        rb.linearVelocityX = movementInput.x * speedX; // creamos la variable sppedX arriba 

        //Detectar el suelo con Raycast (lo hacemos en fixedupdate porque es mejor, al estar ralacionado con fisicas)

        Vector3 origin = transform.position; // necesitamos un origin, la posicion del jugador

        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, 0.47f); // Direccion para emitir el rayo y su longitud

        if (hit .collider == null ) //si el rayo no toca nada, es null, isgorounded es falso, osea no esta en el suelo y no podra saltar
        {
            isGrounded = false;
            animator.SetBool("IsGrounded", false);//esto indica cuando tiene que pasar de la animacion idle a la de  jump 
        }
        else // silo de arriba no se cumple significa que si esta grounded, esta en el sulo, por lo que si podra saltar
        {
            isGrounded = true;
            animator.SetBool("IsGrounded", true);
        }
        

    }

    public void Jump(InputAction.CallbackContext context)
    { 
        // Tres fases : started, performed, cancelled
        if (context.performed && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse); // para esto tambien hay que irse al input>events>player y ajustar desde el inspector poniendo el objeto player y encontrando jump dentro del script del player
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name.StartsWith("Box")) //esto es para que se detecte que el jugador esta colisionando con un objeto llamado box
        {
            this.transform.SetParent(collision.gameObject.transform); // hacemos al player hijo d ela caja
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.name.StartsWith("Box")) 
        {
            this.transform.SetParent(null); // ya no es hijo de la caja cuando deja de detectar collision
        }
    }
}
