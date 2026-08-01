using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAC.Application.Interfaces
{
    public interface IEmailService
    {
        Task NotificarNuevoRegistroAsync(
            string razonSocial,
            string cuit,
            string email,
            string telefono);

        Task NotificarResultadoRegistroAsync(
            string email,
            string razonSocial,
            bool aprobado);
    }
}
