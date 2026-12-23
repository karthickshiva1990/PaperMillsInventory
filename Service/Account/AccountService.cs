using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaperMillsInventory.ApplicationDbContext;
using PaperMillsInventory.Helper.Claims;
using PaperMillsInventory.Helper.EmailHelper;
using PaperMillsInventory.Helper.Pagination;
using PaperMillsInventory.Models.Entity.Account;
using PaperMillsInventory.Models.Entity.Category;
using PaperMillsInventory.Models.ViewModels.Account;
using PaperMillsInventory.Models.ViewModels.Base;
using PaperMillsInventory.Models.ViewModels.Category;
using System.Collections.Generic;
using System.Security.Claims;

namespace PaperMillsInventory.Service.Account
{
    public class AccountService(DatabaseContext _context, IMapper _mapper, IEmailSendMethod _sendMethod, IHttpContextAccessor _httpContextAccessor) : IAccountService
    {
        public async Task<List<SignUpViewModel>> GetAllListAsync()
        {
            var userList = await _context.tbUser.Include(a => a.Role).Include(a => a.Department).OrderByDescending(a => a.UpdatedDate).ProjectTo<SignUpViewModel>(_mapper.ConfigurationProvider).ToListAsync();
            return userList;
        }

        public async Task<PagedResult<SignUpViewModel>> GetAllAsync(BaseFilterViewModel filter, int page, int pageSize)
        {
            var query = _context.tbUser.Include(a => a.Role).Include(a => a.Department).AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.strSearchTerms))
                query = query.Where(x => x!.UserName!.ToLower().Contains(filter.strSearchTerms)
                || x!.Role!.Role!.ToLower().Contains(filter.strSearchTerms) || x!.Department!.DepartmentName!.ToLower().Contains(filter.strSearchTerms));

            if (filter.CreatedDate.HasValue)
            {
                DateTime startDate = filter.CreatedDate.Value.AddHours(0).AddMinutes(0).AddSeconds(0);
                DateTime endDate = filter.CreatedDate.Value.AddHours(23).AddMinutes(59).AddSeconds(59);

                query = query.Where(x => x.CreatedDate >= startDate && x.CreatedDate <= endDate);
            }

            query = query.Where(x => x.Isactive == (filter.IsActive == true ? 0 : 1));

            query = query.Where(x => x.Isdeleted == 1);

            query = filter.SortColumn switch
            {
                "UserName" => filter.SortDirection == "asc"
                    ? query.OrderBy(x => x.UserName) : query.OrderByDescending(x => x.UserName),

                "Name" => filter.SortDirection == "asc"
                ? query.OrderBy(x => x.Name) : query.OrderByDescending(x => x.Name),

                "Email" => filter.SortDirection == "asc"
                    ? query.OrderBy(x => x.Email) : query.OrderByDescending(x => x.Email),

                "Role" => filter.SortDirection == "asc"
                   ? query.OrderBy(x => x!.Role!.Role)
                   : query.OrderByDescending(x => x!.Role!.Role),

                "Department" => filter.SortDirection == "asc"
                   ? query.OrderBy(x => x!.Department!.DepartmentName)
                   : query.OrderByDescending(x => x!.Department!.DepartmentName),

                "CreatedDate" => filter.SortDirection == "asc"
                    ? query.OrderBy(x => x.CreatedDate)
                    : query.OrderByDescending(x => x.CreatedDate),

                _ => filter.SortDirection == "asc"
                    ? query.OrderBy(x => x.UpdatedDate)
                    : query.OrderByDescending(x => x.UpdatedDate),
            };

            var totalRecords = await query.CountAsync();

            var userList = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<SignUpViewModel>(_mapper.ConfigurationProvider)
                .ToListAsync();


