using AutoMapper;
using BankIO.ContaCorrente.Domain.Enums;
using BankIO.ContaCorrente.Domain.ValueObjects;
using BankIO.ContaCorrente.Infrastructure.Persistence.Entities;
using Conta = BankIO.ContaCorrente.Domain.Entities.ContaCorrente;
using Movimento = BankIO.ContaCorrente.Domain.Entities.Movimento;

namespace BankIO.ContaCorrente.Infrastructure.Mapping;

public sealed class ContaCorrenteMappingProfile : Profile
{
    public ContaCorrenteMappingProfile()
    {
        CreateMap<Conta, ContaCorrenteEntity>()
            .ForMember(dest => dest.Senha, opt => opt.MapFrom(src => src.Senha.Hash))
            .ForMember(dest => dest.Salt, opt => opt.MapFrom(src => src.Senha.Salt))
            .ForMember(dest => dest.Movimentos, opt => opt.Ignore());

        CreateMap<ContaCorrenteEntity, Conta>()
            .ConstructUsing(src => Conta.Reconstituir(
                src.Id, src.Numero, src.Nome, Senha.FromHash(src.Senha, src.Salt), src.Ativo))
            .ForAllMembers(opt => opt.Ignore());

        CreateMap<Movimento, MovimentoEntity>()
            .ForMember(dest => dest.TipoMovimento, opt => opt.MapFrom(src => src.Tipo.ToCodigo()))
            .ForMember(dest => dest.ContaCorrente, opt => opt.Ignore());

        CreateMap<MovimentoEntity, Movimento>()
            .ConstructUsing(src => Movimento.Reconstituir(
                src.Id,
                src.IdContaCorrente,
                TipoMovimentoExtensions.FromCodigo(src.TipoMovimento).Value,
                src.Valor,
                src.DataMovimento))
            .ForAllMembers(opt => opt.Ignore());
    }
}
