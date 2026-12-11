using Bison.Database;
using Bison.Database.Services;
using Bison.Models;

using Microsoft.AspNetCore.Identity;

namespace Bison.Database.Tests;

public class AboutMeTests
{
    [Fact]
    public async Task CorrectDataIsStoredInDatabaseNoPostsTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        dbOptions.SeedDatabase();
        var repo = new DatabaseRepository(dbOptions.BisonDbContext);
        var uS = new UserService(repo, null);

        var userDTO = await uS.CreateUserAsync("Username", "name@example.com", "Name");
        var user = await uS.ToUserAsync(userDTO);

        //Act
        if (await repo.GetUserData(user.Id) is (User, IEnumerable<PostData>) data)
        {
            var dataUser = data.Item1;
            var dataPosts = data.Item2;

            //Assert
            dataUser.Id.Should().Be(user.Id);
            dataUser.Name.Should().Be(user.Name);
            dataUser.Email.Should().Be(user.Email);
            dataUser.UserName.Should().Be(user.UserName);

            dataPosts.Should().BeEmpty();
        }
        else
        {
            Assert.Fail();
        }
    }

    [Fact]
    public async Task CorrectDataIsStoredInDatabaseWithPostsTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        dbOptions.SeedDatabase();
        var repo = new DatabaseRepository(dbOptions.BisonDbContext);
        var uS = new UserService(repo, null);
        var oS = new ObservationService(repo);
        var pS = new ProposalService(repo);
        var cS = new CommentService(repo);

        var taxon = (await ProposalServiceIntegrationTests.TaxonGenerator(dbOptions.BisonDbContext)).Generator.Sample(1)[0];

        var userDTO = await uS.CreateUserAsync("Username", "name@example.com", "Name");
        var user = await uS.ToUserAsync(userDTO);

        var obs = await oS.CreateObservationAsync(user.Id, taxon.DWC_TaxonId, "observation1");
        var comm = await cS.CreateCommentAsync(user.Id, obs.Id, "comment1");
        var ppl = await pS.CreateProposalAsync(user.Id, obs.Id, taxon.DWC_TaxonId, "proposal1");

        //Act
        if (await repo.GetUserData(user.Id) is (User, IEnumerable<PostData>) data)
        {
            var dataUser = data.Item1;
            var dataPosts = data.Item2;

            //Assert
            dataUser.Id.Should().Be(user.Id);
            dataUser.Name.Should().Be(user.Name);
            dataUser.Email.Should().Be(user.Email);
            dataUser.UserName.Should().Be(user.UserName);

            dataPosts.Count().Should().Be(3);
            foreach (PostData post in dataPosts)
            {
                switch (post.Type)
                {
                    case PostType.Observation:
                        post.Id.Should().Be(obs.Id);
                        break;
                    case PostType.Comment:
                        post.Id.Should().Be(comm.Id);
                        break;
                    case PostType.Proposal:
                        post.Id.Should().Be(ppl.Id);
                        break;
                }
            }

        }
        else
        {
            Assert.Fail();
        }
    }
}
