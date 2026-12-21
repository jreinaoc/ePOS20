# PROGRESS - CaroniPOS / CapaVisual_Login

## Estado actual (04/11/2026)

### 1. Regla de negocio Promo 259 (Seguros Mercantil)
- Archivo: `CapaPresentacioCaroniPOS\FrmFactutaracion.cs` (rama `OrSer_Status == "004"`).
- Se agregÃ³ bloqueo: si la orden tiene promo 259, `Orser_Total_Mon > 300` y el abono cubre el saldo completo, NO se permite facturar.
- Mensaje: "No se puede emitir la factura de esta orden sin un abono previo".
- La venta directa (001) no se modificÃ³. El estado 005 (Abonada) sigue permitiendo facturar.
- COMPILADO OK.

### 2. Script SQL rutas TB_PARAMETRO
- Archivo: `C:\Users\jreina\Desktop\Script\Script_Reemplazo_Unidad_Rutas_TB_PARAMETRO.sql`
- Tabla real: `dbo.TB_PARAMETRO`. Reemplazo de `P:` por `C:` en 16 rutas. `InicioRutaLect` ya estaba en C:.
- Script idempotente con transacciÃ³n.

### 3. CorrecciÃ³n de compilaciÃ³n (CapaVisual_Login.csproj)
Errores resueltos en cadena:
1. DLLs faltantes copiadas a `bin\Debug`:
   - `BibliotecaAppEnvioEmail.dll`
   - `VmaxComVe.dll`
   - `DataGridViewNumericUpDownElements.dll`
   - `classUtilities.dll`
   - `EnvioPagoMovil.dll`
   - `DevComponents.DotNetBar2.dll`
2. MSB3103 en `Properties\Resources.resx`: recursos Bitmap referenciaban `.ico` invÃ¡lidos.
   - Se generaron placeholders PNG en `bin\Debug`: `Izquierda.png`, `Arriba.png`, `Derecha.png`, `Abajo.png`, `Codigo QR Claro.png`, `Cashea_QR.png`, `Logo_Cashea.png`, `Codigo QR.png`.
   - Se copiaron ICO vÃ¡lidos para `relojArena.ico` y `relojArena (1).ico`.
   - Se actualizaron las rutas en `Resources.resx`.
   - **Nota:** los PNG son placeholders (copias de `quorum_ok.png` / `quorum_search.png` / `quorum_consulta.png`). Reemplazar por los originales cuando estÃ©n disponibles.
3. CompilaciÃ³n final: **EXITCODE=0**, `ePOS.exe` regenerado (04/11/2026 11:44).

### Pendientes / Observaciones
- Warning `MSB3284` (type library 648a5603... no registrada) en `CapaLogica.csproj` â€” no bloquea.
- Warnings `rsOverlappingReportItems` en reportes RDLC â€” no bloquean.
- Los archivos `relojArena.ico`, `Cashea_QR.jpg`, `Logo_Cashea.png`, `Codigo QR.ico` originales no se encontraron en `C:\Desarrollo2022` ni `C:\ProyectosNet1`; se usaron placeholders.

### 4. DiseÃ±ador de formularios no carga ("form daÃ±ado")
- SÃ­ntoma: Visual Studio abre el formulario pero no muestra la vista de diseÃ±o; la Lista de Errores muestra excepciones.
- Causa detectada: el `HintPath` de `DevComponents.DotNetBar2.dll` en `CapaVisual_Login.csproj` apuntaba a `C:\Program Files (x86)\DotNetBar for Windows Forms\DevComponents.DotNetBar2.dll`, ruta que **no existe** en la mÃ¡quina.
- El build compilaba porque MSBuild encontraba el DLL en `bin\Debug`; el diseÃ±ador usa el `HintPath` y fallaba.
- CorrecciÃ³n: se cambiÃ³ el `HintPath` a `..\..\AppUtilitarios\Librerias\DevComponents.DotNetBar2.dll`.
- Recompilado: **EXITCODE=0**.
- **Pendiente:** recargar el proyecto/cerrar y abrir Visual Studio para que el diseÃ±ador tome la nueva ruta y verificar si carga. Si sigue fallando, se requiere el texto exacto del error de la Lista de Errores.

### 5. Promociones aplicadas a varias monturas/lentes de sol (solo venta directa)
- Archivo app: `CapaLogica\CargarOrdenes\L_Articulo.cs`.
- `EjecutarPromociones` (L2958): envia `Cod_DetVta` en `@PARAMETRO20` a los SPs de promocion (L3148-3154).
- `AplicarPromocionesEnGrid` (L3251):
  - Politica L3279-3291: el descuento a TODAS las lineas M/L aplica UNICAMENTE a venta directa (`glbTipoTrabajo == "001"`).
  - Contrato explicito: columna `DCTO_ML_TODAS_LINEAS` devuelta por el SP (L3296-3303).
  - Deduccion automatica: si no hay contrato y `PORCDCTO > 0`, se generaliza cuando `PRECIOMONT_DESC` coincide con aplicar el porcentaje a `PRECIOMONT` (tolerancia 0.02) â€” L3311-3324.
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
  2. Texto: "Tipo de cÃ¡lculo: <valor>" con el valor crudo de la columna.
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


