using baYan.Application.Featuers.POS.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.POS.Commands.AddNew
{
    public record  AddNewPosCommand(AddPosDto PosDto) : IRequest<(bool Sucses , int Id )>;
    
}
