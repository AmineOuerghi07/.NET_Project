using Microsoft.AspNetCore.Mvc;


namespace SpaceOptima_API_Manufactor.Controllers
{
    [ApiExplorerSettings(IgnoreApi = true)]
    public class ErrorsController : ControllerBase
    {
        [Route("/error")]
        public IActionResult Error()
        {
            return Problem();
            
        }
    }
}