### 19. Script Usuarios Auditores ePOS (2026-11-25)
- Requerimiento: SIS_23112026_24_FICHA Script_Usuarios_Auditores_ePOS.docx
- Script generado: C:\Users\jreina\Desktop\Script\Script_Usuarios_Auditores_ePOS.sql
- Usuarios: Patricia Rondon (06155, clave Auditoria*26) y Antonio Romero (07387, clave Caroni*2026), cargo AUDITOR, rol 008.
- Hash: SHA1 UTF-16LE -> base64 (HASHBYTES + XML base64). Verificado contra el algoritmo de la app.
- Estado en BD: 18 bases con TB_USUARIO. Patricia existe en 13 (UPDATE), falta en 5. Antonio no existe en ninguna.
- Pendiente: NO ejecutado. El usuario pidio solo el script.

### 20. Calendario de Adviento 2026 - Promos 281 a 288 (2026-11-30)
- Requerimiento: C:\Users\jreina\Downloads\Bases de la promo Navidad 2026.doc
- Script: C:\Users\jreina\Desktop\Script\Promo_CalendarioAdviento_2026_281_288.sql (988 lineas, 51.7 KB)
- 8 promos, una por dia: 281 (17/12 Rouge/Glam 50% pieza), 282 (18/12 Alfa/Metro 50% pieza),
  283 (19/12 Rodenstock 30% cristal), 284 (20/12 RLX 30% cristal), 285 (21/12 AR gratis),
  286 (22/12 lente de sol 30% pieza), 287 (23/12 cristales 50%), 288 (24/12 50 Horas 12:00-20:00).
- Un solo SP generico: CPOS_Promo_CalendarioAdviento_2026 con 10 parametros (@CODPROMO al final).
  El dispatcher pEvaluoPromociones tiene 8 ramas nuevas que le pasan '281'..'288'.
- Las listas de cristales van DENTRO del SP como variables NVARCHAR(MAX) (@C283, @C284, @C287),
  validadas con CHARINDEX. NO se crea tabla (pedido del usuario). Del Excel
  "Cristales - Modificados - Navidad.xlsx": 283=163 codigos, 284=276, 287=333 (distinct).
- 301/302: vigencia muerta (01/04/2026) igual que 279/280.
- Decisiones del usuario: 8 promos, marcas por lista del Excel, 288 replicada en SP propio,
  Outlet AR..NR completo, AR gratis con precio 0, 301/302 muertas.
- El Excel decia 10% para RLX/Rodenstock pero el documento pide 30%: se uso 30%.
- No ejecutado en ninguna BD (pedido explicito del usuario).
- Pendiente: decidir si la 280 (Navidad, 01/12-04/01) debe seguir apareciendo los dias 17-24
  junto a estas promos. La exclusividad "no doble descuento" la resuelve la app.

### 21. Promo 280 seguia vigente despues de su hora (2026-12-01)
- Sintoma: promo 280 con Prom_FECFIN = 2026-12-01 11:30 seguia apareciendo en ePOS a las 11:44.
- Causa: SP_CPOS_ObtenerPromoVigente filtraba con CAST(... AS DATE), descartando la hora:
    WHERE CAST(GETDATE() AS DATE) BETWEEN CAST(Prom_FECINI AS DATE) AND CAST(Prom_FECFIN AS DATE)
  Verificado en BD068JR: a las 11:43 el predicado viejo daba SI y el nuevo NO.
- Fix: comparar contra el DATETIME completo, con dos excepciones para no romper las promos
  cargadas "hasta el dia X":
    FECFIN 00:00 -> final de ese dia (23:59:59)   [+86399 s]
    FECFIN 23:59 -> final de ese dia (23:59:59)   [+59 s]
    resto        -> la hora exacta
- Script: C:\Users\jreina\Desktop\Script\SP_CPOS_ObtenerPromoVigente_RespetarHora.sql
  Recorre todas las bases BD% y hace ALTER del SP solo si existe. No toca datos.
- Validado: BD068JR 280 -> NO despues de 11:30; BD081EJ 280 (hasta 2027-01-04 23:59) -> SI.
- OJO: la lista de promociones se carga al abrir el panel; hay que refrescar/reabrir para ver el cambio.
- Dato aparte: en BD085JR la promo 280 tiene fechas de 2025-12-01 (ano equivocado).
- 2026-12-01 11:56: el fix esta aplicado en las 19 bases de sucursal (verificado con sys.sql_modules
  por base; BDEPOS no tiene el SP). La promo 280 dejo de devolverse a las 11:52:55 hora del servidor.
- ACLARACION del "aun la veo": el reloj del SQL Server va ~206 segundos ATRAS del PC (PC 11:56:59,
  SQL 11:53:34). La promo vencia a las 11:52 hora del SERVIDOR, o sea ~11:55:26 en el reloj del PC.
  No era un problema del SP. Recomendado sincronizar el reloj del servidor (w32time/NTP): ahora
  las promos dependen de la hora exacta y un desfase de minutos afecta a todas.

### 22. Promo 283: descuento residual al cambiar la montura (2026-12-02)
- Sintoma: cristal Rodenstock + montura en rango aplicaba 30%. Al quitar la montura y poner
  otra fuera de rango, el cristal conservaba el 30%.
