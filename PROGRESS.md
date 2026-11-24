# PROGRESS - CaroniPOS / CapaVisual_Login

## Estado actual (04/11/2026)

### 1. Regla de negocio Promo 259 (Seguros Mercantil)
- Archivo: `CapaPresentacioCaroniPOS\FrmFactutaracion.cs` (rama `OrSer_Status == "004"`).
- Se agregó bloqueo: si la orden tiene promo 259, `Orser_Total_Mon > 300` y el abono cubre el saldo completo, NO se permite facturar.
- Mensaje: "No se puede emitir la factura de esta orden sin un abono previo".
- La venta directa (001) no se modificó. El estado 005 (Abonada) sigue permitiendo facturar.
- COMPILADO OK.

### 2. Script SQL rutas TB_PARAMETRO
- Archivo: `C:\Users\jreina\Desktop\Script\Script_Reemplazo_Unidad_Rutas_TB_PARAMETRO.sql`
- Tabla real: `dbo.TB_PARAMETRO`. Reemplazo de `P:` por `C:` en 16 rutas. `InicioRutaLect` ya estaba en C:.
- Script idempotente con transacción.

### 3. Corrección de compilación (CapaVisual_Login.csproj)
Errores resueltos en cadena:
1. DLLs faltantes copiadas a `bin\Debug`:
   - `BibliotecaAppEnvioEmail.dll`
   - `VmaxComVe.dll`
   - `DataGridViewNumericUpDownElements.dll`
   - `classUtilities.dll`
   - `EnvioPagoMovil.dll`
   - `DevComponents.DotNetBar2.dll`
2. MSB3103 en `Properties\Resources.resx`: recursos Bitmap referenciaban `.ico` inválidos.
   - Se generaron placeholders PNG en `bin\Debug`: `Izquierda.png`, `Arriba.png`, `Derecha.png`, `Abajo.png`, `Codigo QR Claro.png`, `Cashea_QR.png`, `Logo_Cashea.png`, `Codigo QR.png`.
   - Se copiaron ICO válidos para `relojArena.ico` y `relojArena (1).ico`.
   - Se actualizaron las rutas en `Resources.resx`.
   - **Nota:** los PNG son placeholders (copias de `quorum_ok.png` / `quorum_search.png` / `quorum_consulta.png`). Reemplazar por los originales cuando estén disponibles.
3. Compilación final: **EXITCODE=0**, `ePOS.exe` regenerado (04/11/2026 11:44).

### Pendientes / Observaciones
- Warning `MSB3284` (type library 648a5603... no registrada) en `CapaLogica.csproj` — no bloquea.
- Warnings `rsOverlappingReportItems` en reportes RDLC — no bloquean.
- Los archivos `relojArena.ico`, `Cashea_QR.jpg`, `Logo_Cashea.png`, `Codigo QR.ico` originales no se encontraron en `C:\Desarrollo2022` ni `C:\ProyectosNet1`; se usaron placeholders.

### 4. Diseñador de formularios no carga ("form dañado")
- Síntoma: Visual Studio abre el formulario pero no muestra la vista de diseño; la Lista de Errores muestra excepciones.
- Causa detectada: el `HintPath` de `DevComponents.DotNetBar2.dll` en `CapaVisual_Login.csproj` apuntaba a `C:\Program Files (x86)\DotNetBar for Windows Forms\DevComponents.DotNetBar2.dll`, ruta que **no existe** en la máquina.
- El build compilaba porque MSBuild encontraba el DLL en `bin\Debug`; el diseñador usa el `HintPath` y fallaba.
- Corrección: se cambió el `HintPath` a `..\..\AppUtilitarios\Librerias\DevComponents.DotNetBar2.dll`.
- Recompilado: **EXITCODE=0**.
- **Pendiente:** recargar el proyecto/cerrar y abrir Visual Studio para que el diseñador tome la nueva ruta y verificar si carga. Si sigue fallando, se requiere el texto exacto del error de la Lista de Errores.

### 5. Promociones aplicadas a varias monturas/lentes de sol (solo venta directa)
- Archivo app: `CapaLogica\CargarOrdenes\L_Articulo.cs`.
- `EjecutarPromociones` (L2958): envia `Cod_DetVta` en `@PARAMETRO20` a los SPs de promocion (L3148-3154).
- `AplicarPromocionesEnGrid` (L3251):
  - Politica L3279-3291: el descuento a TODAS las lineas M/L aplica UNICAMENTE a venta directa (`glbTipoTrabajo == "001"`).
  - Contrato explicito: columna `DCTO_ML_TODAS_LINEAS` devuelta por el SP (L3296-3303).
  - Deduccion automatica: si no hay contrato y `PORCDCTO > 0`, se generaliza cuando `PRECIOMONT_DESC` coincide con aplicar el porcentaje a `PRECIOMONT` (tolerancia 0.02) — L3311-3324.
  - Aplicacion: primera linea M/L siempre; lineas adicionales solo si `aplicaDctoMLTodasLineas` (L3391-3428).
- Trabajo reservado: queda excluido porque `esVentaDirecta` exige `"001"`; el tipo "08" no activa el descuento a todas las lineas. Ademas, el script SQL `C:\Users\jreina\Desktop\Script\Actualizacion_Promos_Alianza_CodDetVta.sql` devuelve `MOTIVO_NO_APLICA='ES_RESERVADO'` para `@COD_DETVTA='08'` en las promos 271/272/273.
- **Nota:** `DCTO_ML_TODAS_LINEAS` no aparece en ningun SP guardado en `Desktop\Script`; el camino activo hoy es la deduccion automatica. `AppUtilitarios\CapaLogica\CargarOrdenes\L_Articulo.cs` NO tiene esta logica (solo `CaroniPOS_Desarrollo`).

