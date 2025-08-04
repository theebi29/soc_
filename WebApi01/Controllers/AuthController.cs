using System;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web.Http;
using WebApi01.Models;

namespace WebApi01.Controllers
{
    [RoutePrefix("api/auth")]
    public class AuthController : ApiController
    {
        private GadgetHubEntities db = new GadgetHubEntities();

        [HttpPost]
        [Route("login")]
        public IHttpActionResult Login([FromBody] User loginUser)
        {
            if (loginUser == null || string.IsNullOrEmpty(loginUser.UserName) || string.IsNullOrEmpty(loginUser.Password))
            {
                return BadRequest("Username or password is missing.");
            }

            var userInDb = db.Users.FirstOrDefault(u => u.UserName == loginUser.UserName && u.Password == loginUser.Password);

            if (userInDb != null)
            {
                return Ok(new
                {
                    message = "Login successful",
                    userId = userInDb.UserId,
                    username = userInDb.UserName
                });
            }

            return Unauthorized();
        }


        [HttpPost]
        [Route("register")]
        public IHttpActionResult Register([FromBody] RegisterInput input)
        {
            try
            {
                using (var db = new GadgetHubEntities())
                {
                    // Create new Customer
                    var customer = new Customer
                    {
                        FirstName = input.FirstName,
                        LastName = input.LastName,
                        Email = input.Email,
                        Phone = input.Phone,
                        Address = input.Address
                    };
                    db.Customers.Add(customer);

                    // Create related User
                    var user = new User
                    {
                        UserId = input.UserName,
                        UserName = input.UserName,
                        Password = input.Password
                    };
                    db.Users.Add(user);

                    db.SaveChanges(); 

                    return Ok("Registration successful");
                }
            }
            catch (DbEntityValidationException ex)
            {
                var errors = ex.EntityValidationErrors
                    .SelectMany(e => e.ValidationErrors)
                    .Select(e => $"Property: {e.PropertyName}, Error: {e.ErrorMessage}");

                string fullError = string.Join("; ", errors);
                return BadRequest("Validation Failed: " + fullError);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }





    }
}
