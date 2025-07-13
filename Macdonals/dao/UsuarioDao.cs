using Macdonals.entidades;
using Microsoft.VisualBasic;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZstdSharp.Unsafe;
using static System.Runtime.InteropServices.JavaScript.JSType;

using System.Security.Cryptography;
using Macdonals.vistas;
using static Mysqlx.Crud.Order.Types;
using System.Data;
using System.Collections;
using Org.BouncyCastle.Pqc.Crypto.Lms;
using Macdonals.vistas.ingresoDeDatos;

namespace Macdonals.dao
{
    internal class UsuarioDao
    {
        string contrasenaEncriptada;
        public bool filasActualizada { get; private set; }
        public bool filasEliminadas { get; private set; }

        public bool filasDePermisosActualizada { get; private set; }
        public bool productoAgregado { get; private set; }
        public bool proveedorAgregado { get; private set; }
        public bool productoExiste { get; private set; }
        public int idVentaRegistrada { get; set; } = 0;
        //public bool documentoYaExiste { get; set; }
        

        public double precioFinal;
        public double totalConDescuento;
        public double descuento;
        public double recargo;
        

        //Conexion ala base de datos mysql
        public  MySqlConnection Conectar()
        {
            try
            {
                string servidor = "localhost";
                string usuario = "root";
                string password = "12345";
                string baseDeDatos = "macdonals";
                int puerto = 3306; // Puerto de MySQL

                //Cadena de conexion
                string cadenaConexionUsuarios = $"Server={servidor};Port={puerto};Database={baseDeDatos};Uid={usuario};Pwd={password};";
                //Crear la conexion
                MySqlConnection conexionDbUsuarios = new MySqlConnection(cadenaConexionUsuarios);
                conexionDbUsuarios.Open();
                return conexionDbUsuarios;
            }
            catch (MySqlException ex) 
            {
                Logger.RegistrarError($"Error de MySQL: {ex.Message}");
                // Manejar errores específicos de MySQL
                MessageBox.Show($"Error al conectar con la base de datos: {ex.Message}", "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null; // Devuelve null en caso de error para indicar que la conexión falló
            }
            catch (Exception ex)
            {
                Logger.RegistrarError($"Error inesperado: {ex.Message}");
                // Manejar otros tipos de errores
                MessageBox.Show($"Error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;

            }
            finally
            {
                //Cierre de la conexion de la base de datos
            }
        }

        //Metodo para validar usuario y contraseña
        public bool ValidarUsuario(string usuario, string contrasena)
        {
            using (MySqlConnection conexion = Conectar())
            {
                         
                string query = "SELECT COUNT(*) FROM usuarios WHERE usuario = @usuario AND contrasena = @contrasena";
                MySqlCommand comando = new MySqlCommand(query, conexion);

                // Parámetros para evitar inyección SQL
                comando.Parameters.AddWithValue("@usuario", usuario);
                comando.Parameters.AddWithValue("@contrasena", contrasena);

                // Ejecutar consulta y verificar si hay coincidencias
                int count = Convert.ToInt32(comando.ExecuteScalar());
                return count > 0; // Si hay al menos 1 coincidencia, regresa true
                
            }
        }

        public int ObtenerRolUsuario(string usuario, string contrasena)
        {
            try
            {
                using (MySqlConnection conexion = Conectar())
                {
                    string query = "SELECT permisos_usuarios_id FROM usuarios WHERE usuario = @usuario AND contrasena = @contrasena";
                    MySqlCommand comando = new MySqlCommand(query, conexion);

                    comando.Parameters.AddWithValue("@usuario", usuario);
                    comando.Parameters.AddWithValue("@contrasena", contrasena);

                    object resultado = comando.ExecuteScalar();

                    if (resultado != null)
                    {
                        return Convert.ToInt32(resultado); // Devuelve el rol del usuario
                    }
                    else
                    {
                        return -1; // Usuario o contraseña incorrectos
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.RegistrarError($"Error en ObtenerRolUsuario: {ex.Message}");
                return -1;
            }
         

        }

        public bool ValidarCodigo(int codigo)
        {
            try
            {
                using (MySqlConnection conexion = Conectar())
                {
                    string query = "SELECT COUNT(*) FROM codigo_de_seguridad WHERE codigo = @codigo ";
                    MySqlCommand comando = new MySqlCommand(query, conexion);

                    // Parámetros para evitar inyección SQL
                    comando.Parameters.AddWithValue("@codigo", codigo);

                    // Ejecutar consulta y verificar si hay coincidencias
                    int count = Convert.ToInt32(comando.ExecuteScalar());

                    return count > 0; // Si hay al menos 1 coincidencia, regresa true            
                }
            }
            catch (Exception ex)
            {
                Logger.RegistrarError($"Error en al validar codigo: {ex.Message}");                
                return false;
            }
          
        }
        public void actualizar_codigo ()
        {
            // Crear una instancia de Random
            Random random = new Random();
            // Generar un número aleatorio de 6 dígitos (100000 a 999999)
            int numeroAleatorio = random.Next(100000, 1000000);
            string consulta = "UPDATE `codigo_de_seguridad` SET `codigo` = @codigoAleatorio WHERE `codigo_de_seguridad`.`id` = 1;";
            MySqlCommand consultaActualizar = new MySqlCommand(consulta);
            consultaActualizar.Connection = Conectar();

            consultaActualizar.Parameters.AddWithValue("@codigoAleatorio", numeroAleatorio);
            consultaActualizar.ExecuteNonQuery();
            consultaActualizar.Connection.Close();
        }
        public string EncriptarContrasena(string contrasenaEncriptada)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // Convertir la contraseña en bytes
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(contrasenaEncriptada));

                // Convertir los bytes en una cadena hexadecimal
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2")); // "x2" para formato hexadecimal en minúsculas
                }
                return builder.ToString();
            }
        }    
        public bool insert(Usuario usuario)
        {
            try
            {
                //consultar documento
                string consultaVerificarDocumento = "SELECT COUNT(*) FROM `usuarios` WHERE `documento` = @documento";
                MySqlCommand comandoVerificar = new MySqlCommand(consultaVerificarDocumento);
                comandoVerificar.Connection = Conectar();

                comandoVerificar.Parameters.AddWithValue("@documento", usuario.Documento);
                int count = Convert.ToInt32(comandoVerificar.ExecuteScalar());

                if (count > 0)
                {
                    //documentoYaExiste = true;
                    MessageBox.Show("Documento ya existe", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    comandoVerificar.Connection.Close();
                    return false; // ❌ Ya existe
                }
                //consultar usuario
                //string consultaVerificarUsuario = "SELECT COUNT(*) FROM `usuarios` WHERE `documento` = @documento";
                string consultaVerificarUsuario = "select count(*) from usuarios u  where  usuario  = @usuario";
                MySqlCommand verificarUsuario = new MySqlCommand(consultaVerificarUsuario);
                verificarUsuario.Connection = Conectar();

                verificarUsuario.Parameters.AddWithValue("@usuario", usuario.usuario1);
                int count1 = Convert.ToInt32(verificarUsuario.ExecuteScalar());

                if (count1 > 0)
                {
                    //documentoYaExiste = true;
                    MessageBox.Show("Usuario ya existe", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    verificarUsuario.Connection.Close();
                    return false; // ❌ Ya existe
                }

                //documentoYaExiste = false;

                string consulta = "INSERT INTO `usuarios` (`id`, `nombre`, `apellido`, `usuario`, `contrasena`, `documento`) VALUES (NULL, @nombre, @apellido, @usuario, @contrasena, @documento)";
                MySqlCommand comandoInsertar = new MySqlCommand(consulta);
                comandoInsertar.Connection = Conectar();

                contrasenaEncriptada = EncriptarContrasena(usuario.Contrasena);

                comandoInsertar.Parameters.AddWithValue("@nombre", usuario.Nombre);
                comandoInsertar.Parameters.AddWithValue("@apellido", usuario.Apellido);
                comandoInsertar.Parameters.AddWithValue("@usuario", usuario.usuario1);
                comandoInsertar.Parameters.AddWithValue("@contrasena", contrasenaEncriptada);
                comandoInsertar.Parameters.AddWithValue("@documento", usuario.Documento);

                comandoInsertar.ExecuteNonQuery();
                MessageBox.Show("Tu cuenta ha sido registrada exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                comandoInsertar.Connection.Close();
                return true; // ✅ Registro exitoso
            }
            catch (Exception ex)
            {
                Logger.RegistrarError($"Error al registrar usuario nuevo: {ex.Message}");
                return false;
            }
        }

        public void update (Usuario usuario)
        {
            try
            {
                string consulta = "UPDATE `usuarios` SET `contrasena` = @contrasena WHERE `documento` = @documento;";
                MySqlCommand comandoActualizar = new MySqlCommand(consulta);
                comandoActualizar.Connection = Conectar();
                contrasenaEncriptada = EncriptarContrasena(usuario.Contrasena);

                comandoActualizar.Parameters.AddWithValue("@contrasena", contrasenaEncriptada);
                comandoActualizar.Parameters.AddWithValue("@documento", usuario.Documento);
                comandoActualizar.ExecuteNonQuery();


                // verificar si el documento existe 
                int filasAfectadas = comandoActualizar.ExecuteNonQuery();
                if (filasAfectadas > 0)
                {
                    filasActualizada = true;
                }
                comandoActualizar.Connection.Close();
            }
            catch (Exception ex)
            {
                Logger.RegistrarError($"Error al actualizar usuario : {ex.Message}");
            }

        }

        public List<Usuario> obtenerlistadoDeEmpleados()
        {
            List<Usuario> lista = new List<Usuario>();
            string consulta ="select * from usuarios";
            MySqlCommand comando = new MySqlCommand(consulta);
            comando.Connection = Conectar();
            MySqlDataReader lectura = comando.ExecuteReader();

            while (lectura.Read ())
            {
                Usuario usuario = new Usuario();
                usuario.Nombre = lectura.GetString("nombre");
                usuario.Apellido = lectura.GetString("apellido");
                usuario.Documento = lectura.GetString("documento");
                lista.Add(usuario);
            }
            comando.Connection.Close();
            return lista;
        }

        public void Eliminar(Usuario usuario)
        {
            try 
            {
                string consultaVerificarDocumento = "SELECT COUNT(*) FROM `usuarios` WHERE `documento` = @documento";
                MySqlCommand comandoVerificar = new MySqlCommand(consultaVerificarDocumento);

                comandoVerificar.Connection = Conectar();

                comandoVerificar.Parameters.AddWithValue("@documento", usuario.Documento);// Definir los parámetros para la consulta de verificación           
                int count = Convert.ToInt32(comandoVerificar.ExecuteScalar());// Ejecutar la consulta y obtener el resultado
                                                                              // Si el documento no existe, mostrar un mensaje
                if (count < 1)
                {
                    MessageBox.Show("\"El documento ingresado no existe. Por favor, verifíquelo e inténtelo nuevamente.\"", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Logger.RegistrarError($"Error al eliminar usuario nuevo");
                    comandoVerificar.Connection.Close();
                    filasEliminadas = false;
                    return; // No continuar con la eliminacion
                }
                else
                {
                    string consulta = "delete from usuarios where `documento` = @documento;";
                    MySqlCommand comandoEliminar = new MySqlCommand(consulta);
                    comandoEliminar.Connection = Conectar();
                    comandoEliminar.Parameters.AddWithValue("@documento", usuario.Documento);
                    comandoEliminar.ExecuteNonQuery();

                    comandoEliminar.Connection.Close();

                    MessageBox.Show($"\"El usuario ha sido eliminado con éxito.\"", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    filasEliminadas = true;
                }
            }
            catch (Exception ex)
            {
                Logger.RegistrarError($"Error al eliminar usuario nuevo: {ex.Message}");            
            }
                
            
        }

        public void updatePermisosDeUusuario (Usuario usuario)
        {
            string consultaVerificarDocumento = "SELECT COUNT(*) FROM `usuarios` WHERE `documento` = @documento";
            MySqlCommand comandoVerificar = new MySqlCommand(consultaVerificarDocumento);

            comandoVerificar.Connection = Conectar();

            comandoVerificar.Parameters.AddWithValue("@documento", usuario.Documento);// Definir los parámetros para la consulta de verificación           
            int count = Convert.ToInt32(comandoVerificar.ExecuteScalar());// Ejecutar la consulta y obtener el resultado
            // Si el documento no existe, mostrar un mensaje
            if (count < 1)
            {
                MessageBox.Show("\"El documento ingresado no existe. Por favor, verifíquelo e inténtelo nuevamente.\"", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                comandoVerificar.Connection.Close();
                filasDePermisosActualizada = false;
                return; // No continuar con la eliminacion
            }
            else
            {
                string consulta = "UPDATE `usuarios` SET `permisos_usuarios_id` = @permisos_usuarios_id WHERE `documento` = @documento;";
                MySqlCommand comandoActualizarVendedor = new MySqlCommand(consulta);
                comandoActualizarVendedor.Connection = Conectar();

                comandoActualizarVendedor.Parameters.AddWithValue("@permisos_usuarios_id", usuario.permisos_usuarios_id);
                comandoActualizarVendedor.Parameters.AddWithValue("@documento", usuario.Documento);
                comandoActualizarVendedor.ExecuteNonQuery();

                comandoActualizarVendedor.Connection.Close();
                filasDePermisosActualizada = true;
            }
           

        }

        public void gestionUsuarios (Usuario usuario)
        {
            string consulta = "SELECT COUNT(*) FROM `usuarios` WHERE `documento` = @documento";
            MySqlCommand comandoVerificar = new MySqlCommand(consulta);
            comandoVerificar.Connection = Conectar();

            comandoVerificar.Parameters.AddWithValue("@documento", usuario.Documento);

            // Ejecutar consulta y verificar si hay coincidencias
            int count = Convert.ToInt32(comandoVerificar.ExecuteScalar());
            //return count > 0; // Si hay al menos 1 coincidencia, regresa true                   
        }

        public void insertProveedor (Usuario usuario)
        {
       
            try
            {
                //Creamos la consulta
                string consulta = "INSERT INTO macdonals.proveedores(id, nombre_proveedor, telefono, correo, direccion)VALUES(@id, @Nombreproveedor, @telefonoProveedor, @correoProveedor, @direccionProveedor);";
                MySqlCommand insertarConsulta = new MySqlCommand(consulta);
                insertarConsulta.Connection = Conectar();

                //Definir los parametros
                insertarConsulta.Parameters.AddWithValue("@id", usuario.IdProveedor);
                insertarConsulta.Parameters.AddWithValue("@Nombreproveedor", usuario.NombreProveedor);
                insertarConsulta.Parameters.AddWithValue("@telefonoProveedor", usuario.TelefonoProveedor);
                insertarConsulta.Parameters.AddWithValue("@correoProveedor", usuario.CorreoProveedor);
                insertarConsulta.Parameters.AddWithValue("@direccionProveedor", usuario.DireccionProveedor);

                insertarConsulta.ExecuteNonQuery();
                MessageBox.Show("\"Proveedor agregado exitosamente.\"", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                insertarConsulta.Connection.Close();
                proveedorAgregado = true;
            }
            catch (Exception ex)
            {
                // Manejar otros tipos de errores
                MessageBox.Show($"El Id de proveedor ingresado ya existe: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                proveedorAgregado = false;
            }
        }

        public void CargarProveedores(ComboBox cboProveedor)
        {
            try
            {
                using (MySqlConnection conexion = Conectar()) // Usar la conexión de UsuarioDao
                {
                    if (conexion != null)
                    {
                        string consulta = "SELECT id,nombre_proveedor FROM proveedores"; // No es necesario el prefijo macdonals.proveedores si ya seleccionaste la base

                        using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                        {
                            using (MySqlDataReader reader = comando.ExecuteReader())
                            {
                                //cboProveedor.Items.Clear(); // Limpiar antes de agregar nuevos elementos
                                Dictionary<int, string> proveedores = new Dictionary<int, string>(); // Crear un diccionario para almacenar ID y Nombr
                                while (reader.Read()) // Leer fila por fila
                                {
                                    // Agregar al diccionario
                                    int id = reader.GetInt32("id");
                                    string nombre = reader.GetString("nombre_proveedor");
                                    proveedores.Add(id, $"{id} - {nombre}");
                                }

                                // Asignar al ComboBox
                                cboProveedor.DataSource = new BindingSource(proveedores, null);
                                cboProveedor.DisplayMember = "Value"; // Mostrar "ID - Nombre"
                                cboProveedor.ValueMember = "Key"; // Guardar solo el ID
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los proveedores: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void insertProducto(Usuario usuario)
        {
            try
            {
                string consulta = "insert into macdonals.producto (id,nombre_producto,precio,proveedores,cantidad) values (@id,@nombre_producto,@precio,@proveedores,@cantidad);";
                using (MySqlConnection conexion = Conectar())
                {
                    using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                    {
                        comando.Parameters.AddWithValue("@id", usuario.IdProducto);
                        comando.Parameters.AddWithValue("@nombre_producto", usuario.NombreProducto);
                        comando.Parameters.AddWithValue("@precio", usuario.PrecioProducto);
                        comando.Parameters.AddWithValue("@proveedores", usuario.IdProveedor); // Ahora es solo el ID
                        comando.Parameters.AddWithValue("@cantidad", usuario.CantidadProducto);

                        comando.ExecuteNonQuery();
                        comando.Connection.Close();
                    }
                }
                productoAgregado = true;
                MessageBox.Show("Producto agregado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                productoAgregado = false;
                MessageBox.Show($"El Id del producto ingresado ya existe: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
                             

        }

        public DataTable obtenerListadoProducto()
        {
            DataTable dtProductos = new DataTable();
            try
            {
                
                
                using (MySqlConnection conexion = Conectar()) // Usar el método Conectar() para obtener la conexión
                {
                    if (conexion != null) // Verificar que la conexión no sea nula
                    {
                        string query = "SELECT id, nombre_producto, precio, proveedores, cantidad FROM producto";
                        using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                        {
                            using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                            {
                                adapter.Fill(dtProductos); // Llenar el DataTable con los datos de la BD
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener los productos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dtProductos;
        }

        public decimal traerPrecio(int idProducto)
        {
            
            using (MySqlConnection conexion = Conectar())
            {
                
                string consulta = "select precio from macdonals.producto p  where id = @idProducto;";
                MySqlCommand consultaProducto = new MySqlCommand(consulta, conexion);

                consultaProducto.Parameters.AddWithValue("@idProducto", idProducto);

                object resultado = consultaProducto.ExecuteScalar();

                if (resultado != null && decimal.TryParse(resultado.ToString(), out decimal precio))
                {
                    return precio; // Devolver el precio del producto
                    
                }
                else
                {
                    return -1; // Si no se encuentra el producto, devolver -1 como indicador de error
                }

            }
                   
        }

        public bool comprobarCantidad(Usuario usuario)
        {
            using (MySqlConnection conexion = Conectar())
            {
                string consulta = "SELECT cantidad FROM macdonals.producto WHERE id = @idProducto;";
                MySqlCommand comando = new MySqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@idProducto", usuario.IdProducto);

                object resultado = comando.ExecuteScalar();

                if (resultado != null && int.TryParse(resultado.ToString(), out int cantidadDisponible))
                {
                    if (usuario.CantidadProducto > cantidadDisponible)
                    {
                       
                        return false;
                    }
                    return true;
                }

                return false;
             
            }

        }

        public string traerProducto(int idProducto)
        {
            using (MySqlConnection conexion = Conectar())
            {
                string consulta = "select  nombre_producto from macdonals.producto p where id  = @idProducto;";
                MySqlCommand consultaProducto = new MySqlCommand(consulta, conexion);
                consultaProducto.Parameters.AddWithValue("@idProducto", idProducto);
                
                object producto = consultaProducto.ExecuteScalar();
                
                if (producto != null)
                {
                    return producto.ToString(); // Devuelve el nombre del producto como string

                }
                else
                {
                    return ""; // Devuelve una cadena vacía si no encuentra el producto
                }
            }

        }

        public bool datosCliente(Usuario usuario)
        {
            try
            {
                string consulta = "insert  into macdonals.clientes (id,nombre_Cliente,celular,correo) values (@id,@nombreCliente,@celularCliente,@correoCliente);";
                MySqlCommand conexion = new MySqlCommand(consulta);
                conexion.Connection = Conectar();

                conexion.Parameters.AddWithValue("@id", usuario.CedulaCliente);
                conexion.Parameters.AddWithValue("@nombreCliente", usuario.NombreCliente);
                conexion.Parameters.AddWithValue("@celularCliente", usuario.CelularCliente);
                conexion.Parameters.AddWithValue("@correoCliente", usuario.CorreoCliente);
                conexion.ExecuteNonQuery();
                
                MessageBox.Show("Datos Ingresados correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                conexion.Connection.Close();
                return true; // Éxito


            }
            catch (Exception ex)  
            {
                MessageBox.Show($"Error al ingresar los datos comuniquese con Soporte TI {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
                return false; // Falló
            }   
            

        }

        public void ventaFormularioRegistro()
        {
            Ventas ventas = (Ventas)Application.OpenForms["Ventas"];
            if (ventas != null)
            {
                if (ventas.pictureBoxTarjetaSeleccionada)
                {
                    double total = ventas.ClienteNoDeseaRegistrarse;
                    recargo = total * 0.1;



                    descuento = total * 0.10;


                    precioFinal = total + recargo - descuento;
                    
                    MessageBox.Show($"Total antes del recargo y descuento: {total:C}\nRecargo aplicado: {recargo:C}\nDescuento aplicado: {descuento:C}\nTotal a pagar: {precioFinal:C}",
                             "Descuento aplicado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                   

                }
                else
                {
                    double total = ventas.ClienteNoDeseaRegistrarse;
                    descuento = total * 0.10;
                    totalConDescuento = total - descuento;

                    MessageBox.Show($"Total antes del descuento: {total:C}\nDescuento aplicado: {descuento:C}\nTotal a pagar: {totalConDescuento:C}",
                                    "Descuento aplicado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    
                }
                ventas.ClienteNoDeseaRegistrarse = 0;
            }

                    }

        public bool validarCliente(int cedula)
        {
            using (MySqlConnection conexion = Conectar())
            {
                string query = "select count(*) from  macdonals.clientes where id  = @id";
                MySqlCommand comando = new MySqlCommand(query, conexion);

                // Parámetros para evitar inyección SQL
                comando.Parameters.AddWithValue("@id", cedula);

                // Ejecutar consulta y verificar si hay coincidencias
                int count = Convert.ToInt32(comando.ExecuteScalar());

                return count > 0; // Si hay al menos 1 coincidencia, regresa true            
            }
        }

        public void insertarTicket (Usuario usuario)
        {
            try
            {
                string consulta = "insert into macdonals.tickets (descuento,recargo,total,medio_pago,cliente_id) values (@descuento,@recargo,@total,@efectivo,@cliente_id);";
                MySqlCommand conexion = new MySqlCommand(consulta);
                conexion.Connection = Conectar();

                conexion.Parameters.AddWithValue("@descuento", usuario.descuentoTicket);
                conexion.Parameters.AddWithValue("@recargo", usuario.recargoTicket);
                conexion.Parameters.AddWithValue("@total", usuario.TotalTicket);
                conexion.Parameters.AddWithValue("@efectivo", usuario.MediodePagoTicket);
                conexion.Parameters.AddWithValue("@cliente_id", usuario.cliente_id);

                conexion.ExecuteNonQuery();
                using (MySqlConnection conexion1 = Conectar())
                {
                    string consulta1 = "SELECT id_ticket FROM macdonals.Tickets ORDER BY id_ticket DESC LIMIT 1;";

                    using (MySqlCommand comando = new MySqlCommand(consulta1, conexion1))
                    {
                        object resultado = comando.ExecuteScalar();

                        if (resultado != null && int.TryParse(resultado.ToString(), out int idVenta))
                        {
                            idVentaRegistrada = idVenta; // 🔥 Se guarda en la misma instancia
                            MessageBox.Show($"ticket Ingresado correctamente:{idVenta}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        }
                        else
                        {
                            MessageBox.Show($"Error al ingresar el ticket comuniquese con Soporte TI", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }                    
                MessageBox.Show("ticket Ingresado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);                           
                conexion.Connection.Close();
            }
            catch (Exception ex)
            {
                //MessageBox.Show($"Error al ingresar el ticket si no cerraste la ventana, comuniquese con Soporte TI {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MessageBox.Show("El proceso ha sido interrumpido.", "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }


        }

        public int TraerIdDeUltimaVenta()
        {
            using (MySqlConnection conexion = Conectar())
            {
                //conexion.Open(); // Abrimos la conexión antes de ejecutar la consulta

                string consulta = "SELECT id_ticket FROM macdonals.Tickets ORDER BY id_ticket DESC LIMIT 1;";

                using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                {
                    object resultado = comando.ExecuteScalar();

                    if (resultado != null && int.TryParse(resultado.ToString(), out int idVenta))
                    {
                        idVentaRegistrada = idVenta; // 🔥 Se guarda en la misma instancia
                        
                        return idVenta; // Devuelve el ID del último ticket registrado                      
                    }
                    else
                    {
                        return -1; // No hay tickets registrados
                    }
                }
            }
        }

        public void InsertarDetallesVenta(int id_ticket, string producto, int cantidad, decimal precioUnitario, decimal total)
        {
            using (MySqlConnection conexion = Conectar())
            {
                if (conexion == null)
                    return; // Si la conexión falló, salir del método

                string consulta = @"INSERT INTO macdonals.Ticket_Detalle 
                            (id_ticket, producto, cantidad, precio_unitario, total) 
                            VALUES (@id_ticket, @producto, @cantidad, @precio_unitario, @total);";

                using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@id_ticket", id_ticket);
                    comando.Parameters.AddWithValue("@producto", producto);
                    comando.Parameters.AddWithValue("@cantidad", cantidad);
                    comando.Parameters.AddWithValue("@precio_unitario", precioUnitario);
                    comando.Parameters.AddWithValue("@total", total);

                    try
                    {
                        comando.ExecuteNonQuery();
                        // Llamar a DescontarStockProducto luego de insertar el detalle
                        DescontarStockProducto(producto, cantidad);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al insertar detalles de venta: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        public void DescontarStockProducto(string nombreProducto, int cantidadVendida)
        {
            using (MySqlConnection conexion = Conectar())
            {
                if (conexion == null)
                    return;

                string consulta = @"UPDATE macdonals.producto 
                            SET cantidad = cantidad - @cantidadVendida 
                            WHERE nombre_producto = @nombreProducto;";

                using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@cantidadVendida", cantidadVendida);
                    comando.Parameters.AddWithValue("@nombreProducto", nombreProducto);

                    try
                    {
                        int filasAfectadas = comando.ExecuteNonQuery();

                        if (filasAfectadas == 0)
                        {
                            MessageBox.Show("Producto no encontrado o sin stock suficiente para descontar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al descontar stock del producto: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        public bool SumarStockProducto(int productoASumar, int cantidadASumar)
        {
            using (MySqlConnection conexion = Conectar())
            {
                //if (conexion == null)
                  //  return;

                string consulta = @"UPDATE macdonals.producto 
                            SET cantidad = cantidad + @cantidadASumar 
                            WHERE id = @productoASumar;";

                using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@cantidadASumar", cantidadASumar);
                    comando.Parameters.AddWithValue("@productoASumar", productoASumar);

                    try
                    {
                        int filasAfectadas = comando.ExecuteNonQuery();

                        if (filasAfectadas == 0)
                        {
                            MessageBox.Show("Producto no encontrado, rectifique el id.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                        else
                        {
                            MessageBox.Show("Se a sumado el producto exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return true;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al sumar producto: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
        }






        //-----------------------------------------------------------------------------------------------
        public string traerProductoDetalle(int idProducto)
        {
            string nombreProducto = "";

            try
            {
                using (MySqlConnection conexion = Conectar())
                {
                    

                    string consulta = "SELECT nombre_producto FROM macdonals.producto WHERE id = @idProducto;";
                    using (MySqlCommand consultaProducto = new MySqlCommand(consulta, conexion))
                    {
                        consultaProducto.Parameters.AddWithValue("@idProducto", idProducto);

                        object resultado = consultaProducto.ExecuteScalar();

                        if (resultado != null)
                        {
                            
                            nombreProducto = resultado.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar producto: " + ex.Message);
            }

            return nombreProducto;
        }





        public Cliente ObtenerDatosCliente(int cedula)
        {
            Cliente cliente = null;
            using (MySqlConnection conexion = Conectar())
            {
                string query = "SELECT nombre_Cliente, celular, correo FROM macdonals.clientes WHERE id = @id";
                MySqlCommand comando = new MySqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@id", cedula);
                using (MySqlDataReader reader = comando.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        //MessageBox.Show($"{cedula}");
                        cliente = new Cliente
                        {
                            
                            NombreCliente = reader.GetString("nombre_Cliente"),
                            CelularCliente = reader.GetString("celular"),
                            CorreoCliente = reader.GetString("correo")
                        };
                    }
                }
            }
            return cliente;
        }
        
        /*
        public int TraerIdDeCliente()
        {
            int idCliente = -1;
            using (MySqlConnection conexion = Conectar())
            {
                //string query = "SELECT MAX(id_ticket) FROM macdonals.Tickets";
                string query = "SELECT cliente_id FROM macdonals.tickets WHERE cliente_id IS NOT NULL AND cliente_id <> 0 ORDER BY id_ticket DESC LIMIT 1;";

                MySqlCommand comando = new MySqlCommand(query, conexion);
                object result = comando.ExecuteScalar();
                if (result != DBNull.Value && result != null)
                {
                    idCliente = Convert.ToInt32(result);
                }
            }
            return idCliente;
        }
        */

        public int TraerIdDeClienteEspecifico(int idTicket)
        {
            int idCliente = -1;
            using (MySqlConnection conexion = Conectar())
            {
                //string query = "SELECT MAX(id_ticket) FROM macdonals.Tickets";
                //string query = "select cliente_id from macdonals.tickets t  order by 1 desc limit 1;";
                string query = "select cliente_id from macdonals.tickets t where id_ticket = @idTicket;";
                MySqlCommand comando = new MySqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@idTicket", idTicket);

                //MySqlCommand comando = new MySqlCommand(query, conexion);
                object result = comando.ExecuteScalar();
               
                if (result != DBNull.Value && result != null)
                {
                    idCliente = Convert.ToInt32(result);
                }
            }
            return idCliente;
        }

        public int TraerIdDeUltimaVentas()
        {
            int idVenta = -1;
            using (MySqlConnection conexion = Conectar())
            {
                string query = "SELECT MAX(id_ticket) FROM macdonals.Tickets";
                MySqlCommand comando = new MySqlCommand(query, conexion);
                object result = comando.ExecuteScalar();
                if (result != DBNull.Value && result != null)
                {
                    idVenta = Convert.ToInt32(result);
                }
            }
            return idVenta;
        }


        public List<DetalleVenta> ObtenerDetallesVenta(int idTicket)
        {
            List<DetalleVenta> detalles = new List<DetalleVenta>();
            using (MySqlConnection conexion = Conectar())
            {
                string query = "SELECT producto, cantidad, precio_unitario, total FROM macdonals.Ticket_Detalle WHERE id_ticket = @idTicket";
                MySqlCommand comando = new MySqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@idTicket", idTicket);
                using (MySqlDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        detalles.Add(new DetalleVenta
                        {
                            Producto = reader.GetString("producto"),
                            Cantidad = reader.GetInt32("cantidad"),
                            PrecioUnitario = reader.GetDecimal("precio_unitario"),
                            Total = reader.GetDecimal("total")
                        });
                    }
                }
            }
            return detalles;
        }

        public Ticket ObtenerDatosTicket(int idTicket)
        {
            Ticket ticket = null;
            using (MySqlConnection conexion = Conectar())
            {
                string query = "SELECT descuento, recargo, total FROM macdonals.Tickets WHERE id_ticket = @idTicket";
                MySqlCommand comando = new MySqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@idTicket", idTicket);
                using (MySqlDataReader reader = comando.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        ticket = new Ticket
                        {
                            Descuento = reader.GetDecimal("descuento"),
                            Recargo = reader.GetDecimal("recargo"),
                            Total = reader.GetDecimal("total")
                        };
                    }
                }
            }
            return ticket;
        }

     



        public List<Usuario> obtenerlistadoDeVentas()
        {
            List<Usuario> lista = new List<Usuario>();
            string consulta = "select  * from macdonals.tickets";
            MySqlCommand comando = new MySqlCommand(consulta);
            comando.Connection = Conectar();

            MySqlDataReader lectura = comando.ExecuteReader();

            while (lectura.Read())
            {
                Usuario usuario = new Usuario();

                //usuario.Id = lectura.GetString("id");
                //usuario.Id = lectura["id"].ToString();
                usuario.IdTicket = lectura.GetInt32("id_ticket"); // Ahora sí es int
                usuario.Fecha = lectura.GetDateTime("fecha");     // Ahora sí es DateTime
                usuario.Descuento = lectura.GetDecimal("descuento");
                usuario.Recargo = lectura.GetDecimal("recargo");
                usuario.Total = lectura.GetDecimal("total");
                usuario.MedioDePago = lectura.GetString("medio_pago");

                lista.Add(usuario);
            }
            comando.Connection.Close();
            return lista;
        }

        
        public List<Usuario> obtenerlistadoDeVentasPorFecha(Usuario usuario)
        {
            List<Usuario> lista = new List<Usuario>();
            string consulta = "SELECT * FROM macdonals.tickets t WHERE fecha BETWEEN @fechaInicial AND @fechaFinal;";

            MySqlCommand comando = new MySqlCommand(consulta);
            comando.Connection = Conectar();

            // Parámetros
            comando.Parameters.AddWithValue("@fechaInicial", usuario.FechaInicio);
            comando.Parameters.AddWithValue("@fechaFinal", usuario.FechaFinal);

            MySqlDataReader lectura = comando.ExecuteReader();

            while (lectura.Read())
            {
                Usuario tickets = new Usuario(); // Nueva instancia para cada fila

                tickets.IdTicket = lectura.GetInt32("id_ticket");
                tickets.Fecha = lectura.GetDateTime("fecha");
                tickets.Descuento = lectura.GetDecimal("descuento");
                tickets.Recargo = lectura.GetDecimal("recargo");
                tickets.Total = lectura.GetDecimal("total");
                tickets.MedioDePago = lectura.GetString("medio_pago");

                lista.Add(tickets);
            }

            comando.Connection.Close();
            return lista;
        }

        public int traerIdDeTicketEnEspecifico(Usuario usuario)
        {
            using (MySqlConnection conexion = Conectar())
            {
               
                string consulta = "select  id_ticket from macdonals.tickets t where id_ticket  = @idTicket;";
           
                using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                {
                    // Parámetros para evitar inyección SQL
                    comando.Parameters.AddWithValue("@idTicket", usuario.Ticketid);
                    object resultado = comando.ExecuteScalar();

                    if (resultado != null && int.TryParse(resultado.ToString(), out int idVenta))
                    {
                        idVentaRegistrada = idVenta; // 🔥 Se guarda en la misma instancia
                        MessageBox.Show($"{idVenta}");
                        return idVenta; // Devuelve el ID del último ticket registrado                      
                    }
                    else
                    {
                        
                        
                        return -1; // No hay tickets registrados
                    }
                }
            }
        }



        public string traerMedioDePagoEnEspecifico(Usuario usuario)
        {
            using (MySqlConnection conexion = Conectar())
            {

                
                string consulta = "select  medio_pago from macdonals.tickets t where id_ticket  = @idTicket;";

                using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                {
                    // Parámetros para evitar inyección SQL
                    comando.Parameters.AddWithValue("@idTicket", usuario.Ticketid);
                    object resultado = comando.ExecuteScalar();

                    if (resultado != null )
                    {
                        string medioPago = resultado.ToString();
                        return medioPago; // Devuelve el ID del último ticket registrado                      
                    }
                    else
                    {


                        return "No encontrado"; // No hay tickets registrados
                    }
                }
            }
        }

        public string traerFechaEnEspecifico(Usuario usuario)
        {
            using (MySqlConnection conexion = Conectar())
            {

                
                string consulta = "select  fecha from macdonals.tickets t where id_ticket  = @idTicket;";

                using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                {
                    // Parámetros para evitar inyección SQL
                    comando.Parameters.AddWithValue("@idTicket", usuario.Ticketid);
                    object resultado = comando.ExecuteScalar();

                    if (resultado != null)
                    {
                        string medioPago = resultado.ToString();
                        return medioPago; // Devuelve el ID del último ticket registrado                      
                    }
                    else
                    {


                        return "No encontrado"; // No hay tickets registrados
                    }
                }
            }
        }
        public int TraerIdDeUltimoCliente()
        {
            using (MySqlConnection conexion = Conectar())
            {
                //conexion.Open(); // Abrimos la conexión antes de ejecutar la consulta

                //string consulta = "SELECT id_ticket FROM macdonals.Tickets ORDER BY id_ticket DESC LIMIT 1;";
                string consulta = "select id from macdonals.clientes c order by fecha desc limit 1;";

                using (MySqlCommand comando = new MySqlCommand(consulta, conexion))
                {
                    object resultado = comando.ExecuteScalar();

                    if (resultado != null && int.TryParse(resultado.ToString(), out int idCliente))
                    {
                        //idVentaRegistrada = idCliente; // 🔥 Se guarda en la misma instancia

                        return idCliente; // Devuelve el ID del último ticket registrado                      
                    }
                    else
                    {
                        return -1; // No hay tickets registrados
                    }
                }
            }
        }

        public List<Usuario> obtenerlistadoDeClientes()
        {
            List<Usuario> lista = new List<Usuario>();
            //string consulta = "select * from usuarios";
            string consulta = "select * from  macdonals.clientes";
            MySqlCommand comando = new MySqlCommand(consulta);
            comando.Connection = Conectar();

            MySqlDataReader lectura = comando.ExecuteReader();

            while (lectura.Read())
            {
                Usuario usuario = new Usuario();
                try
                {
                    usuario.IdCliente = lectura.GetInt32("id");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"{ex}");
                }
                
                usuario.NombreClientet = lectura.GetString("nombre_Cliente");
                usuario.Celulart = lectura.GetString("celular");
                usuario.CorreoClientet = lectura.GetString("correo");
                usuario.FechaClientet = lectura.GetDateTime("fecha");
                
                
                lista.Add(usuario);
            }
            comando.Connection.Close();
            return lista;
        }

  
        public void EliminarCliente(Usuario usuario)
        {

            //string consultaVerificarDocumento = "SELECT COUNT(*) FROM `usuarios` WHERE `documento` = @documento";
            string consultaVerificarDocumento = "select count(*) from macdonals.clientes  where `id` = @documento ";
            MySqlCommand comandoVerificar = new MySqlCommand(consultaVerificarDocumento);

            comandoVerificar.Connection = Conectar();

            comandoVerificar.Parameters.AddWithValue("@documento", usuario.Documento);// Definir los parámetros para la consulta de verificación           
            int count = Convert.ToInt32(comandoVerificar.ExecuteScalar());// Ejecutar la consulta y obtener el resultado

            // Si el documento no existe, mostrar un mensaje
            if (count < 1)
            {
                MessageBox.Show("\"El documento ingresado no existe. Por favor, verifíquelo e inténtelo nuevamente.\"", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                comandoVerificar.Connection.Close();
                filasEliminadas = false;
                return; // No continuar con la eliminacion
            }

            else
            {
                try
                {
                    string consulta = "delete from clientes where `id` = @documento;";
                    MySqlCommand comandoEliminar = new MySqlCommand(consulta);
                    comandoEliminar.Connection = Conectar();
                    comandoEliminar.Parameters.AddWithValue("@documento", usuario.Documento);
                    comandoEliminar.ExecuteNonQuery();

                    comandoEliminar.Connection.Close();

                    MessageBox.Show($"\"El usuario ha sido eliminado con éxito.\"", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    filasEliminadas = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("\"El cliente tiene ticket relacionados . Por favor, comuniquese con soporte ti.\"", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                
            }

        }
    }
}