- Causa: la promo solo se evalua en Dgv_Tap3_Articulo_RowsAdded (FrmCargarOrden 2757 -> 2883).
  RowsRemoved (2910) y el boton Eliminar (1999) no reevaluaban, y AplicarPromocionesEnGrid solo
  escribe precios con descuento: nunca restaura el de lista. Si el SP responde NO APLICA, el flujo
  ni entra a AplicarPromocionesEnGrid (L_Articulo 3166).
- Se descarto resolverlo solo por SP: el estado (precio descontado) vive en el grid y un SP
  "siempre APLICA con precios de lista" marcaria las lineas con CodPromo y alteraria ValidarAplica.
- Fix aplicado (CaroniPOS_Desarrollo):
  1. L_Articulo: nuevo RevertirPromocionesEnGrid(grid, codPromo). Recorre solo filas con CodPromo
     de la promo activa, restaura ART_PVP desde PrecioViejo (si > 0), recalcula Total y limpia
     TienePromo/CodPromo/PromoEvaluada.
  2. L_Articulo.EjecutarPromociones: llama a RevertirPromocionesEnGrid antes de invocar el SP.
  3. FrmCargarOrden.Dgv_Tap3_Articulo_RowsRemoved: si Codigo_Promocion no esta vacio, el grid tiene
     filas y el combo tiene valor, vuelve a llamar EjecutarPromociones (sin mostrar mensajes).
- Compilacion: CapaLogica.csproj y CapaVisual_Login.csproj /t:Compile -> EXITCODE=0.
- No se toco ningun SP ni tabla.
- PENDIENTE: AppUtilitarios tiene la misma estructura (L_Articulo 2983 / FrmPresupuesto 2335) y el
  mismo hueco; no se modifico.
- Pruebas sugeridas: 283 (cristal+montura en rango, quitar montura, agregar fuera de rango),
  281 (pieza), 288 (50 horas) y una venta con prima A000004.

### 23. Mismo fix de promo 283 en AppUtilitarios (2026-12-02)
- AppUtilitarios\CapaLogica\CargarOrdenes\L_Articulo.cs:
  * nuevo RevertirPromocionesEnGrid(grid, codPromo) (mismo codigo que en CaroniPOS).
  * EjecutarPromociones lo llama antes de invocar el SP.
- AppUtilitarios\CapaVisual_Login\FrmPresupuesto.cs:
  * Dgv_Tap3_Articulo_RowsRemoved ahora llama EvaluarPromocionActual(false) antes de
    ActualizarTotales. Ese metodo ya valida promo seleccionada, combo y filas, y con
    mostrarMensajes=false no muestra el mensaje al cajero.
- FrmCargarOrden de AppUtilitarios tiene la llamada a EjecutarPromociones comentada, no aplica
  promociones; no se toco.
- Verificado que AgregarFila pasa "precio" tambien en la posicion de PrecioViejo (Rows.Add linea 336),
  por lo que el revert restaura el precio de lista.
- Compilacion: AppUtilitarios CapaLogica.csproj y CapaVisual_Login.csproj (/t:Compile,
  /p:SolutionDir=C:\Desarrollo2022\AppUtilitarios\) -> EXITCODE=0.

### 24. Toma de Inventario: hoja "ConteoResumido" en el Excel exportado (2026-12-02)
- Requerimiento: en AppUtilitarios, Inventario - Toma de Inventario, boton Excel, agregar una hoja
  nueva "ConteoResumido" con SKU, Inventario Inicial, Cantidad Fisica y Diferencia, agrupando por
  articulo (un SKU aparece en varias ubicaciones).
- Archivo: AppUtilitarios\CapaVisual_Login\FrmTomaInventario.cs, metodo ExportarGridExcel (EPPlus 8.5.3).
- Reglas acordadas con el usuario:
  * Inventario Inicial = MAX de las filas del SKU (el valor se repite por ubicacion; no se suma).
  * Cantidad Fisica    = suma de todas las ubicaciones.
  * Diferencia         = Cantidad Fisica - Inventario Inicial.
  * Incluye todos los SKU del grid (tambien los que no se contaron).
  * Lleva fila TOTALES al final (suma de las 3 columnas).
  * Valores como texto, igual que la hoja Inventario.
  * El archivo queda abierto en la hoja "Inventario" (Workbook.View.ActiveTab = 0).
- Orden de la hoja nueva: SKU ascendente (OrdinalIgnoreCase).
- Nuevo helper LeerDecimalTomaInv(object) con el mismo parseo que usa la hoja Inventario.
- Ejemplo verificado con TomaInventario.xlsx: L072963 (4 filas, inicial 1, fisica 1 cada una)
  -> 1 / 4 / 3.
- Compilacion: AppUtilitarios CapaVisual_Login.csproj /t:Compile -> EXITCODE=0.

### 25. Toma de Inventario: columnas de comprobacion en "ConteoResumido" (2026-12-02)
- Requerimiento: el Excel se entrega a un usuario que puede editarlo; se necesita saber si un
  registro fue modificado y que se modifico.
