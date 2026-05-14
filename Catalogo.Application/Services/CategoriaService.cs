using AutoMapper;
using Catalogo.Application.Common;
using Catalogo.Application.DTOs;
using Catalogo.Application.Interfaces;
using Catalogo.Domain.Entities;
using Catalogo.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Catalogo.Application.Services;

public class CategoriaService(ICategoriaRepository categoryRepository,
    IMapper mapper,
    ICacheService cacheService) : ICategoriaService
{
    private ICategoriaRepository _categoryRepository = categoryRepository;
    private readonly IMapper _mapper = mapper;
    private readonly ICacheService _cacheService = cacheService;

    public async Task<IEnumerable<CategoriaDTO>> GetCategorias()
    {
        return await _cacheService.GetOrCreateAsync(CacheKeys.Categorias(), async () =>
        {
            var categoryEntities = await _categoryRepository.GetCategoriasAsync();
            return _mapper.Map<IEnumerable<CategoriaDTO>>(categoryEntities);
        }, CacheProfiles.Default);
    }

    public async Task<CategoriaDTO> GetById(int? id)
    {
        if (id is null)
            throw new ArgumentNullException(nameof(id));

        return await _cacheService.GetOrCreateAsync(CacheKeys.Categoria(id), async () =>
        {
            var categoryEntity = await _categoryRepository.GetByIdAsync(id);
            return _mapper.Map<CategoriaDTO>(categoryEntity);
        }, CacheProfiles.Default);
    }

    public async Task Add(CategoriaDTO categoryDto)
    {
        var categoryEntity = _mapper.Map<Categoria>(categoryDto);
        await _categoryRepository.CreateAsync(categoryEntity);
        await _cacheService.RemoveAsync(CacheKeys.Categorias());
        await _cacheService.SetAsync(CacheKeys.Categoria(categoryEntity.Id), categoryEntity, CacheProfiles.Default);
    }


    public async Task Update(CategoriaDTO categoryDto)
    {
        var categoryEntity = _mapper.Map<Categoria>(categoryDto);
        await _categoryRepository.UpdateAsync(categoryEntity);
        await _cacheService.RemoveAsync(CacheKeys.Categorias());
        await _cacheService.SetAsync(CacheKeys.Categoria(categoryEntity.Id), categoryEntity, CacheProfiles.Default);
    }

    public async Task Remove(int? id)
    {
        var categoryEntity = _categoryRepository.GetByIdAsync(id).Result;
        await _categoryRepository.RemoveAsync(categoryEntity);
        await _cacheService.RemoveAsync(CacheKeys.Categoria(categoryEntity.Id));
        await _cacheService.RemoveAsync(CacheKeys.Categorias());
    }
}
