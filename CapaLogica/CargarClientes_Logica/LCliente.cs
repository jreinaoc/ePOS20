using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Text;
using System.Windows.Forms;
using CapaEntidades;
using CapaDatos.CargarClientes_Datos;
using CapaDatos.Conexion;

namespace CapaLogica.CargarClientes_Logica
{
    public class L_Cliente
    {
        D_Clientes _D_Cliente = new D_Clientes();
        public readonly StringBuilder stringBuilder = new StringBuilder();


        public string GuardarCliente(TB_CTEPPAL cliente)
        {
            stringBuilder.Clear();
            try
            {
                _D_Cliente.InsertarCliente(cliente);
                return "Guardado";
            }
            catch (Exception ex)
            {
                return $"Error al guardar el cliente: {ex.Message}";
            }
        }

        public void CargarClientes(DataGridView DgvCliente, List<TB_CTEPPAL> listaClientes, string filtro, RadioButton Rd_Pnl3_Cedula, RadioButton Rd_Pnl3_Nombre)
        {
            Conexion cn = new Conexion(); // Instancia de tu clase de conexión
            SqlConnection connection = null;
            SqlCommand command = null;
            SqlTransaction transaction = null;

            try
            {
                connection = cn.LeerCadena();
                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }
                command = connection.CreateCommand();
                transaction = connection.BeginTransaction(); // Iniciar la transacción
                command.Connection = connection;
                command.Transaction = transaction;
                command.Parameters.Clear();
                command.CommandTimeout = 120;

                // Determinar los booleanos para el filtro según los RadioButtons
                bool buscarPorCedula = Rd_Pnl3_Cedula.Checked;
                bool buscarPorNombre = Rd_Pnl3_Nombre.Checked;

                // *** Llamar al método ObtenerClientes con los nuevos parámetros ***
                var clientesObtenidos = _D_Cliente.ObtenerClientes(filtro, buscarPorCedula, buscarPorNombre, command);

                // Limpiar la lista pasada como parámetro y llenarla con los nuevos datos
                listaClientes.Clear();
                if (clientesObtenidos != null)
                {
                    listaClientes.AddRange(clientesObtenidos);
                }

                // Asignar la lista como fuente de datos del DataGridView
                // Es crucial que DgvCliente.DataSource esté enlazado a una BindingList<TB_CTEPPAL>
                // si quieres que los cambios en listaClientes se reflejen automáticamente.
                // Si listaClientes es solo List<TB_CTEPPAL>, necesitarás reasignar el DataSource.
                DgvCliente.DataSource = null; // Desvincular para forzar actualización
                DgvCliente.DataSource = listaClientes; // Vincular la lista (ahora filtrada)

                // Si hay errores en la capa de datos, se reflejarán en _D_Cliente.stringBuilder
                if (_D_Cliente.stringBuilder.Length == 0) // No hay errores de la capa de datos
                {
                    transaction.Commit(); // Confirmar la transacción si todo fue bien
                }
                else
                {
                    // Si la capa de datos reportó un error, revertir y mostrarlo
                    transaction.Rollback();
                    stringBuilder.AppendLine(_D_Cliente.stringBuilder.ToString()); // Copiar el error
                    MessageBox.Show(_D_Cliente.stringBuilder.ToString(), "Error al Cargar Clientes", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                // Opcional: Si no se encontraron clientes, puedes mostrar un mensaje
                if (listaClientes.Count == 0 && _D_Cliente.stringBuilder.Length == 0)
                {
                    //MessageBox.Show("No se encontraron clientes con el filtro especificado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                stringBuilder.AppendLine(string.Format("Error al cargar clientes: {0}", ex.Message));
                if (transaction != null)
                {
                    transaction.Rollback(); // Revertir la transacción en caso de error en la capa lógica
                }
                MessageBox.Show(stringBuilder.ToString(), "Error al Cargar Clientes", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connection != null && connection.State == ConnectionState.Open)
                {
                    connection.Close(); // Asegúrate de cerrar la conexión
                }
            }
        }


        public string GuardarClienteP(TB_CTEPPAL cliente)
        {
            stringBuilder.Clear();
            try
            {
                _D_Cliente.InsertarClienteP(cliente);
                return "Guardado";
            }
            catch (Exception ex)
            {
                return $"Error al guardar el cliente: {ex.Message}";
            }
        }

        //public void CargarClientes(DataGridView DgvCliente, List<TB_CTEPPAL> listaClientes, string filtro, RadioButton Rd_Pnl3_Cedula, RadioButton Rd_Pnl3_Nombre,)
        //{

        //    Conexion cn = new Conexion();
        //    SqlConnection connection = cn.LeerCadena();
        //    SqlCommand command = connection.CreateCommand();
        //    SqlTransaction transaction;

        //    // Iniciar la transacción
        //    transaction = connection.BeginTransaction();
        //    command.Connection = connection;
        //    command.Transaction = transaction;
        //    command.Parameters.Clear();
        //    command.CommandTimeout = 120;

        //    try
        //    {
        //        // Obtener los clientes desde la base de datos
        //        var clientesObtenidos = _D_Cliente.ObtenerClientes(command);

        //        // Limpiar la lista pasada como parámetro y llenarla con los nuevos datos
        //        listaClientes.Clear(); // Limpiar la lista para evitar duplicados
        //        listaClientes.AddRange(clientesObtenidos); // Agregar los datos obtenidos

        //        // Asignar la lista como fuente de datos del DataGridView
        //        if (listaClientes != null && listaClientes.Count > 0 && _D_Cliente.stringBuilder.Length == 0)
        //        {
        //            // DgvCliente.DataSource = listaClientes; // Se comenta para permitir personalización en la UI
        //            // Confirmar la transacción
        //            transaction.Commit();
        //        }
        //        else
        //        {
        //            // DgvCliente.DataSource = null; // Si no hay datos, limpiar el DataGridView
        //            _D_Cliente.stringBuilder.AppendLine("No se pudieron cargar los clientes correctamente.");
        //            transaction.Rollback();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        stringBuilder.Append(Environment.NewLine + string.Format("Error al cargar clientes: {0}", ex.Message));
        //        transaction.Rollback();
        //    }
        //}
   


        public void FiltrarClientes(string filtro, RadioButton Rd_Pnl3_Cedula, RadioButton Rd_Pnl3_Nombre, DataGridView Dgv_Pnl3_Cliente, List<TB_CTEPPAL> listaClientes, List<TB_CTEPPAL> listaTemporal)
        {
            // Verificar si el filtro está vacío
            if (string.IsNullOrWhiteSpace(filtro))
            {
                // Restablecer la información original en el DataGridView
                listaTemporal = new List<TB_CTEPPAL>(listaClientes); // Restaurar desde la lista original
                Dgv_Pnl3_Cliente.DataSource = listaTemporal;
                return;
            }

            // Convertir el filtro a minúsculas para una búsqueda insensible a mayúsculas
            filtro = filtro.ToLower();

            // Crear una lista para almacenar los resultados filtrados
            var datosFiltrados = new List<TB_CTEPPAL>();

            // Recorrer la lista original (listaClientes) para aplicar el filtro
            foreach (var cliente in listaClientes)
            {
                // Filtrar según la opción seleccionada
                if (Rd_Pnl3_Cedula.Checked && cliente.CTE_CedIden != null && cliente.CTE_CedIden.ToLower().Contains(filtro))
                {
                    datosFiltrados.Add(cliente);
                }
                else if (Rd_Pnl3_Nombre.Checked && cliente.CTE_PNombre != null && cliente.CTE_PNombre.ToLower().Contains(filtro))
                {
                    datosFiltrados.Add(cliente);
                }
                else if (Rd_Pnl3_Nombre.Checked && cliente.CTE_SNombre != null && cliente.CTE_SNombre.ToLower().Contains(filtro))
                {
                    datosFiltrados.Add(cliente);
                }
                else if (Rd_Pnl3_Nombre.Checked && cliente.CTE_PApellido != null && cliente.CTE_PApellido.ToLower().Contains(filtro))
                {
                    datosFiltrados.Add(cliente);
                }
                else if (Rd_Pnl3_Nombre.Checked && cliente.CTE_SApellido != null && cliente.CTE_SApellido.ToLower().Contains(filtro))
                {
                    datosFiltrados.Add(cliente);
                }
            }

            // Actualizar la lista temporal con los datos filtrados
            listaTemporal = datosFiltrados;

            // Actualizar la fuente de datos del DataGridView con los resultados filtrados
            Dgv_Pnl3_Cliente.DataSource = datosFiltrados;
        }


        public DataTable ObtenerClientePorCedula(string cedula, string nacio)
        {
            stringBuilder.Clear();
            DataTable cliente = _D_Cliente.ObtenerClientePorCedula(cedula,nacio); // Corregido a _D_Cliente
            if (cliente == null)
            {
                stringBuilder.AppendLine(_D_Cliente.stringBuilder.ToString()); // Corregido a _D_Cliente
            }
            return cliente;
        }

        public DataTable ObtenerExamenes(string cedula, string nacio)
        {
            stringBuilder.Clear();
            DataTable cliente = _D_Cliente.ObtenerExamenes(cedula, nacio); // Corregido a _D_Cliente
            if (cliente == null)
            {
                stringBuilder.AppendLine(_D_Cliente.stringBuilder.ToString()); // Corregido a _D_Cliente
            }
            return cliente;
        }

        public List<TB_MAESEDO> ObtenerEstados()
        {
            stringBuilder.Clear();
            List<TB_MAESEDO> estados = _D_Cliente.ObtenerEstados(); // Corregido a _D_Cliente
            if (estados == null)
            {
                stringBuilder.AppendLine(_D_Cliente.stringBuilder.ToString()); // Corregido a _D_Cliente
            }
            return estados;
        }

        public List<TB_MAESCIUD> ObtenerCiudadesPorEstado(string codigoEstado)
        {
            stringBuilder.Clear();
            List<TB_MAESCIUD> ciudades = _D_Cliente.ObtenerCiudadesPorEstado(codigoEstado); // Corregido a _D_Cliente
            if (ciudades == null)
            {
                stringBuilder.AppendLine(_D_Cliente.stringBuilder.ToString()); // Corregido a _D_Cliente
            }
            return ciudades;
        }


      
        ///////////////////////////////////////////
        public List<TB_CTEMAIL> ObtenerEmailsPorCedula(string cedula, string nacio)
        {
            stringBuilder.Clear();
            List<TB_CTEMAIL> emails = _D_Cliente.ObtenerEmailsPorCedula(cedula,  nacio);
            if (emails == null)
            {
                stringBuilder.AppendLine(_D_Cliente.stringBuilder.ToString());
            }
            return emails;
        }

public List<TB_CTETLF> ObtenerTelefonosPorCedula(string cedula ,string nacio)
        {
    stringBuilder.Clear();
    List<TB_CTETLF> telefonos = _D_Cliente.ObtenerTelefonosPorCedula(cedula,  nacio);
    if (telefonos == null)
    {
        stringBuilder.AppendLine(_D_Cliente.stringBuilder.ToString());
    }
    return telefonos;
}

// Puedes agregar métodos para Insertar, Actualizar, Eliminar emails y teléfonos
// que llamen a los métodos correspondientes en la capa de datos (D_Clientes)
// si necesitas esa funcionalidad desde la interfaz de usuario.

// Ejemplo para insertar un email (necesitarías un método en D_Clientes para esto):
public string InsertarEmail(TB_CTEMAIL email)
{
    stringBuilder.Clear();
    try
    {
        _D_Cliente.InsertarEmail(email);
        return "Email guardado";
    }
    catch (Exception ex)
    {
        return $"Error al guardar el email: {ex.Message}";
    }
}

////Ejemplo para insertar un teléfono (necesitarías un método en D_Clientes para esto):
 public string InsertarTelefono(TB_CTETLF telefono)
{
    stringBuilder.Clear();
    try
    {
        _D_Cliente.InsertarTelefono(telefono);
        return "Teléfono guardado";
    }
    catch (Exception ex)
    {
        return $"Error al guardar el teléfono: {ex.Message}";
    }
}

        /////////////////////////////////////////

  


        public DataTable ObtenerUsuariosOPTOMETRI()
        {
            stringBuilder.Clear();
            DataTable dt = _D_Cliente.ObtenerUsuariosOPTOMETRI(); // Llama al método en la capa de datos

            if (dt == null)
            {
                stringBuilder.AppendLine(_D_Cliente.stringBuilder.ToString()); // Obtiene el error de la capa de datos
                return null;
            }
            return dt;
        }

        public DataTable ObtenerClienteConGarantia(string sucursal, string cedula, string nacio)
        {
            stringBuilder.Clear();
            DataTable cliente = _D_Cliente.ObtenerClienteConGarantia(sucursal,cedula, nacio); // Corregido a _D_Cliente
            if (cliente == null)
            {
                stringBuilder.AppendLine(_D_Cliente.stringBuilder.ToString()); // Corregido a _D_Cliente
            }
            return cliente;
        }

        public DataTable ObtenerMotivosReposicion()
        {
            stringBuilder.Clear();
            DataTable motivo = _D_Cliente.ObtenerMotivosReposicion(); // Corregido a _D_Cliente
            if (motivo == null)
            {
                stringBuilder.AppendLine(_D_Cliente.stringBuilder.ToString()); // Corregido a _D_Cliente
            }
            return motivo;
        }

        public string ObtenerCodConveniosCliente(string cedula, string nacio)
        {
            stringBuilder.Clear();
            return _D_Cliente.ObtenerCodConveniosCliente(cedula, nacio);
        }

        /// <summary>
        /// Separa el CSV de convenios del cliente (TB_CTEPPAL.CodConvenios) en codigos
        /// individuales.
        ///
        /// La columna es texto libre y en produccion aparecen valores como "011",
        /// "011,008", "011;008" o "011 008". Si solo se parte por coma, cualquier valor
        /// con otro separador queda como un unico token ("011;008") que no coincide con
        /// ninguna fila del panel de alianzas y por eso no se marca nada.
        /// </summary>
        public static string[] SepararCodigosConvenio(string csvConvenios)
        {
            if (string.IsNullOrWhiteSpace(csvConvenios))
            {
                return new string[0];
            }

            string[] partes = csvConvenios.Split(
                new char[] { ',', ';', '|', '/', '-', ' ' },
                StringSplitOptions.RemoveEmptyEntries);

            List<string> codigos = new List<string>();

            foreach (string parte in partes)
            {
                string codigo = parte.Trim();
                if (codigo.Length > 0)
                {
                    codigos.Add(codigo);
                }
            }

            return codigos.ToArray();
        }

        /// <summary>
        /// Normaliza un codigo de convenio para poder compararlo sin depender del
        /// relleno con ceros ni de los espacios.
        ///
        /// TB_CONVENIOS guarda los codigos con tres posiciones ("011"), pero el origen
        /// del dato en TB_CTEPPAL puede escribir el mismo convenio sin ceros ("11").
        /// Comparando el texto tal cual, "11" y "011" son distintos y la casilla del
        /// panel queda sin marcar aunque el cliente tenga el convenio.
        ///
        /// Si el codigo es numerico se compara por valor; si no lo es, en mayusculas.
        /// </summary>
        public static string NormalizarCodigoConvenio(string codigoConvenio)
        {
            if (string.IsNullOrWhiteSpace(codigoConvenio))
            {
                return string.Empty;
            }

            string limpio = codigoConvenio.Trim();

            int numero;
            if (int.TryParse(limpio, out numero) && numero >= 0)
            {
                return numero.ToString();
            }

            return limpio.ToUpperInvariant();
        }

        /// <summary>
        /// Convenios de alianza que tienen cliente pagador asociado en TB_CONVENIOS:
        /// 008 Alianza Condominio, 009 Alianza Topochal y 010 Alianza Parkplay.
        /// El orden del arreglo es la prioridad: si el cliente tiene mas de uno, gana
        /// el primero de la lista.
        /// </summary>
        private static readonly string[] CodigosConveniosAlianza = { "008", "009", "010" };

        /// <summary>
        /// Devuelve el cliente pagador del primer convenio de alianza (008, 009, 010)
        /// que tenga el cliente en el CSV de convenios recibido Y cuya promocion
        /// (TB_CONVENIOS.Cod_Prom) este aplicada en alguna linea del detalle de la orden.
        ///
        /// El CSV llega como "001" o "001,008" (TB_CTEPPAL.CodConvenios). Si el convenio
        /// de alianza no tiene pagador configurado (nacionalidad o cedula vacias) se
        /// considera que no hay pagador. Ademas, si el convenio no tiene promocion
        /// asociada o ninguna de sus promociones esta en <paramref name="promosOrden"/>,
        /// tampoco se asigna pagador: el servicio solo aplica cuando la promo del
        /// convenio fue realmente aplicada en la orden.
        /// </summary>
        public TB_CONVENIO ObtenerClientePagadorAlianza(string codConveniosCliente, HashSet<string> promosOrden)
        {
            stringBuilder.Clear();

            if (string.IsNullOrWhiteSpace(codConveniosCliente))
            {
                return null;
            }

            // Codigos de convenio del cliente: "001" o "001,008". Se usa el mismo
            // separador tolerante que el panel de alianzas (acepta ";" "|" espacios)
            // y se compara normalizado, porque el origen del dato puede guardar el
            // convenio sin el relleno de ceros ("8" en lugar de "008").
            string[] codigos = SepararCodigosConvenio(codConveniosCliente);

            foreach (string codigoAlianza in CodigosConveniosAlianza)
            {
                bool tieneElConvenio = false;
                string alianzaNormalizada = NormalizarCodigoConvenio(codigoAlianza);

                foreach (string codigo in codigos)
                {
                    if (string.Equals(NormalizarCodigoConvenio(codigo), alianzaNormalizada, StringComparison.Ordinal))
                    {
                        tieneElConvenio = true;
                        break;
                    }
                }

                if (!tieneElConvenio)
                {
                    continue;
                }

                TB_CONVENIO convenio = _D_Cliente.ObtenerClientePagadorConvenio(codigoAlianza);

                if (convenio == null)
                {
                    continue;
                }

                // Convenio sin pagador configurado: se sigue con el siguiente de la lista.
                if (string.IsNullOrWhiteSpace(convenio.CTE_NACIOPAGADOR) || string.IsNullOrWhiteSpace(convenio.CTE_CEDULAPAGADOR))
                {
                    continue;
                }

                // Sin promocion asociada al convenio no hay pagador de alianza que aplicar.
                if (string.IsNullOrWhiteSpace(convenio.Cod_Prom))
                {
                    continue;
                }

                // El convenio puede tener varias promociones separadas por coma. Solo se
                // asigna el pagador si al menos una de ellas esta aplicada en la orden.
                string[] promosConvenio = convenio.Cod_Prom.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                bool promoAplicadaEnOrden = false;

                foreach (string promoConvenio in promosConvenio)
                {
                    string promo = promoConvenio.Trim();
                    if (string.IsNullOrEmpty(promo))
                    {
                        continue;
                    }

                    if (promosOrden != null && promosOrden.Contains(promo))
                    {
                        promoAplicadaEnOrden = true;
                        break;
                    }
                }

                if (!promoAplicadaEnOrden)
                {
                    continue;
                }

                return convenio;
            }

            if (_D_Cliente.stringBuilder.Length > 0)
            {
                stringBuilder.AppendLine(_D_Cliente.stringBuilder.ToString());
            }

            return null;
        }

        /// <summary>
        /// Nombre del cliente de TB_CTEPPAL (CTE_PNombre + CTE_PApellido) a partir de su
        /// cedula y nacionalidad. Devuelve null si el cliente no existe o el nombre
        /// viene vacio.
        /// </summary>
        public string ObtenerNombreCliente(string cedula, string nacio)
        {
            stringBuilder.Clear();
            return _D_Cliente.ObtenerNombreCliente(cedula, nacio);
        }

        /// <summary>
        /// Indica si el cliente puede usar la promocion indicada segun los convenios que tiene
        /// en TB_CTEPPAL.CodConvenios y la promocion asociada a cada convenio (TB_CONVENIOS.Cod_Prom).
        ///
        /// Devuelve true si aplica (o si no se puede determinar); false solo cuando la promocion
        /// esta ligada a convenio(s) que el cliente no posee. La validacion se resuelve en un
        /// unico SP, sin SELECTs sueltos en la capa logica.
        /// </summary>
        public bool ClienteAplicaPromocionConvenio(string cedula, string nacio, string codPromo)
        {
            stringBuilder.Clear();
            return _D_Cliente.ClienteAplicaPromocionConvenio(cedula, nacio, codPromo);
        }

    }
}