- Implementado en AppUtilitarios\CapaVisual_Login\FrmTomaInventario.cs (ExportarGridExcel):
  * Columnas visibles: SKU | Inventario Inicial | Cantidad Fisica | Diferencia | Estado | Que cambio
  * Columnas ocultas G y H: "Orig. Inv. Inicial" y "Orig. Cant. Fisica" (valores al generar).
  * Diferencia pasa a formula: IFERROR(VALUE(C)-VALUE(B),"")
  * Estado: IF(AND(IFERROR(VALUE(B),-999999999)=IFERROR(VALUE(G),-999999999),
                   IFERROR(VALUE(C),-999999999)=IFERROR(VALUE(H),-999999999)),"Sin cambios","MODIFICADO")
    Se compara como numero para no marcar cambios falsos cuando escriben 4 en vez de "4".
  * Que cambio: concatena "Inicial <orig> -> <nuevo>" y "Fisica <orig> -> <nuevo>".
  * package.Workbook.Calculate() para dejar las formulas ya calculadas al guardar.
- Decisiones del usuario: todo el resumen editable, sin proteccion de hoja, Diferencia con formula,
  sin color de resaltado, control solo en ConteoResumido.
- Pendiente conocido: la fila TOTALES sigue siendo un snapshot (no se recalcula si editan).
- Compilacion: AppUtilitarios CapaVisual_Login.csproj /t:Compile -> EXITCODE=0.

### 26. ConteoResumido: rojo en MODIFICADO + columnas de control protegidas (2026-12-02)
- FrmTomaInventario.ExportarGridExcel:
  * Formato condicional en E2:E<ultima fila>: formula $E2="MODIFICADO" con fuente roja y negrita.
    Solo se pinta la celda Estado (no la fila), segun decision del usuario.
  * Proteccion de hoja con clave Caroni*2026.
  * Desbloqueadas solo las columnas A (SKU), B (Inventario Inicial) y C (Cantidad Fisica);
    D/E/F son formulas y G/H son el control oculto: quedan bloqueadas.
  * Las columnas G y H siguen ocultas. Con la hoja protegida y el formato de columnas
    deshabilitado, no se pueden desocultar.
- Se quitaron AllowSort/AllowAutoFilter/AllowSelectLockedCells porque en EPPlus 8.5.3 estan
  invertidos (AllowSort=true escribia sort="0"). Sin tocarlos, la hoja permite ordenar, filtrar
  y seleccionar celdas bloqueadas por defecto.
- Verificado generando un xlsx con la misma version de EPPlus:
    <sheetProtection sheet="1" password="e2a0" />
    <conditionalFormatting sqref="E2"><cfRule type="expression" dxfId="0" ...><formula>$E2="MODIFICADO"</formula>
    columnas 7 y 8 con hidden="1"
    cellXfs: style 1 locked, style 2 protection locked="0" (A-C)
- Compilacion: AppUtilitarios CapaVisual_Login.csproj /t:Compile -> EXITCODE=0.
- Ajuste 2026-12-02: las columnas de control (originales) se movieron de G/H a U/V y siguen
  ocultas. Las formulas de Estado y Que cambio ahora comparan contra U y V. Encabezados en
  negrita para A:F y U:V. Verificado en un xlsx generado con EPPlus:
    <col min="21" max="21" hidden="1"/>  y  <col min="22" max="22" hidden="1"/>
    E2/F2 con VALUE(U2) y VALUE(V2).
- Ajuste final 2026-12-02: se eliminaron las columnas E (Estado) y F (Que cambio) del ConteoResumido.
  La hoja entregada queda con A SKU, B Inventario Inicial, C Cantidad Fisica y D Diferencia (formula).
  El control sigue en U/V, ocultas y bloqueadas. Se quito el formato condicional (sin rojo visible),
  por decision del usuario. Compilacion CapaVisual_Login.csproj -> EXITCODE=0.
- Correccion 2026-12-02: el pedido era mover a U/V las columnas E/F (Estado y Que cambio), no los
  originales. Estado final del ConteoResumido:
    A SKU | B Inventario Inicial | C Cantidad Fisica | D Diferencia (formula)  -> visibles
    G Orig. Inv. Inicial | H Orig. Cant. Fisica                              -> ocultas, bloqueadas
    U Estado | V Que cambio                                                  -> ocultas, bloqueadas
  Las formulas de U/V comparan contra G/H. Formato condicional en U ($U2="MODIFICADO", rojo+negrita).
  Protegida con Caroni*2026; solo A/B/C editables.
  Verificado en xlsx generado con EPPlus: corchetes col 7,8,21,22 hidden; U2/V2 con VALUE(G2)/VALUE(H2).
  Compilacion CapaVisual_Login.csproj -> EXITCODE=0.
- Ajuste 2026-12-02: la comprobacion tambien toma en cuenta la Diferencia.
  Nueva columna oculta I "Orig. Diferencia" (valor de D al generar).
  U (Estado) compara B/G, C/H y D/I.
  V (Que cambio) incluye "Diferencia <orig> -> <nuevo>".
  Columnas ocultas: G, H, I, U, V. Compilacion CapaVisual_Login.csproj -> EXITCODE=0.
- Ajuste 2026-12-02: se quitaron las columnas de control de la hoja (F a J quedan vacias). Los valores
  originales ahora viven en una hoja oculta "Control" (SKU, Orig. Inv. Inicial, Orig. Cant. Fisica,
  Orig. Diferencia). U (Estado) y V (Que cambio) se calculan con VLOOKUP por SKU contra Control!$A:$D,
  asi siguen alineadas si ordenan o insertan filas.
  Se protegio la ESTRUCTURA del libro (LockStructure + Caroni*2026) para que no puedan desocultar Control.
  Verificado en xlsx: <workbookProtection lockStructure="1" workbookPassword="e2a0"/>,
  <sheet name="Control" ... state="hidden"/>, U2 con VLOOKUP(A2,Control!$A:$D,...).
  Compilacion CapaVisual_Login.csproj -> EXITCODE=0.
