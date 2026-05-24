using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Neo_Inspecto.Application.Interfaces;

namespace Neo_Inspecto.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvitationController : ControllerBase
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        //private readonly JwtExtension _jwtService;

        #endregion

        #region ===[ Constructor ]=================================================================

        /// <summary>
        /// Initialize ContactController by injecting an object type of IUnitOfWork
        /// </summary>
        public InvitationController(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }

        #endregion

        #region ===[ Public Methods]=============================================================
        [HttpGet("accept/{token}")]
        public async Task<IActionResult> AcceptInvitation(Guid token)
        {
            var result = await _unitOfWork.InvitationService.AcceptInvitation(token);
            if (!result)
            {
                return BadRequest(new
                {
                    Status = false,
                    Message = "Invalid or expired invitation."
                });
            }
            return Redirect("https://play.google.com/store/apps/details?id=com.biztechsoftsys.neoesh_freeapp&hl=en");
        }

        [HttpGet("reject/{token}")]
        public async Task<IActionResult> RejectInvitation(Guid token)
        {
            var result = await _unitOfWork.InvitationService.RejectInvitation(token);
            if (!result)
            {
                return BadRequest(new
                {
                    Status = false,
                    Message = "Invalid or expired invitation."
                });
            }

            return Ok(new
            {
                Status = true,
                Message = "Invitation rejected successfully."
            });
        }

        #endregion
    }
}
