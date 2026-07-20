using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infraestructure.Configuration;

public class CarreraConfiguracion : IEntityTypeConfiguration<Carreras>
{
    void IEntityTypeConfiguration<Carreras>.Configure(EntityTypeBuilder<Carreras> builder)
    {

        builder.ToTable("Carrera");
        builder.HasKey(c => c.IdCarreras);

       
            



    }
}