### 6. Promo 275 (50 Horas Caroni): descuento a TODA la compra (2026-11-10)
- Bug: la promo 275 descontaba solo la montura; el cristal quedaba a precio de lista.
- Causa SQL: `CPOS_Promo_50HorasCaroni` inicializaba `@PRECIOCRT_DESC = @PRECIOCRT` y `@PRECIOSERV_DESC = @PRECIOSERV`; la app aplica `PRECIOCRT_DESC` a la linea del cristal, por eso no bajaba.
- Referencia: `CPOS_Promo_Descuento_Mastercard` (237) calcula cristal/servicio/LC con el mismo `@PORCDCTO`.
- Fix en `C:\Users\jreina\Desktop\Script\Promo_50HorasCaroni_2026_275.sql` (bloque `IF @RESULTADO = 'APLICA'`):
  - `SET @PRECIOCRT_DESC  = @PRECIOCRT  - ((@PRECIOCRT  * @PORCDCTO) / 100)`
  - `SET @PRECIOSERV_DESC = @PRECIOSERV - ((@PRECIOSERV * @PORCDCTO) / 100)`
  - `IF @PRECIOLC IS NOT NULL SET @PRECIOLC_DESC = @PRECIOLC - ((@PRECIOLC * @PORCDCTO) / 100)`
- Nuevo script de despliegue: `Script_Promo_50HorasCaroni_275_Total.sql` (DROP+CREATE solo del SP, no toca TB_PROMOCIONES).
- `Script_pEvaluoPromociones_Completo.sql` no tenia la rama 275 (produccion si): se agrego `IF @CODPROMO = '275'` y la verificacion paso de 48 a 49 ramas.
- Sin cambios C#: `AplicarPromocionesEnGrid` ya aplica `PRECIOCRT_DESC` al cristal y `PORC_SERVICIO_DESC` a servicios.
- PENDIENTE: ejecutar el script en la BD y probar convencional montura+cristal (mismo % en ambas lineas).
- NOTA: el script consolidado sigue sin la rama 276 (Mercantil) que si esta en produccion; incluirla antes de redesplegarlo.
- Revision SQL (sql-expert) + parches aplicados (2026-11-10):
  - R2 (RIESGO): `@MONTURADOLAR = ISNULL(PrecioEnDolares, ART_PVP / NULLIF(@TasaDia,0))` en `Promo_50HorasCaroni_2026_275.sql` y en `Script_Promo_50HorasCaroni_275_Total.sql` (evita division por cero si no hay tasa del dia).
  - R1 (RIESGO): nuevo helper `CeldaDecimal(DataRow, string)` en `L_Articulo.cs` (CaroniPOS y AppUtilitarios). Reemplaza los cast directos `(decimal)row["PRECIOCRT_DESC" | "PRECIOMONT_DESC" | "TOTLC"]`, que lanzaban `InvalidCastException` si la promo devolvia NULL. Ahora, si el valor es NULL, se conserva el precio actual de la linea.
  - R4 (RIESGO): bloque de aviso de permisos en `Script_Promo_50HorasCaroni_275_Total.sql` (el DROP borra GRANT/DENY explicitos; incluye query para revisarlos antes).
  - Compilacion `CapaLogica.csproj` en ambas soluciones: EXITCODE=0.
- PENDIENTE E1 (ERROR de datos, requiere decision de negocio): `Promo_50HorasCaroni_2026_275.sql` asigna vigencias distintas segun exista o no el registro: INSERT 13/11/2026-15/11/2026 vs UPDATE 30/10/2026-30/11/2026. Falta unificar.
- PENDIENTE R3: los rangos `S,T,U,V` no estan cubiertos en ninguna rama y los comentarios dicen "K..V (30%)" / "50%" mientras los porcentajes son 35/25/20/50. Confirmar si es intencional.
- DECISION (usuario, 2026-11-10): NO modificar el bloque TB_PROMOCIONES de `Promo_50HorasCaroni_2026_275.sql`. El despliegue se hace SOLO con `Script_Promo_50HorasCaroni_275_Total.sql` (DROP+CREATE del SP), que no toca vigencias. La incoherencia INSERT 13-15/11 vs UPDATE 30/10-30/11 queda documentada, sin corregir.

### 7. Promo 275 - CONDICIONES OFICIALES aplicadas al SP (2026-11-10)
El usuario entrego el documento con las condiciones reales de la promo. Se reescribio el bloque de rangos de `CPOS_Promo_50HorasCaroni`:

| Rango (CodRango) | % | Exclusion de marca |
|---|---|---|
| A1 | 35% | ninguna |
| G, H, I, J, K, L, M, N, O, P, Q, R | 25% | ninguna |
| S, T, U, V, W, X, Y, Z, 1..12 | 20% | Cartier (CR) y Montblanc (MB) |
| Outlet: AR, BR, CR, ZR, DR..NR | 50% | ninguna |

Correcciones respecto a la version anterior:
- Faltaban los rangos `S, T, U, V` en el tramo del 20% (la version previa empezaba en `W`).
- El veto Cartier/Montblanc estaba aplicado a G..R y a Outlet, donde NO corresponde. Ahora solo excluye el tramo 20%.
- Se unificaron las dos ramas (CONVENCIONAL y VENTA DIRECTA) en una sola condicion:
  `(CONVENCIONAL + TIPOVENTA 002 + montura/cristal propios = 0 + cristal no vacio) OR (DIRECTA + TIPO_MONTURA = 'L')`.
