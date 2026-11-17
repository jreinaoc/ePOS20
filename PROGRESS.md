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
