using premiumclasstravel.bo;
using premiumclasstravel.dal;
using System.Collections.Generic;

namespace premiumclasstravel.bal
{
    public class TipoDocumentoBAL
    {
        private TipoDocumentoDAL dal = new TipoDocumentoDAL();

        public List<TipoDocumentoBO> MostrarTipoDocumento()
        {
            return dal.MostrarTipoDocumento();
        }

        public bool RegistrarTipoDocumento(TipoDocumentoBO obj)
        {
            return dal.RegistrarTipoDocumento(obj);
        }

        public bool ActualizarTipoDocumento(TipoDocumentoBO obj)
        {
            return dal.ActualizarTipoDocumento(obj);
        }

        public bool EliminarTipoDocumento(TipoDocumentoBO obj)
        {
            return dal.EliminarTipoDocumento(obj);
        }
        public int MostrarCodigoTipoDocumento()
        {
            return dal.MostrarCodigoTipoDocumento();
        }
    }
}
