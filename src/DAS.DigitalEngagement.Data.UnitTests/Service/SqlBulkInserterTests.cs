using System.Data;
using DAS.DigitalEngagement.CampaignInterest.Data.Helpers;
using DAS.DigitalEngagement.CampaignInterest.Data.Service;
using Microsoft.Extensions.Logging;
using Moq;

namespace DAS.DigitalEngagement.CampaignInterest.Data.UnitTests.Service;

[TestFixture]
public class SqlBulkInserterTests
{
    private Mock<ISqlConnectionFactory> _connectionFactoryMock = null!;
    private SqlBulkInserter _sut = null!;

    [SetUp]
    public void SetUp()
    {
        _connectionFactoryMock = new Mock<ISqlConnectionFactory>();
        _sut = new SqlBulkInserter(
            Mock.Of<ILogger<SqlBulkInserter>>(),
            _connectionFactoryMock.Object);
    }

    [TestCase("")]
    [TestCase("   ")]
    public async Task BulkInsertAsync_Throws_WhenDestinationTableIsBlank(string destinationTable)
    {
        var exception = await Assert.ThrowsAsync<ArgumentException>(async () =>
            await _sut.BulkInsertAsync(destinationTable, new DataTable()));

        Assert.That(exception!.ParamName, Is.EqualTo("destinationTable"));
        _connectionFactoryMock.Verify(
            factory => factory.CreateConnectionAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task BulkInsertAsync_Throws_WhenDestinationTableIsNull()
    {
        var exception = await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await _sut.BulkInsertAsync(null!, new DataTable()));

        Assert.That(exception!.ParamName, Is.EqualTo("destinationTable"));
        _connectionFactoryMock.Verify(
            factory => factory.CreateConnectionAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task BulkInsertAsync_Throws_WhenTableIsNull()
    {
        var exception = await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await _sut.BulkInsertAsync(ImportTableNames.Contacts, null!));

        Assert.That(exception!.ParamName, Is.EqualTo("table"));
        _connectionFactoryMock.Verify(
            factory => factory.CreateConnectionAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task BulkInsertAsync_DoesNotOpenConnection_WhenTableIsEmpty(bool ignoreDuplicates)
    {
        var emptyTable = new DataTable();

        if (ignoreDuplicates)
        {
            await _sut.BulkInsertIgnoringDuplicatesAsync(ImportTableNames.Contacts, emptyTable);
        }
        else
        {
            await _sut.BulkInsertAsync(ImportTableNames.Contacts, emptyTable);
        }

        _connectionFactoryMock.Verify(
            factory => factory.CreateConnectionAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task BulkInsertAsync_AllowsDestinationTableWithDifferentCasing()
    {
        await _sut.BulkInsertAsync("IMPORT.contacts", new DataTable());

        _connectionFactoryMock.Verify(
            factory => factory.CreateConnectionAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task BulkInsertAsync_Throws_WhenDestinationTableIsNotAllowlisted()
    {
        var exception = await Assert.ThrowsAsync<ArgumentException>(async () =>
            await _sut.BulkInsertAsync("dbo.Unapproved", new DataTable()));

        Assert.That(exception!.ParamName, Is.EqualTo("destinationTable"));
        _connectionFactoryMock.Verify(
            factory => factory.CreateConnectionAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task BulkInsertIgnoringDuplicatesAsync_Throws_WhenDestinationTableIsNotAllowlisted()
    {
        var exception = await Assert.ThrowsAsync<ArgumentException>(async () =>
            await _sut.BulkInsertIgnoringDuplicatesAsync("dbo.Unapproved", new DataTable()));

        Assert.That(exception!.ParamName, Is.EqualTo("destinationTable"));
        _connectionFactoryMock.Verify(
            factory => factory.CreateConnectionAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task QueryExistingIdsAsync_ReturnsEmptySet_WithoutOpeningConnection_WhenIdsAreEmpty()
    {
        var result = await _sut.QueryExistingIdsAsync(ImportTableNames.Contacts, Array.Empty<long>());

        Assert.That(result, Is.Empty);
        _connectionFactoryMock.Verify(
            factory => factory.CreateConnectionAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task QueryExistingIdsAsync_ReturnsEmptySet_WhenIdsAreNull()
    {
        var result = await _sut.QueryExistingIdsAsync(ImportTableNames.Contacts, null!);

        Assert.That(result, Is.Empty);
        _connectionFactoryMock.Verify(
            factory => factory.CreateConnectionAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task QueryExistingIdsAsync_Throws_WhenDestinationTableIsNotAllowlisted()
    {
        var exception = await Assert.ThrowsAsync<ArgumentException>(async () =>
            await _sut.QueryExistingIdsAsync("dbo.Unapproved", [1L]));

        Assert.That(exception!.ParamName, Is.EqualTo("destinationTable"));
        _connectionFactoryMock.Verify(
            factory => factory.CreateConnectionAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