- Cambio 2026-12-04: la clave de proteccion del Excel de Toma de Inventario ya NO esta fija en el codigo.
  Se lee de TB_PARAMETRO con _D_Parametros.TB_PARAMETRO("ClaveProteccionExcelInventario") (D_Parametros.TB_PARAMETRO,
  CapaDatos.ObtenerParametro). Nuevo const PARAMETRO_CLAVE_EXCEL_INVENTARIO y helper
  ObtenerClaveProteccionExcelInventario() en FrmTomaInventario.cs; se usa en resumen.Protection.SetPassword y en
  package.Workbook.Protection.SetPassword (antes "Caroni*2026" hardcodeado).
  Si el parametro no existe o esta vacio: no se genera el archivo y se avisa al usuario (no se entrega sin proteccion).
  Script entregado SIN EJECUTAR: C:\Users\jreina\Desktop\Script\Parametro_ClaveProteccionExcelInventario.sql
  (idempotente, SQL 2008 R2, inserta/actualiza el parametro con valor Caroni*2026; correr en cada base que use la app).
  Compilacion CapaVisual_Login.csproj -> EXITCODE=0 (solo warnings preexistentes CS0168/CS0169/CS0219/CS0414).
- Correccion 2026-12-04: TB_PARAMETRO.Parametro es nvarchar(15) (ver CreaConstraintsYPk.sql), asi que el nombre
  "ClaveProteccionExcelInventario" (31) no cabia. Nombre definitivo: "ClaveExcelInven" (15 exactos).
  Const PARAMETRO_CLAVE_EXCEL_INVENTARIO = "ClaveExcelInven". Script renombrado a
  C:\Users\jreina\Desktop\Script\Parametro_ClaveExcelInven.sql (se borro el anterior con el nombre largo).
  Valor del parametro: Caroni*2026 (Valor es nvarchar(200), sobra espacio). Script sin ejecutar.
  Compilacion CapaVisual_Login.csproj -> EXITCODE=0. Ya no queda "Caroni*2026" hardcodeado en el C#.
- Cambio 2026-12-07: "InsertarAsistenciaManual" ya no es un INSERT embebido en C#. Se movio a SP.
  Script: C:\Desarrollo2022\CaroniPOS_Desarrollo\Scripts\SP_CPOS_InsertarAsistenciaManual.sql
  (copia para despliegue en C:\Users\jreina\Desktop\Script\, identica). Sin ejecutar en las bases reales.
  Parametros: @CodUsr, @Sucursal, @Carnet, @Fecha, @AsisDia, @HoraEntrada, @UserCrea,
  @FecCrea smalldatetime = NULL (si no llega usa GETDATE()), @Filas int OUTPUT (@@ROWCOUNT).
  D_CierreCaja.InsertarAsistenciaManual ahora es CommandType.StoredProcedure y lee @Filas
  (con SET NOCOUNT ON, ExecuteNonQuery devuelve -1, por eso el OUTPUT).
  Los params de texto se declararon VARCHAR(50) a proposito: al ancho exacto la truncarian en silencio
  al enlazar; el SP valida largos al inicio con RAISERROR (mismo resultado que el error 8152 de antes).
  Probado en tempdb de .\SQLEXPRESS con stub de TB_ASISTENCIA: inserta 1 fila, PK duplicada falla,
  largo excedido rechaza sin insertar, @FecCrea opcional toma GETDATE(). Objetos de prueba eliminados.
  Compilacion CapaDatos.csproj y CapaLogica.csproj -> EXITCODE=0.
- Correccion 2026-12-07 (asistencia): COD_USR ya no se toma del usuario logueado en la caja.
  En SP_CPOS_InsertarAsistenciaManual el COD_USR se resuelve con
    SELECT COD_USR FROM TB_USUARIO WHERE COD_EMPLEADO = @Carnet
  porque @CodUsr que envia la app es el de la sesion (cajero), no el del empleado que marca.
  Si el carnet no tiene fila en TB_USUARIO: RAISERROR y no inserta. Carnet vacio: RAISERROR.
  USER_Crea sigue siendo el usuario de la sesion (ISNULL(@UserCrea, @CodUsr)).
  Probado en tempdb de .\SQLEXPRESS con stubs de TB_ASISTENCIA y TB_USUARIO:
    sesion 00009 + carnet 00001 -> COD_USR 00001, USER_Crea 00009;
    carnet sin usuario -> falla sin insertar; carnet vacio -> falla; duplicado -> PK; sin @UserCrea -> toma @CodUsr.
  EFECTO COLATERAL CORREGIDO: ActualizarHoraAsistencia (2da/3ra/4ta marcacion) filtraba
    "AND COD_USR = @CodUsr" con el usuario de la sesion; con el insert ya corregido esas
    marcaciones habrian fallado siempre. Se quito el filtro y el parametro codUsr en
    D_CierreCaja / L_CierreCaja / FrmAsistencia (el marcaje se identifica por sucursal + carnet + fecha).
    Verificado en tempdb: el UPDATE ahora alcanza tambien filas historicas con COD_USR equivocado.
  Compilacion CapaDatos, CapaLogica y CapaVisual_Login (CapaPresentacioCaroniPOS) -> EXITCODE=0.
