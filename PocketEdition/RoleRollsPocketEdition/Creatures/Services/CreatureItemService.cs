using Microsoft.EntityFrameworkCore;
using RoleRollsPocketEdition.Core.Abstractions;
using RoleRollsPocketEdition.Core.EntityFramework;
using RoleRollsPocketEdition.Infrastructure;
using RoleRollsPocketEdition.Itens.Dtos;
using RoleRollsPocketEdition.Itens.Services;

namespace RoleRollsPocketEdition.Creatures.Services;

public interface ICreatureItemService
{
    Task<ItemModel?> Instantiate(Guid campaignId, Guid creatureId, ItemInstantiateInput input);
    Task Destroy(Guid campaignId, Guid creatureId, Guid id);
    Task Update(Guid campaignId, Guid creatureId, Guid id, ItemInstanceUpdate input);
}

public class CreatureItemService : ICreatureItemService, ITransientDependency
{
    private readonly RoleRollsDbContext _context;
    private readonly IItemService _itemService;
    private readonly IUnitOfWork _unitOfWork;

    public CreatureItemService(RoleRollsDbContext dbContext, IItemService itemServic, IUnitOfWork unitOfWork)
    {
        _context = dbContext;
        _itemService = itemServic;
        _unitOfWork = unitOfWork;
    }
    public async Task<ItemModel?> Instantiate(Guid campaignId, Guid creatureId, ItemInstantiateInput input)
    {
        var template = await _context.ItemTemplates.SingleAsync(x => x.Id == input.TemplateId && x.CampaignId == campaignId);
        var creature = await _context.Creatures
            .Include(creature => creature.Inventory)
            .ThenInclude(inventory => inventory.Items)
            .SingleAsync(x => x.Id == creatureId);
        var item = template.Instantiate(input) ?? throw new InvalidOperationException("Template did not create an item instance.");
        if (creature.Inventory.Id == Guid.Empty)
        {
            creature.Inventory.Id = Guid.NewGuid();
            creature.Inventory.CreatureId = creatureId;
            creature.Inventory.Creature  = creature;
            await _context.Inventory.AddAsync(creature.Inventory);
            await _context.SaveChangesAsync();
        }
        creature.AddItemToInventory(item);
        using var transaction = _unitOfWork.Begin();
        _context.Creatures.Update(creature);
        await _context.ItemInstances.AddAsync(item);
        await _unitOfWork.CommitAsync();

        return ItemModel.FromItem(item);
    }   
    public async Task Destroy(Guid campaignId, Guid creatureId, Guid id)
    {
        var creature = await _context.Creatures
            .Include(creature => creature.Inventory)
            .ThenInclude(inventory => inventory.Items)     
            .SingleAsync(x => x.Id == creatureId);
        var item = creature.Inventory.Items.Single(x => x.Id == id);
        creature.Destroy(item);
        using var transaction = _unitOfWork.Begin();
        _context.ItemInstances.Remove(item);
        _context.Creatures.Update(creature);
        await _unitOfWork.CommitAsync();
    }    
    public async Task Update(Guid campaignId, Guid creatureId, Guid id, ItemInstanceUpdate input)
    {
        var item = await _context.ItemInstances.SingleAsync(x => x.Id == id);
        var creature = await _context.Creatures
            .Include(creature => creature.Inventory)
            .ThenInclude(inventory => inventory.Items)
            .SingleAsync(x => x.Id == creatureId);
        item.Update(input);
        using var transaction = _unitOfWork.Begin();
        _context.ItemInstances.Remove(item);
        _context.Creatures.Update(creature);
        await _unitOfWork.CommitAsync();
    }
}
