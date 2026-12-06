using Microsoft.Extensions.Logging.Abstractions;
using RepairIT.RepairService.Data;
using RepairIT.RepairService.Services;
using RepairIT.RepairService.Tests.Outils;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Tests.Services;

// Tests du service réparation : enregistrement, clôture et archivage
public class ReparationServiceTests
{
    private static ReparationService CreerService(RepairDbContext contexte)
    {
        return new ReparationService(contexte, NullLogger<ReparationService>.Instance);
    }

    // Ajoute un client en base pour pouvoir lui rattacher des réparations
    private static Client AjouterClient(RepairDbContext contexte)
    {
        var client = new Client { Nom = "Durand", Prenom = "Paul", Telephone = "0600000000", Email = "paul@mail.fr", AdressePostale = "Lyon" };
        contexte.Clients.Add(client);
        contexte.SaveChanges();
        return client;
    }

    [Fact]
    public async Task EnregistrerAsync_ClientExistant_CreeUneReparationEnAttente()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        var client = AjouterClient(contexte);
        var reparation = await CreerService(contexte).EnregistrerAsync(ContexteDeTest.CreerReparationRequest(client.Id));
        Assert.NotNull(reparation);
        Assert.Equal(StatutReparation.EnAttente, reparation.Statut);
        Assert.Null(reparation.DateCloture);
        Assert.False(reparation.EstArchivee);
    }

    [Fact]
    public async Task EnregistrerAsync_ClientInexistant_RetourneNull()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        var reparation = await CreerService(contexte).EnregistrerAsync(ContexteDeTest.CreerReparationRequest(999));
        Assert.Null(reparation);
        Assert.Empty(contexte.Reparations);
    }

    [Fact]
    public async Task CloturerAsync_ReparationOuverte_PasseEnTermineAvecLeMontant()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        var service = CreerService(contexte);
        var reparation = await service.EnregistrerAsync(ContexteDeTest.CreerReparationRequest(AjouterClient(contexte).Id));
        var cloturee = await service.CloturerAsync(reparation!.Id, new ClotureRequest { Montant = 89.90m });
        Assert.NotNull(cloturee);
        Assert.Equal(StatutReparation.Termine, cloturee.Statut);
        Assert.Equal(89.90m, cloturee.Montant);
        Assert.NotNull(cloturee.DateCloture);
    }

    [Fact]
    public async Task CloturerAsync_DejaCloturee_LeveUneException()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        var service = CreerService(contexte);
        var reparation = await service.EnregistrerAsync(ContexteDeTest.CreerReparationRequest(AjouterClient(contexte).Id));
        await service.CloturerAsync(reparation!.Id, new ClotureRequest { Montant = 50m });
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CloturerAsync(reparation.Id, new ClotureRequest { Montant = 60m }));
    }

    [Fact]
    public async Task CloturerAsync_Inexistante_RetourneNull()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        Assert.Null(await CreerService(contexte).CloturerAsync(999, new ClotureRequest { Montant = 10m }));
    }

    [Fact]
    public async Task ArchiverAsync_NonCloturee_LeveUneException()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        var service = CreerService(contexte);
        var reparation = await service.EnregistrerAsync(ContexteDeTest.CreerReparationRequest(AjouterClient(contexte).Id));
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.ArchiverAsync(reparation!.Id));
    }

    [Fact]
    public async Task ArchiverAsync_Cloturee_PasseDansLesArchives()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        var service = CreerService(contexte);
        var reparation = await service.EnregistrerAsync(ContexteDeTest.CreerReparationRequest(AjouterClient(contexte).Id));
        await service.CloturerAsync(reparation!.Id, new ClotureRequest { Montant = 50m });
        var archivee = await service.ArchiverAsync(reparation.Id);
        Assert.True(archivee!.EstArchivee);
        Assert.Empty(await service.ListerAsync(false));
        Assert.Single(await service.ListerAsync(true));
    }

    [Fact]
    public async Task ArchiverAsync_DejaArchivee_LeveUneException()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        var service = CreerService(contexte);
        var reparation = await service.EnregistrerAsync(ContexteDeTest.CreerReparationRequest(AjouterClient(contexte).Id));
        await service.CloturerAsync(reparation!.Id, new ClotureRequest { Montant = 50m });
        await service.ArchiverAsync(reparation.Id);
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.ArchiverAsync(reparation.Id));
    }

    [Fact]
    public async Task ArchiverAsync_Inexistante_RetourneNull()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        Assert.Null(await CreerService(contexte).ArchiverAsync(999));
    }

    [Fact]
    public async Task TrouverParIdAsync_RetourneLaReparationOuNull()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        var service = CreerService(contexte);
        var reparation = await service.EnregistrerAsync(ContexteDeTest.CreerReparationRequest(AjouterClient(contexte).Id));
        Assert.NotNull(await service.TrouverParIdAsync(reparation!.Id));
        Assert.Null(await service.TrouverParIdAsync(999));
    }
}
