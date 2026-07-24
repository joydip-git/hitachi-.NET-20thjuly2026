using AutoMapper;
using PmsApp.CoreInfastructure.Abstractions;
using PmsApp.DTOs;
using PmsApp.Repository.Context;
using PmsApp.Repository.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PmsApp.DataAccessLayer.Implementations
{
    public class AuthManager(HitachiDbContext context, IMapper mapper) : IAuthDataAccessManager
    {
        public bool AuthenticateUser(User user)
        {
            try
            {
                if (context.Users.Any())
                {
                    var filtered = context.Users.Where(u => u.UserName == user.UserName && u.Password == user.Password);
                    return filtered.Any();
                }
                return false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public User RegsiterUser(User user)
        {
            try
            {
                context.Users.Add(mapper.Map<UserEntity>(user));
                return context.SaveChanges() > 0 ? user : throw new Exception("could not add");
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
