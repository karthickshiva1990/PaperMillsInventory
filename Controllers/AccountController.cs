using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using BCrypt.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using PaperMillsInventory.Helper.Claims;
using PaperMillsInventory.Models.ViewModels.Account;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Service.Account;
using PaperMillsInventory.Service.Department;
using PaperMillsInventory.Service.Role;
using System.Security.Claims;
using System.Text;

namespace PaperMillsInventory.Controllers
{
    public class AccountController(IAccountService _accountService, IDepartmentService _departmentService, IRoleService _roleService, INotyfService _toastNotification) : Controller
    {
        #region LoginModel

        [HttpGet]
        public IActionResult Login(bool sessionExpired = false)
        {
            if (sessionExpired)
            {
                _toastNotification.Warning("Your session has expired. Please login again.!..");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel objModel, string? returnURl = null)
        {
            returnURl = returnURl ?? Url.Action("Dashboard", "Home");

            if (!ModelState.IsValid)
            {
                return View();
            }

            var oLoggedUser = await _accountService.Login(objModel.Email, objModel.Password);

            if (oLoggedUser != null)
            {
                if (oLoggedUser.Isactive == 1)
                {
                    _toastNotification.Error("User is inactive. Please contact administrator!..");
                }
                else if (Decryptdata(oLoggedUser.Password) != objModel.Password)
                {
                    _toastNotification.Error("Password is wrong");
                }
                else
                {
                    var claims = oLoggedUser.ToClaims();

                    var identity = new ClaimsIdentity(claims, "Cookies");

                    var principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync(
                                        "Cookies", // 🔑 MUST MATCH
                                        principal,
                                        new AuthenticationProperties
                                        {
                                            IsPersistent = false,
                                            ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(1)
                                        });

                    _toastNotification.Success("Login Successfully!!");
                    return Redirect(returnURl!);
                }
            }
            else
            {
                _toastNotification.Error("User does not exists !!!");
            }
            return View();
        }

        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignUp(SignUpViewModel oModel)
        {
            if (!ModelState.IsValid)
            {
                return View(oModel);
            }

            oModel.Password = Encryptdata(oModel.Password);

            var oSuccess = await _accountService.CreateUserAsync(oModel);

            if (oSuccess)
            {
                _toastNotification.Success($"{oModel.UserName} has been created successfully");
                return RedirectToAction("Login", "Account");
            }

            _toastNotification.Error("User account not created successfully!..");
            return View(oModel);
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPasswordAsync(ForgotPasswordViewModel oModel)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            var hasUser = await _accountService.GetUserByEmail(oModel.Email);
            if (hasUser == null)
            {
                _toastNotification.Error("User does not exist!");
                return View();
            }
            return RedirectToAction("ResetPassword", "Account", new { hasUser.UserID, });

        }

        [HttpGet]
        public async Task<IActionResult> ResetPassword(Guid userID)
        {
            TempData["UserID"] = userID;
            var oOTPSent = await _accountService.ForgotOtpUpdate(userID);

            if (oOTPSent != "failed")
            {
                _toastNotification.Success(oOTPSent);
                return View();
            }
            else
            {
                ViewBag.Resend = "";
                _toastNotification.Error("Unable to send OTP");
                return RedirectToAction("ForgotPassword", "Account", new { userID });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel objModel)
        {
            var userID = (Guid?)TempData["UserID"];
            var OUser = await _accountService.GetUserById(userID);

            if (OUser == null)
            {
                _toastNotification.Success("User not exists");
                return RedirectToAction("Login", "Account");
            }

            if (OUser.ForgotOTP != objModel.OTP)
            {
                _toastNotification.Error("Invalid OTP");
            }
            else if (OUser.ExpiryDate < DateTime.Now)
            {
                ViewBag.Resend = "resend";
                _toastNotification.Error("OTP expired!!!");
            }
            else
            {
                objModel.Password = Encryptdata(objModel.Password);

                var oUpdatePasswords = await _accountService.UpdatePassword(userID, objModel.Password);
                if (oUpdatePasswords == "success")
                {
                    _toastNotification.Success("Password changed successfully!..");
                    return RedirectToAction("Login", "Account");
                }
            }

            TempData["UserID"] = OUser.UserID;
            return View(objModel);
        }

        [HttpPost]
        public async Task<IActionResult> ResendOTP()
        {
            var userID = (Guid?)TempData["UserID"];
            var oOTPSent = await _accountService.ForgotOtpUpdate(userID);

            if (oOTPSent == "success")
            {
                _toastNotification.Success($"OTP resent successfully");
                return RedirectToAction("ResetPassword", "Account", new { userID });
            }

            ViewBag.Resend = "resend";
            _toastNotification.Error("Unable to send OTP");
            return RedirectToAction("ResetPassword", "Account", new { userID });
        }

        public IActionResult Logout()
        {
            return Redirect("/Account/Login");
        }

        [Authorize]
        [HttpGet]
        public IActionResult KeepAlive()
        {
            return Ok("Alive");
        }

        #endregion

        #region UserViewModel

        public async Task<IActionResult> Index(BaseFilterViewModel filter, int page = 1, int pageSize = 10)
        {
            if (!string.IsNullOrEmpty(Convert.ToString(TempData["statusMessage"])))
            {
                _toastNotification.Success(Convert.ToString(TempData["statusMessage"]));
            }

            if (!Request.Query.Any())
            {
                filter.IsActive = true;
            }

            filter.IsExpanded = filter.HasAnyFilter();// panded after search
            var olist = await _accountService.GetAllAsync(filter, page, pageSize);

            var model = new UserIndexViewModel
            {
                Filter = filter,
                Users = olist
            };
            return View(model);
        }

        public async Task<IActionResult> Create(int id)
        {
            ViewBag.btnName = "Create";
            SignUpViewModel oUser = new SignUpViewModel();
            if (id != 0)
            {
                oUser = await _accountService.GetUsingByIdAsync(id);
                oUser.Password = oUser.ConfirmPassword = Decryptdata(oUser.Password);
                oUser.IsChecked = oUser.Isactive == 0 ? true : false;
                ViewBag.btnName = "Update";
            }
            PopulateCombo(oUser);
            return View(oUser);
        }

        [HttpPost]
        public async Task<IActionResult> Create(SignUpViewModel oModel)
        {
            ViewBag.btnName = oModel.Id != null ? "Update" : "Create";

            if (ModelState.IsValid)
            {

                var oIsExists = await _accountService.GetExistingRecords(oModel.Id, username: oModel!.UserName!);

                if (!oIsExists)
                {
                    oModel.Password = Encryptdata(oModel.Password);
                    var oResult = oModel.Id != null ? await _accountService.UpdateUserAsync(oModel) : await _accountService.CreateUserAsync(oModel);

                    if (oResult)
                    {
                        _toastNotification.Success(oModel.Id != null ? "User updated successfully.." : "User saved successfully..");
                        return RedirectToAction("Index", "Account");
                    }

                    _toastNotification.Error(oModel.Id != null ? "User not updated successfully.." : "User not saved successfully..");
                }
                else
                {
                    _toastNotification.Warning("User already exists..");
                }

            }

            PopulateCombo(oModel);
            return View(oModel);
        }

        public async Task<IActionResult> Delete(int id, string strMode, int IsActive)
        {
            var oResult = await _accountService.DeleteUserAsync(id, strMode, IsActive);

            if (oResult)
            {
                TempData["statusMessage"] = strMode == "Delete" ? "User deleted successfully.." : "User active status updated successfully..";
            }

            return NoContent();
        }

        private void PopulateCombo(SignUpViewModel oModel)
        {
            oModel.RoleList = _roleService.GetAllListAsync().Result.Select(a => new SelectListItem { Text = a.Role, Value = a.RoleID.ToString() }).ToList();
            oModel.DepartmentList = _departmentService.GetAllListAsync().Result.Select(a => new SelectListItem { Text = a.DepartmentName, Value = a.DepartID.ToString() }).ToList();
        }

        public string Encryptdata(string password)
        {
            byte[] tempPassword = ASCIIEncoding.ASCII.GetBytes(password);
            string encryptPsword = Convert.ToBase64String(tempPassword);
            return encryptPsword;
        }

        public string Decryptdata(string encryptpwd)
        {
            byte[] tempPasswrd = Convert.FromBase64String(encryptpwd);
            string encryptPsword = ASCIIEncoding.ASCII.GetString(tempPasswrd);
            return encryptPsword;
        }

        #endregion
    }
}
