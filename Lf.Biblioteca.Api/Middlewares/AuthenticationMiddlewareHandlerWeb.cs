using Lf.Library.Application.Interface.Configuration;
using Lf.Library.Application.Interface.Data.Repositories;
using Lf.Library.Application.Interface.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Lf.Biblioteca.Api.Middlewares
{
    public class AuthenticationMiddlewareHandlerWeb : IAuthorizationMiddlewareResultHandler
    {
        private readonly IEnvironmentSystem _environmentSystem;
        private readonly ISessaoRepository _sessaoRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IEncryptationService _encryptationService;
        public AuthenticationMiddlewareHandlerWeb(
            IEnvironmentSystem environmentSystem,
            ISessaoRepository sessaoRepository,
            IEncryptationService encryptationService,
            IUsuarioRepository userRepository)
        {
            _environmentSystem = environmentSystem;
            _sessaoRepository = sessaoRepository;
            _encryptationService = encryptationService;
            _usuarioRepository = userRepository;
        }

        private readonly AuthorizationMiddlewareResultHandler defaultHandler = new();

        public async Task HandleAsync(
            RequestDelegate next,
            HttpContext context,
            AuthorizationPolicy policy,
            PolicyAuthorizationResult authorizeResult)
        {
            context.User.FindFirst(ClaimTypes.Role);            

            // Check if token is on BlackList
            string token = context.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");           

            var tokenHandler = new JwtSecurityTokenHandler();
            var jwtToken = tokenHandler.ReadJwtToken(token);

            // Check if token is expired
            var expClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Exp)?.Value;

            if (expClaim != null && long.TryParse(expClaim, out long exp))
            {
                var expirationTime = DateTimeOffset.FromUnixTimeSeconds(exp);
                if (expirationTime < DateTime.UtcNow)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsync("Unauthorized: Token is expired.");
                    return;
                }
            }


			if (context.User.FindFirst("sessionId") == null)
				throw new ArgumentNullException("SessionId not found!");


			var sessionIdDecrypted = context.User.FindFirst("sessionId")?.Value;
            int sessionId = int.Parse(_encryptationService.Decrypt(sessionIdDecrypted ?? ""));
            var sessionResult = await _sessaoRepository.Get(sessionId);

            if (sessionResult.IsFailure)
            {
                throw new ArgumentException($"Error on get user logged data! \n{sessionResult.Errors.FirstOrDefault()?.Description}", "sessionid");
            }

            var session = sessionResult.Value;

            var userResult = await _usuarioRepository.Get(session.UsuarioId);

            if (userResult.IsFailure)
            {
                throw new ArgumentException($"Error on get user data! \n{userResult.Errors.FirstOrDefault()?.Description}", "username");
            }

            var user = userResult.Value;

            _environmentSystem.SetEnvironmnetSystem(
                session.UsuarioId,
                user.Login,
                0,
                sessionId,
                "",
                ""
            );

            await defaultHandler.HandleAsync(next, context, policy, authorizeResult);
        }
    }
}
