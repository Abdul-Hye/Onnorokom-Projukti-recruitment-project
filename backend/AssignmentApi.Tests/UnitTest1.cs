using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using AssignmentApi.Models;
using AssignmentApi.Services;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace AssignmentApi.Tests;

public class TokenServiceTests
{
    [Fact]
    public void CreateToken_ShouldIncludeExpectedClaims()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "TestSecretForJwtToken1234567890123456",
                ["Jwt:Issuer"] = "AssignmentApi",
                ["Jwt:Audience"] = "AssignmentApiClients",
            })
            .Build();

        var service = new TokenService(configuration);
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            FullName = "Test User",
            Role = Role.Teacher,
        };

        var token = service.CreateToken(user);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        Assert.Equal("AssignmentApi", jwt.Issuer);
        Assert.Contains("AssignmentApiClients", jwt.Audiences);
        Assert.Contains(jwt.Claims, c => c.Type == JwtRegisteredClaimNames.Email && c.Value == user.Email);
        Assert.Contains(jwt.Claims, c => c.Type == ClaimTypes.Role && c.Value == "Teacher");
        Assert.Contains(jwt.Claims, c => c.Type == JwtRegisteredClaimNames.Sub && c.Value == user.Id.ToString());
    }
}