- `SET @PRECIOMONT_DESC` salio de cada IF y se calcula una sola vez en el bloque APLICA.
- "COMPRA TOTAL" vs "A LA PIEZA": si `@TIPO_MONTURA = 'L'` (lente de sol) el descuento es SOLO a la pieza; `PRECIOCRT_DESC`, `PRECIOSERV_DESC`, `TOTLC` y `PORC_SERVICIO_DESC` quedan en 0 / precio de lista, porque la condicion del documento dice "descuento a la pieza". Para montura se mantiene el descuento a montura + cristal + servicio + LC.
- Comentarios obsoletos corregidos (decian "A1..J (50%)" y "K..V (30%)").
- `Script_Promo_50HorasCaroni_275_Total.sql` regenerado desde el fuente: SP identico (187 lineas comparadas, 0 diferencias), BEGIN/END balanceados 10/10, 1 solo CREATE PROCEDURE, sin sentencias sobre TB_PROMOCIONES.
- Compilacion no afectada (no se toco C# en este paso).
- PENDIENTE: desplegar el SP y validar en mostrador los 5 escenarios (montura A1, montura G..R, montura S..12, Cartier en S..12, lente de sol con cristal formulado).
- CONFIRMACIONES (usuario, 2026-11-10): (1) Cartier/Montblanc SI reciben 25%% en G..R y 50%% en Outlet (solo se excluyen del tramo 20%%); (2) "a la pieza" es literal para lente de sol: cristal formulado y servicio AR sin descuento; (3) el LENTE DE CONTACTO NO participa en la promo 275 -> se elimino el descuento de LC en el SP (`@PRECIOLC_DESC` queda en precio de lista y `TOTLC` lo devuelve sin tocar). Archivos: `Promo_50HorasCaroni_2026_275.sql` y `Script_Promo_50HorasCaroni_275_Total.sql` (SP identico, 184 lineas, BEGIN/END 10/10).

### 8. Boton "Marcar asistencia" en el aviso de horas excedidas (2026-11-11)
- Antes el boton solo aparecia cuando el usuario NO habia marcado asistencia ("No ha marcado asistencia para el dia de hoy").
- Ahora tambien aparece con el mensaje "Han transcurrido mas de N horas desde su ultima marca de asistencia, registre su salida", para que el usuario pueda registrar la salida desde el propio mensaje.
- Cambios:
  - `L_CierreCaja.VerificarTiempoMaxTrabajo(...)`: nuevo parametro opcional `Action<string> mostrarErrorAsistencia = null`; el aviso de horas excedidas lo usa si viene informado y cae a `mostrarError` si no.
  - `BuscoAsistencia` y `BuscoAsistencia3` (CapaLogica/CierreCaja_Logica/L_CierreCaja.cs): pasan `mostrarErrorAsistencia` a `VerificarTiempoMaxTrabajo`.
  - `FrmCierredeCaja.VerificarTiempoMaxTrabajo(string, string)`: el mensaje de horas excedidas usa `FrmMensajes.MostrarErrorAsistencia(...)` (co = 4) en lugar del `_FrmMensajes` plano; se elimino el codigo muerto que quedaba detras del `return`.
- Sin cambios en AppUtilitarios: ese proyecto no tiene `FrmAsistencia`.
- Compilacion: `CapaLogica.csproj` y `CapaVisual_Login.csproj` EXITCODE=0.
- Alcance: el flujo de `FrmCierredeCaja` sigue devolviendo `false` (bloquea la operacion), igual que antes; el usuario marca la salida y repite la accion.

### 9. Atajo F2 / Ctrl+F2 -> Marcar asistencia desde FrmPrincipal (2026-11-11)
- Objetivo: poder abrir `FrmAsistencia` de forma voluntaria, antes de que la validacion de horas lo exija.
- Implementacion en `CapaPresentacioCaroniPOS\FrmPrincipal.cs`:
  - `FrmPrincipal : Form, IMessageFilter`; el filtro se registra en el constructor (`Application.AddMessageFilter(this)`) y se retira en `FrmPrincipal_FormClosed` (que ya existia y llamaba a `Application.Exit()`).
  - Se uso `IMessageFilter` y NO `KeyPreview` porque las pantallas se hospedan dentro de `PnlListadoOrdenes` (`TopLevel = false`) y no llegan los KeyDown al formulario principal.
  - `PreFilterMessage`: captura `WM_KEYDOWN` + `Keys.F2` solo si `Form.ActiveForm == this` (si hay un modal como `FrmMensajes` o `FrmClaveGerente`, se ignora).
  - `Ctrl+F2` abre siempre. `F2` solo abre cuando el foco NO esta en un `DataGridView` (F2 = editar celda) ni dentro de `FrmCargarOrden` (ahi F2 ya se usa para buscar cliente/articulo en 5 handlers).
  - El foco real se obtiene con `GetFocus()` (user32) + `Control.FromHandle`, porque `Form.ActiveControl` se corta en el `Panel` (los Panel no son `ContainerControl`).
  - `MostrarFormularioAsistencia()` evita duplicados (revisa `Application.OpenForms`) y abre `FrmAsistencia` con `ShowDialog(this)`.
- Notas de compilacion: `Message` es ambiguo en FrmPrincipal porque existe `EnvioPagoMovil.Message`; se califico como `System.Windows.Forms.Message`.
- Compilacion: `CapaVisual_Login.csproj` EXITCODE=0. `CapaLogica` no cambio.
- PENDIENTE: probar en la app que F2 abre la asistencia desde Inicio/Lista de ordenes y que en Cargar Orden F2 sigue buscando cliente/articulo.

### 10. Boton "Marcar asistencia" en "No ha marcado asistencia para la entrada del turno" (2026-11-11)
- `CapaLogica\CierreCaja_Logica\L_CierreCaja.cs`: en las ramas EPOS (`IActivarAsisDia == "1"`) de `BuscoAsistencia` y `BuscoAsistencia3` el mensaje ahora usa `mostrarErrorAsistencia` cuando viene informado y cae a `mostrarError` si no (mismo patron que "No ha marcado asistencia para el dia de hoy").
- Las ramas BIOADMIN (huella) se dejaron intactas: no hay interfaz EPOS para abrir FrmAsistencia.
- Compilacion: `CapaLogica.csproj` EXITCODE=0.
- Mensajes de asistencia que YA tienen el boton: "No ha marcado asistencia para el dia de hoy", "No ha marcado asistencia para la entrada del turno", "Han transcurrido mas de N horas...".

### 11. Alianzas: el convenio del cliente no se marcaba en el panel (2026-11-12)
- Sintoma: cliente 18001087 cargado en FrmCargarOrden, con convenio en TB_CTEPPAL.CodConvenios, pero al abrir el panel de Alianzas la casilla no aparecia marcada.
- Causa raiz (comparacion textual): `MarcarConveniosEnGrids` partia el CSV solo por coma y comparaba el texto tal cual contra `DgvConvenio.ColCodigo`. Dos casos lo rompian:
  1. `TB_CONVENIOS.Codigo` esta rellenado con ceros ("011") y el origen del dato en TB_CTEPPAL puede guardar el mismo convenio sin ceros ("11"). Con comparacion textual no coinciden.
  2. Si el CSV usa otro separador (";", "|", espacio, "/"), todo el valor queda como un unico token ("011;008") y no coincide con ninguna fila.
- Cambios:
  - `CapaLogica\CargarClientes_Logica\LCliente.cs`: nuevos helpers publicos estaticos
    `SepararCodigosConvenio(csv)` (separa por , ; | / - y espacio) y
    `NormalizarCodigoConvenio(codigo)` (numerico -> sin ceros a la izquierda; texto -> mayusculas).
  - `L_Cliente.ObtenerClientePagadorAlianza`: usa los mismos helpers para decidir si el cliente tiene un convenio de alianza (008/009/010). Misma causa raiz: "8" vs "008".
  - `FrmCargarOrden.MarcarConveniosEnGrids`: compara normalizado en ambos grids y registra en %TEMP%\convenios_error.log los codigos del cliente que NO encontraron fila (antes solo logueaba si no marcaba ninguno).
  - `FrmCargarOrden.llenarcampos`: el cache de convenios se lee con la llave de la fila devuelta por la busqueda (`CTE_CedIden` / `CTE_Nacio`), no con lo que muestran los controles. El combo de nacionalidad solo tiene V, E y N: para cualquier otra letra quedaba vacio y la consulta por convenios no encontraba la fila.
  - `FrmCargarOrden.RefrescarCodConveniosDesdeBase`: si cedula o nacionalidad estan vacias en los controles, cae a la fila de `dtCliente`.
- Compilacion: `CapaLogica.csproj` y `CapaVisual_Login.csproj` EXITCODE=0.
- DIAGNOSTICO PENDIENTE (sin cadena de conexion en esta maquina): si tras el fix sigue sin marcar, revisar %TEMP%\convenios_error.log (linea `FrmCargarOrden.MarcarConveniosEnGrids`) y consultar:
    SELECT CTE_CedIden, CTE_Nacio, CodConvenios FROM TB_CTEPPAL WHERE CTE_CedIden = '18001087';
    SELECT Codigo, Nombre, EsConvenio FROM TB_CONVENIOS WHERE Codigo IN ('011','11');
    SELECT COL_LENGTH('dbo.TB_CTEPPAL','CodConvenios') AS ExisteColumna;
  Si el convenio no existe en TB_CONVENIOS no hay fila que marcar: hay que darlo de alta en el catalogo.
- CAUSA REAL CONFIRMADA (2026-11-12): la 011 SI esta en TB_CONVENIOS con EsConvenio = 1, pero NO CABIA en el grid.
  Verificado contra BD085JR: TB_CONVENIOS tiene 11 filas, 6 con EsConvenio = 1 (001, 007, 008, 009, 010, 011);
  011 "Empleado Banco Mercantil" es la SEXTA de la lista de alianzas.
  `DgvConvenio` estaba en 443x131 con `ScrollBars = None`: con la fuente Century Gothic 11.25F entran ~4 filas,
  el resto queda recortado y sin barra para llegar a el. Por eso el cajero no veia la 011 ni podia marcarla
  (aunque el codigo de marcado era correcto y el dato coincidia exacto).
- Fix de UI en `FrmCargarOrden.Designer.cs` (panel Alianzas):
  - `Pnl_Convenio`: 465x429 -> 465x470 (cabe en tabPage1, que mide 1043x513).
  - `DgvNoConvenio`: 443x130 -> 443x150 y `ScrollBars = Vertical`.
  - `Lbl_Convenio_Titulo`: y 211 -> 225.
  - `DgvConvenio`: y 229 -> 243, 443x131 -> 443x175 y `ScrollBars = Vertical`.
  - `Btn_VolverConvenio`: y 384 -> 425.
  Con esto se ven las 6 alianzas actuales y, si el catalogo crece, la barra de desplazamiento permite llegar al resto.
- Compilacion: `CapaVisual_Login.csproj` EXITCODE=0.
- NOTA: la normalizacion de codigos del punto 11 se mantiene (es correcta y evita el caso "11" vs "011"), pero NO era
  la causa de este reporte: los datos son "011" exacto en ambas tablas.

### 12. Promocion 277 "Ahorra y ve Mejor III" (2026-11-12)
- Vigencia: 05/12/2026 al 15/01/2027. 20% para rangos AS, BS, CS, DS, ES, FS; 15% para GS, HS, IS, JS, KS, LS, MS, NS, OS, PS, QS, RS.
- Archivo: `Scripts\Promo_277_AhorraYVeMejor_III.sql` (idempotente, SQL Server 2008 R2).
- Contenido:
  1. SP `dbo.CPOS_AhorrayVeMejor_III` (mismo contrato que 254/266/276: RESULTADO, CODPROM, PRECIOMONT_DESC, PRECIOCRT_DESC, PRECIOAR_DESC, PORCDCTO, PORC_SERVICIO_DESC, DCTO_ML_TODAS_LINEAS; segundo resultset excluye A000004).
  2. Rama `'277'` en `pEvaluoPromociones` insertada dinamicamente (ancla antes del bloque CASADA `'232'`; respaldo despues de los DECLARE BIT). No reemplaza el procedimiento completo.
  3. Registro en `TB_PROMOCIONES` con fechas y `Prom_Cond1 = 'DESCUENTO = 0'`.
- Reglas aplicadas en el SP: solo CONVENCIONAL/002 o DIRECTA/001; montura propia = 0; cristal propio = 0; cristal no vacio (no montura sola); montura/cristal/AR sin `PorctDescuento` (evita doble descuento).
- El descuento se aplica cambiando el precio unitario (`ART_PVP`), por lo que NO aparece como linea de descuento en la factura.
- LC y prima A000004 quedan sin descuento (mismo criterio que 254/266/276).
- No se ejecuto contra la BD: el servidor `vcaronibd1\vcaronibd1` no estaba accesible al generar el script.

### 13. Numero de transferencia Seguros Mercantil (2026-11-16)
- Objetivo: en ordenes con la promocion 259 y metodo de pago "Transferencia", capturar el numero con formato `A` + 10 digitos y luego imprimirlo en la factura fiscal debajo de "Numero Orden".
- Archivo SQL: `Scripts\SP_CPOS_ObtenerNroTransferenciaSeguros.sql` (idempotente, SQL Server 2008 R2).
  - SP `dbo.SP_CPOS_ObtenerNroTransferenciaSeguros` (@CodSucursal, @NumOrdserv, @Revision).
  - Valida promo 259 en `TB_DEORDSER`, pago "Transferencia" en `TB_TIPOPAGO`, abono no anulado y referencia con al menos un digito.
  - Devuelve el primer pago registrado (`ORDER BY ID_Abono`) o NULL si no aplica.
- Capa de datos: `D_DetalleOrden.ObtenerNroTransferenciaSeguros(...)` reutiliza el `SqlCommand` de la transaccion de facturacion para ver los abonos aun no confirmados.
- Captura (`FrmFactutaracion.cs`):
  - `txtTranferencia_Enter` / `Click` prefijan `A` y dejan el cursor despues cuando la orden es promo 259 + Transferencia.
  - `txtTranferencia_TextChanged` mantiene `A` + hasta 10 digitos y cubre el pegado con mouse.
  - `txtTranferencia_KeyPress` solo permite digitos en ese modo.
  - `MaxLength` pasa a 11 en el modo y vuelve a 15 al cambiar de metodo.
- Validacion: al procesar el pago se exige exactamente `^A\d{10}$`; si no cumple, se muestra el mensaje y no se agrega el abono.
- Impresion: en `ImprimirFacturaFiscal` se consulta la SP antes de abrir la factura y se imprime `Orden Seguros Mercantil: A##########` solo si hay valor.
- Datos historicos: si la referencia guardada no tiene la `A`, se antepone y se conservan los digitos almacenados.
- Compilacion: `ePOS.sln` Debug EXITCODE=0 (solo warnings preexistentes).
- Pruebas sugeridas:
  1. Venta normal con Transferencia: no debe aparecer la linea en la factura.
  2. Orden promo 259 + Transferencia: el campo debe abrir con `A` y cursor despues; solo acepta 10 digitos.
  3. Intentar procesar con menos de 10 digitos o con letras: debe bloquear el pago con el mensaje de formato.
  4. Facturar la orden anterior: debe imprimir `Orden Seguros Mercantil: A##########` debajo de `Numero Orden`.
  5. Orden antigua con referencia sin `A`: debe imprimir `A` + los digitos guardados.
  6. Orden con dos pagos Transferencia: debe imprimir el primero registrado con digitos.
- PENDIENTE: ejecutar `Scripts\SP_CPOS_ObtenerNroTransferenciaSeguros.sql` en la BD y probar en mostrador los escenarios anteriores.
=======

### 12. Script 279/280: Msg 2714 al ejecutar dos veces (2026-11-16)
- Sintoma: `Promo_50HrsIIYNavidadCaroni_2026_279_280.sql` falla en la segunda ejecucion con
  "Msg 2714 ... There is already an object named 'CPOS_Promo_50HorasCaroni_II'".
- Causa raiz (estructura de lotes): faltaba un `GO` despues del `END` que cierra
  `CPOS_Promo_NavidadCaroni_2026`. Un `CREATE PROCEDURE` se lleva TODO lo que sigue hasta el
  proximo `GO`, asi que el bloque `IF EXISTS ... DROP PROCEDURE [dbo].[CPOS_Promo_50HorasCaroni_II]`
  quedo DENTRO del cuerpo del procedimiento de Navidad y nunca se ejecutaba al instalar.
  Verificado contra BD085JR: `OBJECT_DEFINITION('dbo.CPOS_Promo_NavidadCaroni_2026')` tenia el
  DROP en su linea interna 193; el cuerpo tenia 194 lineas (185 lineas de codigo propio + el DROP
  ajeno). Reproducido en tempdb con procedimientos de prueba: sin el `GO`, el DROP aparece en la
  definicion del primer procedimiento del lote y la segunda ejecucion falla con 2714.
- Riesgo mayor encontrado: mientras ese cuerpo siga en la base, cada vez que se aplique la promo
  280 el procedimiento ejecuta el DROP y BORRA `CPOS_Promo_50HorasCaroni_II` -> la promo 279
  empieza a fallar con "Could not find stored procedure". `pEvaluoPromociones` tiene las ramas
  279 (EXEC CPOS_Promo_50HorasCaroni_II) y 280 (EXEC CPOS_Promo_NavidadCaroni_2026).
- Fix: `GO` nuevo despues del `END` de Navidad y comentario explicando por que es obligatorio;
  el guard del DROP de 50 Horas II queda como lote propio (se estandarizo a
  `IF EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(...) AND type IN (N'P','N'PC'))`).
- Verificacion: los lotes de los tres procedimientos se extrajeron, se renombraron a `ZZ_*` y se
  ejecutaron DOS veces seguidas en tempdb -> EXITCODE=0 en ambas; luego se comprobo que
  `ZZ_CPOS_Promo_NavidadCaroni_2026` ya NO contiene ningun `DROP PROCEDURE`. tempdb quedo limpio.
- Barrido preventivo: se escanearon los 465 .sql de `C:\Users\jreina\Desktop\Script` buscando lotes
  con `CREATE PROCEDURE` seguido de un `DROP PROCEDURE` sin `GO` intermedio: ninguno mas.
- PENDIENTE: re-ejecutar el script corregido en BD085JR para reemplazar el cuerpo contaminado de
  Navidad (el script ya es idempotente).

### 13. Auditoria del mapeo de sucursales en OJO_SOLO_PRODUCCION_ConfigCashea.sql (2026-11-18)
- Archivo auditado: `C:\Users\jreina\Desktop\Script\OJO_SOLO_PRODUCCION_ConfigCashea.sql` (tabla variable @Mapeo).
- Inventario del script: 67 filas -> 64 sucursales distintas, 66 UUID de caja. Solo 155 (cajas 1 y 2) y 143
  (cajas 1, 2 y una fila extra sin caja) tienen mas de una fila.
- Comparado contra la lista de referencia entregada por el usuario (73 codigos):
  - FALTAN 9: 145, 147, 160, 161, 163, 251, 252, 301, 302. Ninguna aparece en el script.
  - SOBRAN 0: los 64 codigos del script estan en la lista de referencia. Cobertura 64/73 = 87.7%.
  - Efecto: en esas 9 sucursales el script imprime "AVISO: La sucursal X no existe en el mapeo de Cashea.
    No se realizara ningun cambio." y sale sin configurar nada (RETURN en el paso 4.1).
- Anomalias internas detectadas (no relacionadas con la lista):
  1. Linea 160: la sucursal 143 aparece con una SEGUNDA ApiKey (a0f37a0b...) distinta de la de las lineas
     140-141 (9493dab3...). El SELECT DISTINCT del paso 5.b inserta DOS filas Cashea_ApiKey para 143.
  2. Linea 139: UUID de la 127 con 35 caracteres ('ecfcfe6-...', primer bloque de 7).
  3. Linea 144: UUID de la 078 con 35 caracteres ('cd30948-...').
  4. Linea 2: `set TipoPag_ST = 'A' where COD_PAGO = '024'` con comentario "Inactiva integracion Cashea";
     'A' = Activo (023 y 026 estan en 'A', 024 esta en 'I'), asi que la sentencia REACTIVA el 024.
- Verificado contra BD085JR: TB_SUCURSALES tiene 69 filas; NO contiene 145,147,160,161,163,301,302 y si
  contiene 251/252 (Internet = 0). Es decir, el catalogo local no sirve como lista de referencia.
- PENDIENTE: conseguir ApiKey y UUID de caja de las 9 sucursales faltantes (los entrega Cashea) para
  agregarlas a @Mapeo. Sin esos datos no se pueden inventar las filas.

### 14. Validacion de "credenciales-Optica Caroni (1)" contra ConfigCashea (2026-11-18)
- El archivo `C:\Users\jreina\Desktop\Script\credenciales-Optica Caroni (1)` NO tiene extension pero es un PDF
  (cabecera %PDF-1.3, 66.5 KB) y esta CIFRADO.
- Detalle del cifrado: /Filter /Standard, /V 1, /R 2 (RC4 40 bits), /P -4 (todos los permisos concedidos),
  /Encrypt 159 0 R con /O y /U de 32 bytes. P = -4 con todos los permisos abiertos indica que el cifrado
  existe solo para exigir contrasena de apertura (password de usuario), no por DRM.
- `pdftotext -layout` y `pdftotext -upw ""` fallan ambos con "Command Line Error: Incorrect password".
  El PDF se compone de texto (15 referencias a /Font, 3 a /Image): una vez abierto el texto se extrae bien.
- No hay otra transcripcion de los datos: se buscaron las cadenas de la ApiKey/UUID de la sucursal 112
  ('e1f328ee...', 'ae3eba9b...') en Desktop y Documents y solo aparecen en los dos scripts ConfigCashea.
- BLOQUEO: se necesita la contrasena del PDF (o un export sin cifrar) para hacer el diff fila por fila
  contra las 67 filas de @Mapeo de OJO_SOLO_PRODUCCION_ConfigCashea.sql.

### 15. Diff credenciales Cashea (PDF) vs OJO_SOLO_PRODUCCION_ConfigCashea.sql (2026-11-18)
- Fuente de verdad: `credenciales-Optica Caroni (1)` (PDF cifrado, abierto con pdftotext -upw). 71 entradas:
  64 con codigo `SUC. NNN` y 7 sin codigo (todas Farmatodo/otras: La Florida, Trigalena, Maracaibo,
  Fuerzas Armadas CCS, Lecheria, Los Palos Grandes, Nelly).
- Estado del script al momento del diff: 74 filas / 69 codigos (el usuario agrego 160,161,163,301,302
  desde otra fuente; esos 5 no figuran en el PDF y no se pueden validar con el).
- DIFERENCIAS DE APIKEY (2):
  - 019 linea 113: PDF b63e64a0... / script 663e64a0... (primer caracter).
  - 015 linea 129: PDF 7b288c08... / script 76288c08... (segundo caracter).
- APIKEY MAL ASIGNADA (1): linea 160 tiene la ApiKey `a0f37a0b...` que en el PDF pertenece a
  "Optica Caroni Farmatodo Lecheria" (entrada SIN codigo), asignada al codigo 143. El resultado es que
  la 143 queda con DOS ApiKey distintas y el SELECT DISTINCT del paso 5.b inserta 2 filas Cashea_ApiKey.
- DIFERENCIAS DE UUID (6):
  - 082 linea 138: PDF 14146e0b-4da1-457f-95c8-9856d1a39724 / script ...-457f-9588-...
  - 127 linea 139: PDF eecfcfe6-ddf4-... / script ecfcfe6-ddf4-...   (falta la 'e' inicial, 35 car)
  - 078 linea 144: PDF acd30948-6988-4b95-... / script cd30948-6988-4695-... (falta 'a' y 4b95 vs 4695)
  - 031 linea 146: PDF e55c4936-8b22-4223-85e7-... / script ...-8577-...
  - 021 linea 148: PDF 5eb72d6c-b3b3-44d1-a018-65e24d0b6961 / script ...-6524d0b69619
  - 131 linea 150: PDF a5632a4e-85a6-... / script a5632a4e-856a-...
  Resultado: 56 de los 64 codigos del PDF quedan exactos; 8 tienen diferencias.
- NO faltan sucursales del PDF en el script: los 64 codigos del PDF estan presentes.
- Las 7 entradas del PDF sin codigo: 6 ApiKeys NO estan en el script (FARMATODO LA FLORIDA,
  la Trigalena, Maracaibo, Fuerzas Armadas CCS, LOS PALOS GRANDES, Nelly) y la de Lecheria esta mal
  asignada a 143. Esas sucursales quedarian sin configuracion de Cashea.
- BUG ESTRUCTURAL (critico): el usuario cambio la 4a columna de `NroCaja INT` a `HostName VARCHAR(50)`.
  El paso 5.d filtra `AND m.HostName IS NOT NULL`, y solo 155/301/302 tienen valor -> 66 de 69 sucursales
  NO insertarian Cashea_Uuid_Caja. En la version anterior todas las filas de una caja tenian NroCaja = 1.
  Ademas `CASE m.HostName WHEN 1` depende de conversion implicita varchar->int: si algun dia se guarda
  un hostname real en esa columna, revienta. Deberia ser `WHEN '1'` / `WHEN '2'`.
- PENDIENTE: aplicar las 8 correcciones, borrar la fila 160 (o reasignar esa ApiKey a la sucursal de
  Lecheria que corresponda), decidir el tema HostName/NroCaja y agregar las 6 entradas Farmatodo con su codigo.

### 16. Msg 2714 en Promo_50HrsIIYNavidadCaroni_2026_279_280.sql - RESUELTO y desplegado (2026-11-23)
- Causa raiz: faltaba un GO. El bloque IF EXISTS/DROP de CPOS_Promo_50HorasCaroni_II estaba en el MISMO
  lote que el CREATE de CPOS_Promo_NavidadCaroni_2026, asi que el DROP quedaba como texto del cuerpo de
  Navidad y nunca se ejecutaba. Primera ejecucion OK (50Horas no existia); segunda fallaba con
  Msg 2714 "There is already an object named 'CPOS_Promo_50HorasCaroni_II'".
- Peor efecto ya en produccion: el Navidad desplegado BORRABA CPOS_Promo_50HorasCaroni_II cada vez que se
  evaluaba la promo 280. pEvaluoPromociones tiene las dos ramas (279 -> 50HorasCaroni_II, 280 -> Navidad),
  asi que la primera venta con 280 dejaba la 279 rota.
- Fix aplicado en el script: GO agregado en la linea 353 (fin del cuerpo de Navidad) + comentario explicativo
  en 355-364. Lotes correctos: 1-71, 72-153, 154-158 (DROP Navidad), 159-163 (SETs), 164-353 (CREATE Navidad),
  355-367 (DROP 50Horas), 368-374 (SETs), 375-559 (CREATE 50Horas), 560-568 (DROP pEvaluo), 569-575 (SETs),
  576-1135 (CREATE pEvaluo).
- Verificacion en tempdb: lotes extraidos con nombres ZZ_*, ejecutados DOS veces -> EXITCODE=0 en ambas.
  El cuerpo de ZZ_Navidad ya no contiene ningun DROP PROCEDURE. Cuerpo de 50Horas identico al del script
  (solo 2 lineas en blanco de diferencia). Barrido de los 465 .sql de Desktop\Script: ningun otro archivo
  tiene el patron CREATE PROCEDURE + DROP sin GO intermedio. tempdb limpio.
- Estado verificado en BD085JR (2026-11-23):
  * CPOS_Promo_NavidadCaroni_2026 = EXISTE, 190 lineas, LIMPIA (sin DROP PROCEDURE).
  * CPOS_Promo_50HorasCaroni_II = EXISTE (sobrevivio; no se ha facturado con la 280).
  * CPOS_Promo_50HorasCaroni = EXISTE. pEvaluoPromociones = EXISTE (28226 caracteres).
  * Ninguno de los tres procedimientos esta contaminado.
  * pEvaluoPromociones tiene las 2 ramas y los 2 filtros: 279 -> CPOS_Promo_50HorasCaroni_II, 280 -> Navidad.
  * Promos: 279 "100 Horas de Descuento" 27/11/2026-30/11/2026; 280 "Navidad Caroni 2026" 01/12/2026-04/01/2027.
    Hoy 23/11/2026: la 279 aun no arranca, no hay ventas afectadas.
- El script ya se re-ejecuto en BD085JR con el GO corregido: el objeto Navidad quedo limpio. Tarea cerrada.
- PENDIENTE (heredado de la seccion 15): el diff de credenciales Cashea sigue sin aplicarse al script
  OJO_SOLO_PRODUCCION_ConfigCashea.sql (8 diferencias + fila espuria de la 143 + bug HostName/NroCaja).

### 17. FrmClaveAutorizada: rotulo con el TipoCalculo de la clave (2026-11-23)
- Requerimiento: mostrar en rojo, debajo de TxtClave, el TipoCalculo que la clave tiene en
  TIPOSCLAVEAUTORIZADA para el codigo con el que se abrio el formulario.
- Decisiones tomadas con el usuario:
  1. Proyecto: CapaPresentacioCaroniPOS (CapaVisual_Login.csproj).
  2. Texto: "Tipo de cálculo: <valor>" con el valor crudo de la columna.
  3. Se consulta una sola vez, al abrir el formulario (Load).
  4. Sin codigo -> se consulta "001" (el usuario lo pidio asi).
  5. Codigo inexistente en la tabla -> se oculta el rotulo.
  6. Rojo fijo en ambos temas (FormatoOsc y FormatoClar).
- Archivos modificados:
  - CapaDatos/CveAutorizado_Datos/D_ClaveAutorizada.cs: nuevo metodo ObtenerTipoCalculo(string).
    Devuelve el TipoCalculo o null si el codigo no existe. Se agrego porque el metodo existente
    BuscarTipoVentaClave hace dt.Rows[0]["Valor"] y lanza excepcion cuando no hay filas.
    Usa SqlConnection en using (LeerCadena abre una conexion nueva en cada llamada).
  - CapaPresentacioCaroniPOS/FrmClaveAutorizada.Designer.cs: nuevo Label LblTipoCalculo en
    (192, 296), AutoSize, Century Gothic 9.75 Bold, ForeColor Red, Visible = false, TabIndex 121.
    Ubicado debajo de TxtClave (268 + 20) y arriba de los botones (y = 339); no se traslapa.
  - CapaPresentacioCaroniPOS/FrmClaveAutorizada.cs: MostrarTipoCalculo() llamado al final del Load.
- Compilacion: MSBuild 2019 /t:Compile sobre CapaDatos.csproj y CapaVisual_Login.csproj: EXITCODE=0
  en ambos. Los warnings son preexistentes (CS0219, CS0168, CS0169, CS0252, etc.).
- Datos verificados en BD085JR: 001=ESPECIAL, 002=ANULAR, 003=ANULAR, 014=FACTURAR, 016=REVISAR.
  La tabla ya tiene aplicado el mapeo del script Update_TIPOSCLAVEAUTORIZADA_TipoCalculo.sql.
- INCONSISTENCIA DETECTADA (no resuelta): cuando el formulario se abre con CodigoTipo vacio, el
  calculo de la clave usa la formula generica (_L_ClaveAutorizada.clave + idespecial), pero el
  rotulo muestra el TipoCalculo de "001", que hoy es ESPECIAL. Si se quiere coherencia visual,
  habria que mostrar "GENERICA" en ese caso o cambiar el calculo. Pendiente de decision del usuario.
- Call sites revisados: los 22 usos en el proyecto pasan codigo por constructor. Los que pasan ""
  son FrmAsistencia.cs:252 y FrmCargarOrden.cs:3233 -> mostraran el tipo de 001.

### 18. Regla: sin SQL incrustado en C#. ObtenerTipoCalculo pasa a SP (2026-11-23)
- Regla fijada por el usuario: la capa C# no lleva SQL seteado; toda consulta va por Stored Procedure.
- SP creado: dbo.pGet_TipoCalculoClaveAutorizada
  Script: C:\Users\jreina\Desktop\Script\pGet_TipoCalculoClaveAutorizada.sql
  Firma: @CodigoTipo VARCHAR(3) -> SELECT TipoCalculo FROM dbo.TIPOSCLAVEAUTORIZADA WHERE CodigoTipo = @CodigoTipo
  Sin filas si el codigo no existe. Idempotente (DROP guard + GO + CREATE).
  Nombre elegido siguiendo la convencion de la misma clase (pGet_Usuarios_ClaveAutorizada).
- D_ClaveAutorizada.ObtenerTipoCalculo reescrito: ahora hace CommandType.StoredProcedure sobre
  pGet_TipoCalculoClaveAutorizada y ExecuteScalar. Se elimino el SELECT incrustado y el SqlDataAdapter.
  Se agrego try/catch SqlException -> devuelve null: el rotulo es informativo y si el SP no esta
  desplegado en una sucursal se oculta en lugar de bloquear la apertura del formulario.
- Pruebas en tempdb (tabla TIPOSCLAVEAUTORIZADA simulada):
  EXEC '001' -> ESPECIAL; EXEC '016' -> REVISAR; EXEC '999' -> sin filas. Instalacion repetida 2 veces
  con EXITCODE=0. tempdb limpio (0 objetos restantes).
- Compilacion: CapaDatos.csproj y CapaVisual_Login.csproj con /t:Compile -> EXITCODE=0. Sin errores.
- La app se conecta como 'interconexion', que es db_owner: no hace falta GRANT EXECUTE.
- PENDIENTE DE DESPLIEGUE: ejecutar el SP en cada base de sucursal ANTES de publicar el binario nuevo.
  Sin el SP, el rotulo simplemente no aparece (el catch devuelve null), no rompe el formulario.
- DEUDA TECNICA detectada en D_ClaveAutorizada.cs (SQL incrustado que viola la regla nueva):
  * linea 112 BuscarUsuario: SELECT USER_HASH FROM TB_USUARIO ...
  * linea 129 BuscarEmpleadosClave: SELECT CodigoEmpleado FROM TIPOSCLAVEAUTORIZADA ...
  * linea 169 BuscarTipoVentaClave: SELECT TipoCalculo FROM TIPOSCLAVEAUTORIZADA ...
  Pendiente de convertir a SP si el usuario lo autoriza.

