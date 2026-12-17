using System.Reflection;
using Bison.Database.Services;
using Bison.Database.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace Bison.Database.Tests;

public class DTOTests
{
    // User Tests
    [Fact]
    public async Task UserDTOToUserAsyncSuccessfulTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        dbOptions.SeedDatabase();
        var db = new UserService(new DatabaseRepository(dbOptions.BisonDbContext), null);

        var userBase = (await UserServiceIntegrationTests.UserGenerator(dbOptions.BisonDbContext)).Generator.Sample(1)[0];
        var userId = userBase.Id;

        //Act
        var userDTO = await db.GetUserByIdAsync(userId);
        var user = await db.ToUserAsync(userDTO);

        //Assert
        userDTO.Should().NotBeNull();
        user.Should().NotBeNull();
        userDTO.Name.Should().Be(user.Name);
        userDTO.Id.Should().Be(user.Id);
        user.Should().BeEquivalentTo(userBase);
    }

    [Fact]
    public async Task UserDTOToUserAsyncUserDoesNotExistTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        var db = new UserService(new DatabaseRepository(dbOptions.BisonDbContext), null);

        var userDTO = new UserDTO("123", "test", "test@example.com");

        //Act
        var user = await db.ToUserAsync(userDTO);

        //Assert
        userDTO.Should().NotBeNull();
        user.Should().BeNull();
    }

    [Fact]
    public async Task UserAsyncToUserDTOTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        dbOptions.SeedDatabase();
        var db = new UserService(new DatabaseRepository(dbOptions.BisonDbContext), null);

        var user = (await UserServiceIntegrationTests.UserGenerator(dbOptions.BisonDbContext)).Generator.Sample(1)[0];

        //Act
        var userDTO = IUserService.ToUserDTO(user);

        //Assert
        userDTO.Should().NotBeNull();
        user.Should().NotBeNull();
        user.Name.Should().Be(userDTO.Name);
        user.Id.Should().Be(userDTO.Id);
    }

    // Observations
    [Fact]
    public async Task ObservationDTOToObservationAsyncSuccessfulTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        dbOptions.SeedDatabase();
        var db = new ObservationService(new DatabaseRepository(dbOptions.BisonDbContext));

        var obsDTO = await db.GetObservationByIdAsync(1);

        //Act
        var obs = await db.ToObservationAsync(obsDTO);

        //Assert
        obsDTO.Should().NotBeNull();
        obs.Should().NotBeNull();
        obs.Id.Should().Be(obsDTO.Id);
        obs.CreatedAt.ToString(IDatabaseRepository.DATE_FORMAT).Should().Be(obsDTO.CreatedAt);
        IUserService.ToUserDTO(obs.Author).Should().Be(obsDTO.Author);
        obs.Taxon.VernacularName.Should().Be(obsDTO.Taxon.VernacularName);
        obs.Text.Should().Be(obsDTO.Description);
    }

    [Fact]
    public async Task ObservationDTOToObservationAsyncObservationDoesNotExistTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        var db = new ObservationService(new DatabaseRepository(dbOptions.BisonDbContext));

        var obsDTO = new ObservationDTO(123, "time", "time", false, new UserDTO("123", "name", "test@example.com"), new TaxonDTO("", "taxonName", null), "desc");

        //Act
        var obs = await db.ToObservationAsync(obsDTO);

        //Assert
        obsDTO.Should().NotBeNull();
        obs.Should().BeNull();
    }

    [Fact]
    public async Task ObservationAsyncToObservationDTOTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        dbOptions.SeedDatabase();
        var repo = new DatabaseRepository(dbOptions.BisonDbContext);
        var db = new ObservationService(repo);

        var obs = await repo.GetObservation(3);

        //Act
        var obsDTO = IObservationService.ToObservationDTO(obs);

        //Assert
        obsDTO.Should().NotBeNull();
        obs.Should().NotBeNull();
        obs.Id.Should().Be(obsDTO.Id);
        obs.CreatedAt.ToString(IDatabaseRepository.DATE_FORMAT).Should().Be(obsDTO.CreatedAt);
        obs.UpdatedAt.ToString(IDatabaseRepository.DATE_FORMAT).Should().Be(obsDTO.UpdatedAt);
        IUserService.ToUserDTO(obs.Author).Should().Be(obsDTO.Author);
        obs.Taxon.VernacularName.Should().Be(obsDTO.Taxon.VernacularName);
        obs.Text.Should().Be(obsDTO.Description);
    }

    // Proposals
    [Fact]
    public async Task ProposalDTOToProposalAsyncSuccessfulTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        dbOptions.SeedDatabase();
        var db = new ProposalService(new DatabaseRepository(dbOptions.BisonDbContext));

        var pplDTOList = await db.GetProposalsByObservationIdAsync(3);
        var pplDTO = pplDTOList[1]; // Using index 1 to improve branch coverage.

        //Act
        var ppl = await db.ToProposalAsync(pplDTO);

        //Assert
        pplDTO.Should().NotBeNull();
        ppl.Should().NotBeNull();
        ppl.Id.Should().Be(pplDTO.Id);
        ppl.CreatedAt.ToString(IDatabaseRepository.DATE_FORMAT).Should().Be(pplDTO.CreatedAt);
        ppl.UpdatedAt.ToString(IDatabaseRepository.DATE_FORMAT).Should().Be(pplDTO.UpdatedAt);
        ppl.Observation.Id.Should().Be(pplDTO.ObservationId);
        IUserService.ToUserDTO(ppl.Author).Should().Be(pplDTO.Author);
        ppl.Taxon.VernacularName.Should().Be(pplDTO.Taxon.VernacularName);
        ppl.Text.Should().Be(pplDTO.Text);
    }

    [Fact]
    public async Task ProposalDTOToProposalAsyncProposalDoesNotExistTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        var db = new ProposalService(new DatabaseRepository(dbOptions.BisonDbContext));

        var pplDTO = new ProposalDTO(123, "time", "time", false, 0, new UserDTO("123", "name", "test@example.com"), new TaxonDTO("", "taxonName", null), "desc");

        //Act
        var ppl = await db.ToProposalAsync(pplDTO);

        //Assert
        pplDTO.Should().NotBeNull();
        ppl.Should().BeNull();
    }

    [Fact]
    public async Task ProposalAsyncToProposalDTOTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        dbOptions.SeedDatabase();
        var repo = new DatabaseRepository(dbOptions.BisonDbContext);
        var db = new ProposalService(repo);

        var pplList = await repo.GetProposalsForObservation(3);
        var ppl = pplList[0];

        //Act
        var pplDTO = IProposalService.ToProposalDTO(ppl);

        //Assert
        pplDTO.Should().NotBeNull();
        ppl.Should().NotBeNull();
        ppl.Id.Should().Be(pplDTO.Id);
        ppl.CreatedAt.ToString(IDatabaseRepository.DATE_FORMAT).Should().Be(pplDTO.CreatedAt);
        ppl.UpdatedAt.ToString(IDatabaseRepository.DATE_FORMAT).Should().Be(pplDTO.UpdatedAt);
        ppl.Observation.Id.Should().Be(pplDTO.ObservationId);
        IUserService.ToUserDTO(ppl.Author).Should().Be(pplDTO.Author);
        ppl.Taxon.VernacularName.Should().Be(pplDTO.Taxon.VernacularName);
        ppl.Text.Should().Be(pplDTO.Text);
    }

    // Comments
    [Fact]
    public async Task CommentDTOToCommentAsyncSuccessfulTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        dbOptions.SeedDatabase();
        var db = new CommentService(new DatabaseRepository(dbOptions.BisonDbContext));

        var cmtDTOList = await db.GetCommentsByObservationIdAsync(3);
        var cmtDTO = cmtDTOList[1]; // Using index 1 to improve branch coverage.

        //Act
        var cmt = await db.ToCommentAsync(cmtDTO);

        //Assert
        cmtDTO.Should().NotBeNull();
        cmt.Should().NotBeNull();
        cmt.Id.Should().Be(cmtDTO.Id);
        cmt.CreatedAt.ToString(IDatabaseRepository.DATE_FORMAT).Should().Be(cmtDTO.CreatedAt);
        cmt.Observation.Id.Should().Be(cmtDTO.ObservationId);
        IUserService.ToUserDTO(cmt.Author).Should().Be(cmtDTO.Author);
        cmt.Text.Should().Be(cmtDTO.Comment);
    }

    [Fact]
    public async Task CommentDTOToCommentAsyncCommentDoesNotExistTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        var db = new CommentService(new DatabaseRepository(dbOptions.BisonDbContext));

        var cmtDTO = new CommentDTO(123, "time", "time", false, 0, new UserDTO("123", "name", "test@example.com"), "desc");

        //Act
        var cmt = await db.ToCommentAsync(cmtDTO);

        //Assert
        cmtDTO.Should().NotBeNull();
        cmt.Should().BeNull();
    }

    [Fact]
    public async Task CommentAsyncToCommentDTOTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        dbOptions.SeedDatabase();
        var repo = new DatabaseRepository(dbOptions.BisonDbContext);
        var db = new CommentService(repo);

        var cmtList = await repo.GetCommentsForObservation(3);
        var cmt = cmtList[0];

        //Act
        var cmtDTO = ICommentService.ToCommentDTO(cmt);

        //Assert
        cmtDTO.Should().NotBeNull();
        cmt.Should().NotBeNull();
        cmt.Id.Should().Be(cmtDTO.Id);
        cmt.CreatedAt.ToString(IDatabaseRepository.DATE_FORMAT).Should().Be(cmtDTO.CreatedAt);
        cmt.UpdatedAt.ToString(IDatabaseRepository.DATE_FORMAT).Should().Be(cmtDTO.UpdatedAt);
        cmt.Observation.Id.Should().Be(cmtDTO.ObservationId);
        IUserService.ToUserDTO(cmt.Author).Should().Be(cmtDTO.Author);
        cmt.Text.Should().Be(cmtDTO.Comment);
    }

    // SubPosts
    [Fact]
    public async Task SubpostDTOToPostAsyncSuccessfulTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        dbOptions.SeedDatabase();
        var db = new ObservationService(new DatabaseRepository(dbOptions.BisonDbContext));

        var subPostDTOList = await db.GetSubPostsAsync(3);
        var postDTO = subPostDTOList[1]; // Using index 1 to improve branch coverage.

        //Act
        var post = await db.ToPostAsync(postDTO);

        //Assert
        postDTO.Should().NotBeNull();
        post.Should().NotBeNull();
        post.Id.Should().Be(postDTO.CommentDTO?.Id ?? postDTO.ProposalDTO?.Id);
        post.CreatedAt.ToString(IDatabaseRepository.DATE_FORMAT).Should().Be(postDTO.CommentDTO?.CreatedAt ?? postDTO.ProposalDTO?.CreatedAt);
        3.Should().Be(postDTO.ObservationId);
        IUserService.ToUserDTO(post.Author).Should().Be(postDTO.CommentDTO?.Author ?? postDTO.ProposalDTO?.Author);
        post.Text.Should().Be(postDTO.CommentDTO?.Comment ?? postDTO.ProposalDTO?.Text);
    }

    [Fact]
    public async Task CommentSubpostDTOToPostAsyncPostDoesNotExistTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        var db = new ObservationService(new DatabaseRepository(dbOptions.BisonDbContext));

        var user = new UserDTO("123", "name", "test@example.com");
        var subPostDTO = new SubPostDTO(123,
            new CommentDTO(1234, "", "time", false, 123, user, ""),
            null
        );

        //Act
        var post = await db.ToPostAsync(subPostDTO);

        //Assert
        subPostDTO.Should().NotBeNull();
        post.Should().BeNull();
    }

    [Fact]
    public async Task ProposalSubpostDTOToPostAsyncPostDoesNotExistTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        var db = new ObservationService(new DatabaseRepository(dbOptions.BisonDbContext));

        var user = new UserDTO("123", "name", "test@example.com");
        var subPostDTO = new SubPostDTO(123,
            null,
            new ProposalDTO(1234, "", "time", false, 123, user, new TaxonDTO("", "", null), "")
        );

        //Act
        var post = await db.ToPostAsync(subPostDTO);

        //Assert
        subPostDTO.Should().NotBeNull();
        post.Should().BeNull();
    }

    [Fact]
    public async Task PostAsyncToSubpostDTOTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        dbOptions.SeedDatabase();
        var repo = new DatabaseRepository(dbOptions.BisonDbContext);
        var db = new ObservationService(repo);

        var postList = await repo.GetSubpostsForObservation(3);
        var post = postList[0];

        //Act
        var postDTO = IObservationService.ToSubPostDTO(post);

        //Assert
        postDTO.Should().NotBeNull();
        post.Should().NotBeNull();
        post.Id.Should().Be(postDTO.CommentDTO?.Id ?? postDTO.ProposalDTO?.Id);
        post.CreatedAt.ToString(IDatabaseRepository.DATE_FORMAT).Should().Be(postDTO.CommentDTO?.CreatedAt ?? postDTO.ProposalDTO?.CreatedAt);
        post.UpdatedAt.ToString(IDatabaseRepository.DATE_FORMAT).Should().Be(postDTO.CommentDTO?.UpdatedAt ?? postDTO.ProposalDTO?.UpdatedAt);
        3.Should().Be(postDTO.ObservationId);
        IUserService.ToUserDTO(post.Author).Should().Be(postDTO.CommentDTO?.Author ?? postDTO.ProposalDTO?.Author);
        post.Text.Should().Be(postDTO.CommentDTO?.Comment ?? postDTO.ProposalDTO?.Text);
    }

    [Fact]
    public async Task InvalidPostAsyncToSubpostDTOTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        dbOptions.SeedDatabase();
        var repo = new DatabaseRepository(dbOptions.BisonDbContext);

        var post = await repo.GetObservation(3);

        //Act
        try
        {
            IObservationService.ToSubPostDTO(post);

            //Assert
            Assert.Fail("Should've thrown an exception by now lol");
        }
        catch (ArgumentException e)
        {
            e.ParamName.Should().Be("post");
            e.Message.Should().Be("Invalid subpost given (Parameter 'post')");
        }
    }

    [Fact]
    public async Task HasBothSubPostDTOAsyncToPostTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        var db = new ObservationService(databaseRepository: new DatabaseRepository(dbOptions.BisonDbContext));

        var user = new UserDTO("", "", "");
        var post = new SubPostDTO(
            1,
            new CommentDTO(2, "", "time", false, 1, user, ""),
            new ProposalDTO(3, "", "time", false, 1, user, new TaxonDTO("", "", null), "")
        );

        //Act
        try
        {
            await db.ToPostAsync(post);

            //Assert
            Assert.Fail("Should've thrown an exception by now lol");
        }
        catch (ArgumentException e)
        {
            e.Message.Should().Be("SubPostDTO contains either both or none of comment or proposal DTOs");
        }
    }
    [Fact]
    public async Task HasNoneSubPostDTOAsyncToPostTest()
    {
        //Arrange
        using var dbOptions = new DbOptions();
        var db = new ObservationService(databaseRepository: new DatabaseRepository(dbOptions.BisonDbContext));

        var user = new UserDTO("", "", "");
        var post = new SubPostDTO(1, null, null);

        //Act
        try
        {
            await db.ToPostAsync(post);

            //Assert
            Assert.Fail("Should've thrown an exception by now lol");
        }
        catch (ArgumentException e)
        {
            e.Message.Should().Be("SubPostDTO contains either both or none of comment or proposal DTOs");
        }
    }

    [Property]
    public async Task UserDataDTOGetsTheCorrectInformationTest(NonWhiteSpaceString observationText, NonWhiteSpaceString commentText, NonWhiteSpaceString proposalText)
    {
        // Arrange
        using var dbOptions = new DbOptions();
        dbOptions.SeedTaxonsOnly();
        var databaseRepository = new DatabaseRepository(dbOptions.BisonDbContext);
        var userDb = new UserService(databaseRepository, null);
        var obsDb = new ObservationService(databaseRepository);
        var cmtDb = new CommentService(databaseRepository);
        var pplDb = new ProposalService(databaseRepository);

        var user = await userDb.CreateUserAsync("testuser", "testuser@example.com", "testuser");
        var obs = await obsDb.CreateObservationAsync(user.Id, "MSTSNM:Arter:c18811f4-f785-ea11-aa77-501ac539d1ea", observationText.Item); // Sølvhejre Taxon ID
        var cmt = await cmtDb.CreateCommentAsync(user.Id, obs.Id, commentText.Item);
        var ppl = await pplDb.CreateProposalAsync(user.Id, obs.Id, "MSTSNM:Arter:c18811f4-f785-ea11-aa77-501ac539d1ea", proposalText.Item); // Sølvhejre Taxon ID

        // Act
        var userDataDTO = await userDb.GetUserDataAsync(user.Id);

        // Assert
        userDataDTO.Id.Should().Be(user.Id);
        userDataDTO.Name.Should().Be(user.Name);
        userDataDTO.Username.Should().Be(user.Username);
        userDataDTO.Email.Should().Be("testuser@example.com");
        userDataDTO.PostIds.Count().Should().Be(3);
        userDataDTO.PostIds.Select(p => p.Id).Contains(obs.Id).Should().BeTrue();
        userDataDTO.PostIds.Select(p => p.Id).Contains(cmt.Id).Should().BeTrue();
        userDataDTO.PostIds.Select(p => p.Id).Contains(ppl.Id).Should().BeTrue();
    }

    [Property]
    public async Task UserServiceDeletesDataDontKeepPostsTest(NonWhiteSpaceString observationText, NonWhiteSpaceString commentText, NonWhiteSpaceString proposalText)
    {
        // Arrange
        using var dbOptions = new DbOptions();
        dbOptions.SeedTaxonsOnly();
        var databaseRepository = new DatabaseRepository(dbOptions.BisonDbContext, null, new UpperInvariantLookupNormalizer());
        var userDb = new UserService(databaseRepository, null);
        var obsDb = new ObservationService(databaseRepository);
        var cmtDb = new CommentService(databaseRepository);
        var pplDb = new ProposalService(databaseRepository);

        var user = await userDb.CreateUserAsync("testusername", "testuser@example.com", "testuser");
        var obs = await obsDb.CreateObservationAsync(user.Id, "MSTSNM:Arter:c18811f4-f785-ea11-aa77-501ac539d1ea", observationText.Item); // Sølvhejre Taxon ID
        var cmt = await cmtDb.CreateCommentAsync(user.Id, obs.Id, commentText.Item);
        var ppl = await pplDb.CreateProposalAsync(user.Id, obs.Id, "MSTSNM:Arter:c18811f4-f785-ea11-aa77-501ac539d1ea", proposalText.Item); // Sølvhejre Taxon ID
        var userDataDTO = await userDb.GetUserDataAsync(user.Id);
        userDataDTO.Should().NotBeNull();
        (await userDb.GetUserByIdAsync(user.Id)).Should().NotBeNull();

        // Act
        var hasDeleted = await userDb.DeleteUserDataAsync(user.Id, false);

        // Assert
        hasDeleted.Should().BeTrue();

        try
        {
            var deletedUserDataDTO = await userDb.GetUserDataAsync(user.Id);
            deletedUserDataDTO.Id.Should().Be(user.Id);
            deletedUserDataDTO.Name.Should().NotBe(user.Name);
            deletedUserDataDTO.Username.Should().NotBe(user.Username);
            deletedUserDataDTO.Email.Should().NotBe("testuser@example.com");
            deletedUserDataDTO.PostIds.Count().Should().Be(3);
            foreach (PostDataDTO postDTO in deletedUserDataDTO.PostIds)
            {
                var post = await databaseRepository.GetPost(postDTO.Id);

                switch (postDTO.Type)
                {
                    case "Observation":
                        post.Text.Should().NotBe(obs.Description);
                        break;
                    case "Comment":
                        post.Text.Should().NotBe(cmt.Comment);
                        break;
                    case "Proposal":
                        post.Text.Should().NotBe(ppl.Text);
                        break;
                }
            }
        }
        catch (ArgumentException ae)
        {
            Assert.Fail("User Id should not be null; " + ae.Message);
        }
        catch (UserDoesNotExistException ue)
        {
            Assert.Fail("User Id should still be connected to empty user; " + ue.Message);
        }
    }

    [Property]
    public async Task UserServiceDeletesDataDoKeepPostsTest(NonWhiteSpaceString observationText, NonWhiteSpaceString commentText, NonWhiteSpaceString proposalText)
    {
        // Arrange
        using var dbOptions = new DbOptions();
        dbOptions.SeedTaxonsOnly();
        var databaseRepository = new DatabaseRepository(dbOptions.BisonDbContext, null, new UpperInvariantLookupNormalizer());
        var userDb = new UserService(databaseRepository, null);
        var obsDb = new ObservationService(databaseRepository);
        var cmtDb = new CommentService(databaseRepository);
        var pplDb = new ProposalService(databaseRepository);

        var user = await userDb.CreateUserAsync("testusername", "testuser@example.com", "testuser");
        var obs = await obsDb.CreateObservationAsync(user.Id, "MSTSNM:Arter:c18811f4-f785-ea11-aa77-501ac539d1ea", observationText.Item); // Sølvhejre Taxon ID
        var cmt = await cmtDb.CreateCommentAsync(user.Id, obs.Id, commentText.Item);
        var ppl = await pplDb.CreateProposalAsync(user.Id, obs.Id, "MSTSNM:Arter:c18811f4-f785-ea11-aa77-501ac539d1ea", proposalText.Item); // Sølvhejre Taxon ID
        var userDataDTO = await userDb.GetUserDataAsync(user.Id);
        userDataDTO.Should().NotBeNull();
        (await userDb.GetUserByIdAsync(user.Id)).Should().NotBeNull();

        // Act
        var hasDeleted = await userDb.DeleteUserDataAsync(user.Id, true);

        // Assert
        hasDeleted.Should().BeTrue();

        try
        {
            var deletedUserDataDTO = await userDb.GetUserDataAsync(user.Id);
            deletedUserDataDTO.Id.Should().Be(user.Id);
            deletedUserDataDTO.Name.Should().NotBe(user.Name);
            deletedUserDataDTO.Username.Should().NotBe(user.Username);
            deletedUserDataDTO.Email.Should().NotBe("testuser@example.com");
            deletedUserDataDTO.PostIds.Count().Should().Be(3);
            foreach (PostDataDTO postDTO in deletedUserDataDTO.PostIds)
            {
                var post = await databaseRepository.GetPost(postDTO.Id);

                switch (postDTO.Type)
                {
                    case "Observation":
                        post.Text.Should().Be(obs.Description);
                        break;
                    case "Comment":
                        post.Text.Should().Be(cmt.Comment);
                        break;
                    case "Proposal":
                        post.Text.Should().Be(ppl.Text);
                        break;
                }
            }
        }
        catch (ArgumentException ae)
        {
            Assert.Fail("User Id should not be null; " + ae.Message);
        }
        catch (UserDoesNotExistException ue)
        {
            Assert.Fail("User Id should still be connected to empty user; " + ue.Message);
        }
    }
}