- Ajuste 2026-12-07 (asistencia): validacion de carnet ambiguo en SP_CPOS_InsertarAsistenciaManual.
  Se cuenta TB_USUARIO por COD_EMPLEADO: 0 -> RAISERROR "no existe usuario"; >1 -> RAISERROR
  "hay N usuarios ... revise el indice IX_TB_USUARIO" y no inserta. Ya no se elige uno al azar.
  Se agrego al final del script un bloque de diagnostico (solo lectura) que lista los COD_EMPLEADO
  con mas de un usuario en TB_USUARIO, para revisar antes de desplegar.
  Probado en tempdb con 2 usuarios para el mismo carnet: rechaza y no inserta. Resto de casos sigue OK.
  Script copiado a Desktop\Script (hash identico). Compilaciones ya verificadas: EXITCODE=0.

### 27. Promo 289 - "50 Horas Caroni III" (2026-12-16)
- Requerimiento: misma promo que la 275 (50 Horas Caroni), activa del 30/12/2026 al 06/01/2027.
- Decisiones confirmadas con el usuario:
  1. SP nuevo CPOS_Promo_50HorasCaroni_III con la logica de la 275 (A1 35%, G-R 25%,
     S-12 20% con veto Cartier/Montblanc, Outlet 50%), para no acoplar la 289 a la 275/279.
  2. Excluida en 301/302 (Saga) con vigencia muerta 01/04/2026, igual que 275/279/280.
  3. Vigencia de dia completo.
  4. Descripcion: "50 Horas Caroni III".
  5. Convive con la 280 (Navidad, hasta 04/01/2027): ambas salen en SP_CPOS_ObtenerPromoVigente
     y el cajero elige en Dgv_Pnl3_Promociones.
  6. Parametros iguales a la 275: DESCUENTO = 0, AceptaFinanciamiento 0, min 1 / max 2 ordenes.
- Script: C:\Users\jreina\Desktop\Script\Promo_289_50HorasCaroni_2026.sql (SIN EJECUTAR).
  Contenido: TB_PROMOCIONES '289' + SP _III (DROP/CREATE) + pEvaluoPromociones recreado desde
  la version 281-288 con la rama nueva + verificaciones. No toca 275/279/280 ni sus SP.
- OJO smalldatetime: Prom_FECFIN se guardo como '2027-01-06 23:59:00' y NO '23:59:59'.
  23:59:59 se redondea a 00:00 del dia siguiente y la regla "00:00 = fin de ese dia" de
  SP_CPOS_ObtenerPromoVigente dejaria la promo hasta el 07/01. Con 23:59:00 el SP la extiende
  a 2027-01-06 23:59:59. (La 275, 279 y 280 tienen ese desfase de un dia: se cargaron con 23:59:59.)
- El SP _III devuelve CODPROM = '289' (no '275'): la app guarda ese valor en la celda CodPromo
  (L_Articulo.AplicarPromocionesEnGrid), por eso una copia literal habria marcado la linea como 275.
- Pruebas en tempdb (.\SQLEXPRESS, stubs de TB_PROMOCIONES/TB_PARAMETRO/TB_CAJA/TB_TASA/TB_ARTICULO):
  4 corridas OK (001, idempotencia, 301 y vuelta a 001); vigencia real 30/12 00:00 -> 06/01 23:59:00
  (fin efectivo 06/01 23:59:59); 301/302 -> 01/04/2026; dispatcher 289 con montura A1 devuelve
  APLICA, CODPROM 289, 100 -> 65 y cristal 50 -> 32.50; rama 288 conservada. tempdb limpio.

### 28. Promo 290 - "Promo Enero 2027" (2026-12-16)
- Requerimiento: un solo SP que junte la mecanica de las promos de octubre 268 (10%),
  269 (15%) y 270 (20%), pero con el descuento por TRAMO DE RANGO del documento
  "Bases Promo - Oct 2026.doc": A1-J 25%, K..12 20%, Outlet DR..NR 36%.
- Se leyeron (solo lectura) las definiciones de CPOS_Promo_Dcto10/15/20_Total desde
  vcaronibd1\\vcaronibd1 / BD085JR con el usuario interconexion. Los tres SP son identicos
  salvo el porcentaje y NO filtran por rango; la tabla 268/269/270 esta con DESCUENTO = 0,
  fin 0, min 1 / max 2. No se modifico nada en esa base.
- Decisiones confirmadas:
  1. Porcentajes del documento (25/20/36), no los 10/15/20.
  2. Venta 001 = solo la pieza (como octubre).
  3. Se mantiene el tramo de lentes de contacto; el % sale del rango de la propia LC.
  4. Cartier (CR) y Montblanc (MB) vetados en toda la promo.
  5. Rangos no listados: NO APLICA.
  6. Excluida en 301/302; sin montura/cristal propia; sin doble descuento (PorctDescuento = 0).
  7. Params igual a octubre: DESCUENTO = 0, financiamiento 0, min 1 / max 2.
- Diferencia deliberada con octubre: en venta 001 se devuelve PORC_SERVICIO_DESC = 0.
  Los SP de octubre devolvian el % incluso en 001, y la app usa ese campo para descontar
  servicios (L_Articulo ~3641). Con 0 el AR/servicio se cobra full, como se pidio.