            return new PagedResult<SignUpViewModel>
            {
                PageNumber = page,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                Items = userList
            };
        }

        public async Task<SignUpViewModel> GetUserByEmail(string userEmail)
        {
            var oUser = await _context.tbUser.Include(a => a.Role).Include(a => a.Department).Where(a => a.Email.Equals(userEmail)).ProjectTo<SignUpViewModel>(_mapper.ConfigurationProvider).SingleOrDefaultAsync();
            return oUser!;
        }

        public async Task<SignUpViewModel> GetUserById(Guid? userId)
        {
            var oUser = await _context.tbUser.Include(a => a.Role).Include(a => a.Department).Where(a => a.UserID.Equals(userId)).ProjectTo<SignUpViewModel>(_mapper.ConfigurationProvider).SingleOrDefaultAsync();
            return oUser!;
        }

        public async Task<SignUpViewModel?> Login(string username, string password)
        {
            var oUser = await _context.tbUser.Where(a => a.Email == username).FirstOrDefaultAsync();
            if (oUser == null)
            {
                return null;
            }

            var oLogginUser = _mapper.Map<SignUpViewModel>(oUser);

            return oLogginUser;

            //if (oLogginUser != null)
            //{
            //    if (oLogginUser.IsActive == 0)
            //    {
            //        return "User is inactive. Please contact administrator!..";
            //    }
            //    else if (!oLogginUser.Password.Equals(password))
            //    {
            //        return "Password is wrong";
            //    }
            //}

            //var claimsDto = _mapper.Map<SignUpViewModel>(oLogginUser);

            //var claims = claimsDto.ToClaims();

            //var identity = new ClaimsIdentity(claims,CookieAuthenticationDefaults.AuthenticationScheme);

            //await HttpContext.SignInAsync( CookieAuthenticationDefaults.AuthenticationScheme,new ClaimsPrincipal(identity));

            //return "success";
        }

        public async Task<bool> CreateUserAsync(SignUpViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "create");
                var oUser = _mapper.Map<SignUpEntity>(oModel);
                oUser.Isdeleted = 1;
                _context.tbUser.Add(oUser);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> GetExistingRecords(int? id, string username = "")
        {
            var oUserList = await _context.tbUser.Include(a => a.Role).Include(a => a.Department).AsNoTracking().Where(a => a!.UserName!.Equals(username) && a.Isdeleted == 1 && a.Isactive == 0).ToListAsync();

            if (id != null)
            {
                oUserList = oUserList.Where(a => a.Id != id).ToList();
            }

            return oUserList.Count > 0;
        }

        public async Task<SignUpViewModel> GetUsingByIdAsync(int id)
        {
            var oUser = await _context.tbUser.Include(a => a.Role).Include(a => a.Department).Where(a => a.Id.Equals(id)).ProjectTo<SignUpViewModel>(_mapper.ConfigurationProvider).SingleOrDefaultAsync();
            return oUser!;
        }

        public async Task<bool> UpdateUserAsync(SignUpViewModel oModel)
        {
            try
            {
                oModel = BaseData(oModel, "update");
                var oUser = _mapper.Map<SignUpEntity>(oModel);
                oUser.Isdeleted = 1;
                _context.tbUser.Update(oUser);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> DeleteUserAsync(int id, string strMode, int IsActive)
        {
            var oUser = await _context.tbUser.Include(a => a.Role).Include(a => a.Department).AsNoTracking().Where(p => p.Id.Equals(id)).SingleOrDefaultAsync();
            if (oUser != null)
            {
                if (strMode != "Active")
                {
                    oUser.Isdeleted = 0;
                }

                oUser.Isactive = IsActive == 0 ? 1 : 0;
                oUser.UpdatedBy = _httpContextAccessor?.HttpContext?.User?.Identity?.Name != null ? _httpContextAccessor?.HttpContext?.User?.Identity?.Name : null;
                oUser.UpdatedDate = DateTime.Now;
                _context.tbUser.Update(oUser);
                await _context.SaveChangesAsync();
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<string> ForgotOtpUpdate(Guid? userID)
        {
            try
            {
                var oUser = await _context.tbUser.Include(a => a.Role).Include(a => a.Department).Where(a => a.UserID == userID).FirstOrDefaultAsync();
                if (oUser != null)
                {
                    string strOTP = GenerateOtp();
                    oUser.ForgotOTP = strOTP;
                    oUser.ExpiryDate = DateTime.Now.AddMinutes(5);
                    oUser.UpdatedBy = "admin";
                    oUser.UpdatedDate = DateTime.Now;
                    _context.tbUser.Update(oUser);
                    await _context.SaveChangesAsync();

                    var oMailSent = await _sendMethod.SendPasswordResetOTP(strOTP, oUser.UserName, oUser.Email);

                    if (oMailSent == "success")
                    {
                        string strMsg = $"OTP sent successfully this {oUser.Email} mail id";
                        return strMsg;
                    }
                    else
                    {
                        return "failed";
                    }
                }

                return "failed";
            }
            catch (Exception)
            {
                return "failed";
            }
        }

        public async Task<string> UpdatePassword(Guid? userID, string passWord)
        {
            try
            {
                var oUser = await _context.tbUser.Include(a => a.Role).Include(a => a.Department).Where(a => a.UserID == userID).FirstOrDefaultAsync();
                if (oUser != null)
                {
                    oUser.ForgotOTP = string.Empty;
                    oUser.ExpiryDate = null;
                    oUser.Password = passWord;
                    oUser.UpdatedBy = "admin";
                    oUser.UpdatedDate = DateTime.Now;
                    _context.tbUser.Update(oUser);
                    await _context.SaveChangesAsync();
                    return "success";
                }

                return "user not exists";
            }
            catch (Exception)
            {
                return "failed";
            }
        }

        private string GenerateOtp()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString(); // 6-digit OTP
        }

        private SignUpViewModel BaseData(SignUpViewModel userModel, string strMode = "")
        {
            var user = _httpContextAccessor?.HttpContext?.User?.Identity?.Name;
            userModel.UserID = strMode != "update" ? Guid.NewGuid() : userModel.UserID;
            userModel.Isactive = userModel.IsChecked ? 0 : 1;

            if (strMode == "create")
            {
                userModel.CreatedBy = user;
                userModel.CreatedDate = DateTime.Now;
            }

            userModel.UpdatedDate = DateTime.Now;
            userModel.UpdatedBy = user;

            return userModel;
        }
    }
}
