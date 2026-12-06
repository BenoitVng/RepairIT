using Microsoft.Extensions.Logging.Abstractions;
using RepairIT.RepairService.Data;
using RepairIT.RepairService.Services;
using RepairIT.RepairService.Tests.Outils;

namespace RepairIT.RepairService.Tests.Services;

// Tests du service client avec une base EF Core en mémoire
public class ClientServiceTests
{
    private static ClientService CreerService(RepairDbContext contexte)
    {
        return new ClientService(contexte, NullLogger<ClientService>.Instance);
    }

    [Fact]
    public async Task AjouterAsync_EnregistreLeClientEtNettoieLEmail()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        var service = CreerService(contexte);
        var client = await service.AjouterAsync(ContexteDeTest.CreerClientRequest(email: " Paul.Durand@Mail.fr "));
        Assert.True(client.Id > 0);
        Assert.Equal("paul.durand@mail.fr", client.Email);
        Assert.Single(contexte.Clients);
    }

    [Fact]
    public async Task ListerAsync_RetourneLesClientsTriesParNom()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        contexte.Clients.AddRange(RepairSeedData.Clients());
        contexte.SaveChanges();
        var clients = await CreerService(contexte).ListerAsync();
        Assert.Equal(4, clients.Count);
        Assert.Equal("Garcia", clients.First().Nom);
    }

    [Fact]
    public async Task TrouverParIdAsync_RetourneLeClientOuNull()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        var service = CreerService(contexte);
        var client = await service.AjouterAsync(ContexteDeTest.CreerClientRequest());
        Assert.NotNull(await service.TrouverParIdAsync(client.Id));
        Assert.Null(await service.TrouverParIdAsync(999));
    }

    [Fact]
    public async Task ModifierAsync_ClientExistant_MetAJourLesChamps()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        var service = CreerService(contexte);
        var client = await service.AjouterAsync(ContexteDeTest.CreerClientRequest());
        var modifie = await service.ModifierAsync(client.Id, ContexteDeTest.CreerClientRequest(nom: "Martin"));
        Assert.NotNull(modifie);
        Assert.Equal("Martin", modifie.Nom);
    }

    [Fact]
    public async Task ModifierAsync_ClientInexistant_RetourneNull()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        var modifie = await CreerService(contexte).ModifierAsync(999, ContexteDeTest.CreerClientRequest());
        Assert.Null(modifie);
    }

    [Fact]
    public async Task ExporterCsvAsync_ContientLEnteteEtUneLigneParClient()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        var service = CreerService(contexte);
        await service.AjouterAsync(ContexteDeTest.CreerClientRequest());
        var csv = await service.ExporterCsvAsync();
        var lignes = csv.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal("Id;Nom;Prenom;Telephone;Email;AdressePostale", lignes[0]);
        Assert.Equal(2, lignes.Length);
    }

    [Fact]
    public async Task ExporterCsvAsync_RemplaceLesPointsVirgulesDansLesValeurs()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        var service = CreerService(contexte);
        var request = ContexteDeTest.CreerClientRequest();
        request.AdressePostale = "3 place Bellecour; Lyon";
        await service.AjouterAsync(request);
        var csv = await service.ExporterCsvAsync();
        Assert.Contains("3 place Bellecour, Lyon", csv);
    }
}