- Script: C:\Users\jreina\Desktop\Script\Promo_290_Enero_2027.sql (SIN EJECUTAR).
  Contenido: TB_PROMOCIONES '290' + SP CPOS_Promo_Enero_2027 + pEvaluoPromociones recreado
  desde la version del script 289 (281-288 + 289) + rama 290 + verificaciones.
  Vigencia real 07/01/2027 00:00 -> 30/01/2027 23:59:00 (efectiva 23:59:59; smalldatetime).
  No toca 268/269/270 ni sus SP.
- Pruebas en tempdb (stubs TB_PROMOCIONES/TB_PARAMETRO/TB_ARTICULO):
  A1 002 -> 25% (100->75, cristal 50->37.50, servicio 20->15); A1 001 -> solo pieza y
  PORC_SERVICIO 0; K -> 20%; DR -> 36%; LC rango K -> 20% (TOTLC 80); LC rango DR -> 36%
  (TOTLC 64); CR, rango X9, montura propia y articulo con PorctDescuento=10 -> NO APLICA;
  dispatcher '290' delega; rama 289 conservada; 301 -> 01/04/2026. tempdb limpio.

### 29. Blindaje contra doble facturacion (orden con 2 facturas 'A') - 2026-12-21
- Bug reportado: orden 0002446 (BD159JR, 15/12/2026) con las facturas 0002206 y 0002207,
  ambas 'A' y sin anular. Causa: la validacion de "ya facturada" (btnIngresar_Click, linea 287)
  usa TB_CAORDSER en memoria; si CargarDatosOrden falla tras facturar, el estado queda viejo
  (004/005), el boton no se bloquea y se puede facturar otra vez. SP_CPOS_GET_TbFactura no
  validaba duplicados. Reproducido con sp_rename de SP_CPOS_Datos_de_la_Orden (sus dos catch
  no relanzan: el fallo de recarga es silencioso).
- Fase 1 (C#, FrmFactutaracion.cs):
  * btnProcesar1_Click: al inicio consulta ObtieneStatusOrden (SP_CPOS_Status_Orden, directo a
    la base, sin confiar en la entidad) y aborta con "La orden ya fue facturada" si es 002.
  * ImprimirFacturaFiscal: nueva bandera _facturaDuplicadaAbortada; si GetFactura devuelve
    'YA_FACTURADA' no postea (PostFactManual), no audita 071 y el finally no inserta la 'I'.
  * ProcesarPagos: con 'YA_FACTURADA' revierte la transaccion siempre (aunque ReversoAuto=0)
    y muestra el mensaje al cajero.
- Fase 2 (SP): C:\Users\jreina\Desktop\Script\SP_CPOS_GET_TbFactura_Blindaje.sql
  (copia en Scripts\). Antes de begin tran, si @Fact_Status='A' y ya existe una factura
  vigente (Anulado=0, Fact_Status='A', Nota=0) para Cod_Sucursal+NumOrdServ+Revision='0',
  devuelve 'YA_FACTURADA' sin insertar. Las 'I' y las anuladas no se bloquean.
  Base tomada de la definicion real en BD159JR.
- Pruebas en tempdb (stubs TB_FACTURAS/TB_CAORDSER/TEMP_ABONO/TB_IMPDES/TB_CTEPPAL):
  1) primera 'A' -> SATISFACTORIO, inserta y pone 002; 2) segunda 'A' -> YA_FACTURADA y no
  inserta; 3) factura anulada + orden 005 -> permite refacturar; 4) 'I' con 'A' vigente ->
  permitida. tempdb limpio.
- Compilacion: CapaDatos, CapaLogica y CapaVisual_Login (CapaPresentacioCaroniPOS) -> EXITCODE=0.
- PENDIENTE: ejecutar el SP en cada base ANTES de publicar el binario. Fase 3 opcional (indice
  unico filtrado) queda para despues de anular una de las facturas de la 0002446.

### 30. Fase 3: indice filtrado descartado, se usa trigger (2026-12-21)
- Se preparo y probo el indice unico filtrado UX_TB_FACTURAS_ORDEN_ACTIVA
  (Anulado=0 AND Fact_Status='A' AND Nota=0): bloquea el duplicado, permite 'I' y anuladas.
  PERO se descarto: los indices filtrados exigen QUOTED_IDENTIFIER ON tambien en el DML, y los
  SP capturan los SET al crearse. En BD159JR hay ~50 modulos que referencian TB_FACTURAS con
  QUOTED_IDENTIFIER OFF, entre ellos SP_CALCULAMONTOSFACTURA (UPDATE TB_FACTURAS), que se
  ejecuta despues de cada factura via PostFactManual. Con el indice, ese UPDATE fallaria siempre
  con Msg 1934 y se romperia la facturacion (probado en tempdb: SP creado con QI OFF + indice
  filtrado -> 1934 aunque el llamador tenga QI ON).
- Alternativa entregada: C:\Users\jreina\Desktop\Script\Fase3_Trigger_Factura_Unica.sql
  (copia en Scripts\). Trigger AFTER INSERT, UPDATE en TB_FACTURAS: si la fila queda 'A' + no
  anulada + no nota y hay mas de una para Cod_Sucursal+NumOrdServ+Revision, lanza error y
  ROLLBACK. No exige SET especiales, permite 'I', anuladas y notas. Incluye indice de apoyo
  no unico IX_TB_FACTURAS_ORDEN (Cod_Sucursal, NumOrdServ, Revision).
