using FluentAssertions;
using MenuBuilderBack.Tests.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using MenuBuilderBack.Models;
using MenuBuilderBack.Service.Interface;

namespace MenuBuilderBack.Tests.Integration
{
    public class AuthTests : IClassFixture<TestWebApplicationFactory>
    {
        private readonly TestWebApplicationFactory _factory;

        public AuthTests(TestWebApplicationFactory factory) => _factory = factory;

        [Theory]
        [InlineData("senhasegura", true)]
        [InlineData("curta12", false)]
        public async Task Senha_SegueRegraInformadaNoCadastro(string senha, bool valida)
        {
            using var scope = _factory.Services.CreateScope();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            var user = new User { UserName = "a@b.com", Email = "a@b.com" };

            var results = await Task.WhenAll(users.PasswordValidators.Select(v => v.ValidateAsync(users, user, senha)));

            results.All(r => r.Succeeded).Should().Be(valida);
        }

        [Fact]
        public async Task SemCloudinary_ServicoDeFotosSobeERetornaErroNoEnvio()
        {
            using var scope = _factory.Services.CreateScope();
            var photos = scope.ServiceProvider.GetRequiredService<IPhotoService>();

            var result = await photos.AddPhotoAsync("data:image/png;base64,AAAA");

            result.Error.Should().NotBeNull();
        }
    }
}
