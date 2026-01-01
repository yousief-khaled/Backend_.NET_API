using System.Security.Cryptography.Xml;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using talabatDomain.core.models.identity;
using talabatDomain.core.services;
using talapat.apis.DTos;
using talapat.apis.Erors;

namespace talapat.apis.Controllers
{
    
    public class Accountcontroller : AibasecontrollerController
    {
        private readonly UserManager<appuser> _usermanger;
        private readonly SignInManager<appuser> _signInManager;
        private readonly ItokenServices _tokenservice;

        public Accountcontroller(UserManager<appuser> usermanger, SignInManager<appuser> signInManager,ItokenServices tokenservice)
        {
            _usermanger = usermanger;
            _signInManager = signInManager;
            _tokenservice = tokenservice;
        }
        //register 
        [HttpPost("register")]
       public async Task<ActionResult<userdto>> Register(registerdto model)
        {
            var user = new appuser()
            {
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                UserName = model.Email.Split('@')[0],
                displayname = model.DisplayName
            };
           var result= await _usermanger.CreateAsync(user, model.Password);
            if (!result.Succeeded) return BadRequest(new APiResponse(401));
            var outt = new userdto()
            {
                displayname = user.displayname,
                Email = user.Email,
                token =await _tokenservice.GetTokenasync(user, _usermanger)
            };
            return Ok(outt);

        }
        //login
        [HttpPost("login")]
        public async Task<ActionResult<userdto>> Login(logindto model)
        {
            var user = await _usermanger.FindByEmailAsync(model.Email);
            if (user is null) return Unauthorized(new APiResponse(401));
            var chk2 = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if (!chk2.Succeeded) return Unauthorized(new APiResponse(401));
            return Ok(new userdto()
            {
                Email=user.Email,
                displayname=user.displayname,
                token= await _tokenservice.GetTokenasync(user, _usermanger)
            });

        }
     



    }
}