- Pruebas en tempdb (stub TB_FACTURAS): primera 'A' OK; segunda 'A' bloqueada con mensaje;
  anular + refacturar OK; 'I' OK; UPDATE sin duplicar OK; duplicado desde SP con QI OFF
  bloqueado sin Msg 1934. tempdb limpio.
- OJO: instalar el trigger NO corrige el duplicado existente (0002446 con 0002206 y 0002207).
  Anular una por el proceso fiscal. El trigger permite esa anulacion (Anulado=1 no entra en la
  validacion). Si se actualiza una de esas dos filas antes de anular, el trigger fallara por
  el duplicado preexistente.
- Estado: fases 1 y 2 (C# + SP_CPOS_GET_TbFactura_Blindaje) y fase 3 (trigger) entregadas sin
  ejecutar ni desplegar.

### 31. Fase 3 via SP (sin trigger ni indice) - 2026-12-21
- Se descarto el trigger (a pedido del usuario) y el indice filtrado (inviable por los ~50 modulos
  con QUOTED_IDENTIFIER OFF que escriben en TB_FACTURAS, ver seccion 30).
- Se identifico que SOLO 3 SP insertan en TB_FACTURAS ademas de SP_CPOS_GET_TbFactura:
    SP_AGREGAFACTFISCAL, SP_Agregar_Actualizar_factura, pAgregaFacturaFiscalRD (RD).
  Ninguno tiene referencias desde el codigo de la app (solo SP_CPOS_GET_TbFactura, ya blindado).
- Nuevo SP: C:\Users\jreina\Desktop\Script\SP_CPOS_OrdenTieneFacturaVigente.sql
  (copia en Scripts\). Devuelve 1/0 si la orden tiene una factura vigente
  (Fact_Status='A', Anulado=0, ISNULL(Nota,0)=0) para Cod_Sucursal+NumOrdServ+Revision.
- C#:
  * D_DetalleOrden.TieneFacturaVigente(...) consume el SP; si no esta desplegado o falla,
    devuelve false (degradacion segura).
  * btnProcesar1_Click valida status 002 || TieneFacturaVigente(...) antes de procesar.
    Cubre el caso de estado inconsistente (005 con factura existente).
- Pruebas en tempdb (stub TB_FACTURAS): A vigente -> 1; A anulada -> 0; I -> 0; nota -> 0;
  sin factura -> 0; orden inexistente -> 0. tempdb limpio.
- Compilacion: CapaDatos, CapaLogica y CapaVisual_Login -> EXITCODE=0.
- Queda opcional blindar los 3 SP legados que insertan (no usados por la app) con el mismo
  chequeo, si se quiere cobertura total a nivel base.

### 32. Script unico de blindaje (fase 2 + fase 3) - 2026-12-21
- Se consolidaron los dos SP en un solo archivo: C:\Users\jreina\Desktop\Script\Blindaje_Facturacion_SP.sql
  (copia en Scripts\). Contiene SP_CPOS_GET_TbFactura (con candado YA_FACTURADA) y
  SP_CPOS_OrdenTieneFacturaVigente (1/0).
- Se eliminaron los scripts individuales SP_CPOS_GET_TbFactura_Blindaje.sql y
  SP_CPOS_OrdenTieneFacturaVigente.sql (Desktop y Scripts) para no ejecutar una version vieja.
- Prueba end-to-end en tempdb (stubs TB_FACTURAS/TB_CAORDSER/TEMP_ABONO/TB_IMPDES/TB_CTEPPAL):
  ambos objetos creados; validacion 0 antes / 1 despues; primera 'A' inserta y pone 002;
  segunda 'A' devuelve YA_FACTURADA sin insertar. tempdb limpio. EXITCODE=0.
- Incluye bloque de verificacion final (lista los dos objetos).

### 33. Garantia extendida portada a la rama 20 (Version_1.0.2.0) - 2026-12-21
- Se renombro la rama del blindaje de Version_1.0.1.10 a Version_1.0.2.0 (la "20").
- Se porto el arreglo de garantia de la Version_1.0.1.9 (commit d467184b) para que la
  proxima version no vuelva a mostrar el bug al agregar un estuche:
  * L_Articulo.RecalcularGarantiaConPrecioLista(grid): base = PrecioViejo x cantidad de los
    cristales (C%) + filas con ArtPadre (servicios/AR); aplica PorcPrimaPGE y actualiza
    ART_PVP/Total/PrecioViejo de la linea A000004. No hace nada si no hay garantia.
  * Llamada en FrmCargarOrden.Dgv_Tap3_Articulo_RowsAdded y _RowsRemoved, despues de
    EjecutarPromociones y antes de ActualizarTotales.
- El port se hizo por checkout directo de los dos archivos desde d467184b: el diff contra la
  rama 20 era solo de adicion (83 lineas, 0 borradas), asi que no se toco nada del blindaje
  ni del App.config/Cashea.
- Contenido de la rama 20: blindaje de facturacion (fases 1-3 + script unico) + ajustes de
  App.config BD159JR y Cashea /v2/health + arreglo de garantia.
- Pendiente: subir AssemblyInfo a 1.0.2.0 al momento de liberar (hoy sigue en 1.0.1.9).
