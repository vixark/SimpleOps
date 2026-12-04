// Copyright Notice:
//
// SimpleOps® is a free ERP software for small businesses and independents.
// Copyright© 2021 Vixark (vixark@outlook.com).
// For more information about SimpleOps®, see https://simpleops.net.
//
// This program is free software: you can redistribute it and/or modify it under the terms of the GNU Affero
// General Public License as published by the Free Software Foundation, either version 3 of the License, or
// (at your option) any later version.
//
// This program is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY, without even the
// implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the GNU Affero General Public
// License for more details.
//
// You should have received a copy of the GNU Affero General Public License along with this program. If not,
// see https://www.gnu.org/licenses.
//
// This License does not grant permission to use the trade names, trademarks, service marks, or product names
// of the Licensor, except as required for reasonable and customary use in describing the origin of the Work
// and reproducing the content of the NOTICE file.
//
// Removing or changing the above text is not allowed.
//

using System;
using System.Collections.Generic;
using System.Text;
using static SimpleOps.Global;



namespace SimpleOps.Integración {



    class DatosNotaCrédito : DatosDocumento {


        #region Propiedades

        public RazónNotaCrédito Razón { get; set; } = RazónNotaCrédito.DevoluciónParcial; // A partir de mayo de 2024 se cambió la razón predeterminada de Otra a DevoluciónParcial porque la DIAN eliminó la opción de Otra.

        public string VentaPrefijo { get; set; } = "";

        public int VentaNúmero { get; set; }

        public DateTime VentaFechaHora { get; set; }

        public DateTime? InicioPeríodoDescuento { get; set; }

        public DateTime? FinPeríodoDescuento { get; set; }

        public List<DatosLíneaProducto> Líneas { get; set; } = null!; // Nunca es nulo (podría ser lista vacía), solo es para que no saque advertencia.

        #endregion Propiedades>


    } // DatosNotaCrédito>



} // SimpleOps.Integración>
