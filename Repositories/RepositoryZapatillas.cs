using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Numerics;
using ZapasPractica.Data;
using ZapasPractica.Models;

#region PROCEDURE
//CREATE PROCEDURE SP_IMAGENES_ZAPATILLAS
//(@IDPRODUCTO INT, @POSICION INT)
//AS
//    SELECT IDIMAGEN, IDPRODUCTO, IMAGEN FROM
//		(SELECT CAST(
//			ROW_NUMBER() OVER(ORDER BY IDIMAGEN) AS INT) 
//			AS POSICION,
//            IDIMAGEN, IDPRODUCTO, IMAGEN
//		FROM IMAGENESZAPASPRACTICA
//		WHERE IDPRODUCTO = @IDPRODUCTO) AS QUERY
//	WHERE QUERY.POSICION = @POSICION 
//GO
#endregion

namespace ZapasPractica.Repositories
{
    public class RepositoryZapatillas
    {
        private ZapatillasContext context;

        public RepositoryZapatillas(ZapatillasContext context)
        {
            this.context = context;
        }

        public async Task<List<Zapatilla>> GetZapatillasAsync()
        {
            var consulta = from datos in this.context.Zapatillas select datos;
            return await consulta.ToListAsync();
        }
        public async Task<Zapatilla> GetZapatillasDetailsAsync(int id)
        {
            var consulta = from datos in this.context.Zapatillas
                           where datos.IdProducto == id
                           select datos;
            return await consulta.FirstOrDefaultAsync();
        }
        public async Task<int> GetImagenesXZapatillaCountAsync(int id)
        {
            return await this.context.Imagenes.Where(z => z.IdProducto == id).CountAsync();
        }

        public async Task<List<ImagenZapatilla>> GetImagenesXZapatillaAsync(int? id, int posicion)
        {
            string sql = "SP_IMAGENES_ZAPATILLAS @idproducto , @posicion";
            SqlParameter pamId = new SqlParameter("@idproducto", id);
            SqlParameter pamPos = new SqlParameter("@posicion", posicion);
            var consulta = this.context.Imagenes.FromSqlRaw(sql, pamId, pamPos);
            return await consulta.ToListAsync();
        }
    }
}
