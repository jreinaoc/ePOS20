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
