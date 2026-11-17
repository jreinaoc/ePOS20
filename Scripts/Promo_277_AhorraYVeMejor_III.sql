/* ============================================================================
   PROMOCION 277 - "AHORRA Y VE MEJOR III"
   Vigencia: 05/12/2026 al 15/01/2027

   Reglas de negocio:
     - 20% de descuento sobre la compra total para rangos:
       AS, BS, CS, DS, ES, FS
     - 15% de descuento sobre la compra total para rangos:
       GS, HS, IS, JS, KS, LS, MS, NS, OS, PS, QS, RS
     - El descuento NO se muestra como linea de descuento en la factura:
       se aplica cambiando el precio unitario (ART_PVP) de cada linea.
     - No aplica doble descuento:
         * Otra promocion: el POS solo permite una promocion por orden.
         * Cliente afiliado: el POS deshabilita el boton al elegir promocion.
         * Descuento global / por articulo: el POS deshabilita el boton al
           elegir promocion y el SP rechaza la promo si la montura, el cristal
           o el AR ya traen PorctDescuento > 0.
     - No aplica con montura propia ni cristal propio.
     - No aplica para montura sola: se exige que exista cristal.

   Alcance del descuento:
     - Montura / lente de sol, cristal, otros servicios y articulos "otros":
       reciben el 20% / 15% (mismo criterio que 254/266).
     - Servicio AR: recibe el 20% / 15% (mismo criterio que la promo 276).
     - Lentes de contacto (LC): NO reciben descuento (la promocion no devuelve
       TOTLC, igual que 254/266/276).
     - Prima A000004: excluida (segundo result set), igual que 254/266/276.

   Implementacion:
     1) SP dbo.CPOS_AhorrayVeMejor_III
     2) Rama '277' en dbo.pEvaluoPromociones (parche dinamico)
     3) Registro en dbo.TB_PROMOCIONES

   El script es idempotente: se puede ejecutar mas de una vez.
   SQL Server 2008 R2 compatible (no usa CREATE OR ALTER ni THROW).
   ============================================================================ */

SET NOCOUNT ON;
GO

/* ----------------------------------------------------------------------------
   1) SP DE LA PROMOCION
   ---------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.CPOS_AhorrayVeMejor_III', 'P') IS NULL
BEGIN
    EXEC('CREATE PROCEDURE dbo.CPOS_AhorrayVeMejor_III AS BEGIN SET NOCOUNT ON; END');
END
GO

ALTER PROCEDURE [dbo].[CPOS_AhorrayVeMejor_III]
      @MONTURA       AS VARCHAR(7)
    , @CRISTAL       AS VARCHAR(7)
    , @LC            AS VARCHAR(7)
    , @MONTURAPROPIA AS BIT
    , @CRISTALPROPIO AS BIT
    , @SERVICIO      AS VARCHAR(7)
    , @SERVAR        AS BIT
    , @TIPOVENTA     AS VARCHAR(3)   -- '001' Venta Directa / '002' Convencional
    , @TipoExamen    AS VARCHAR(13)
AS
BEGIN
    SET NOCOUNT ON;

    /* Precios originales */
    DECLARE @PRECIOMONT NUMERIC(18,2)
    DECLARE @PRECIOCRT  NUMERIC(18,2)
    DECLARE @PRECIOSERV NUMERIC(18,2)

    /* Precios con descuento */
    DECLARE @PRECIOMONT_DESC NUMERIC(18,2)
    DECLARE @PRECIOCRT_DESC  NUMERIC(18,2)
    DECLARE @PRECIOSERV_DESC NUMERIC(18,2)

    /* Datos de control */
    DECLARE @LETRAMLS  VARCHAR(3)
    DECLARE @PORCDCTO  INT = 0
    DECLARE @RESULTADO VARCHAR(15) = 'NO APLICA'
    DECLARE @DESCMONT  NUMERIC(18,4) = 0
    DECLARE @DESCCRT   NUMERIC(18,4) = 0
    DECLARE @DESCSERV  NUMERIC(18,4) = 0

    /* ------------------------------------------------------------------
       Datos de la montura / lente de sol
       ------------------------------------------------------------------ */
    SELECT @LETRAMLS = CodRango,
           @PRECIOMONT = ART_PVP,
           @DESCMONT = ISNULL(PorctDescuento, 0)
    FROM dbo.TB_ARTICULO
    WHERE CodArticulo = @MONTURA

    /* Precio y descuento del cristal */
    SELECT @PRECIOCRT = ART_PVP,
           @DESCCRT = ISNULL(PorctDescuento, 0)
    FROM dbo.TB_ARTICULO
    WHERE CodArticulo = @CRISTAL

    /* Precio y descuento del servicio (AR u otro) */
    SELECT @PRECIOSERV = ART_PVP,
           @DESCSERV = ISNULL(PorctDescuento, 0)
    FROM dbo.TB_ARTICULO
    WHERE CodArticulo = @SERVICIO

    /* Inicialmente no hay descuento */
    SET @PRECIOMONT_DESC = @PRECIOMONT
    SET @PRECIOCRT_DESC  = @PRECIOCRT
    SET @PRECIOSERV_DESC = @PRECIOSERV

    /* ------------------------------------------------------------------
       Reglas generales:
         - Solo venta convencional (002) o venta directa (001).
         - Sin montura propia ni cristal propio.
         - Debe existir cristal (no aplica montura sola).
         - Sin descuento por articulo (evita doble descuento).
       ------------------------------------------------------------------ */
    IF ( (@TipoExamen = 'CONVENCIONAL' AND @TIPOVENTA = '002')
         OR (@TipoExamen = 'DIRECTA'      AND @TIPOVENTA = '001') )
       AND ISNULL(@MONTURAPROPIA, 0) = 0
       AND ISNULL(@CRISTALPROPIO, 0) = 0
       AND ISNULL(@CRISTAL, '') <> ''
       AND ISNULL(@DESCMONT, 0) = 0
       AND ISNULL(@DESCCRT, 0) = 0
       AND ISNULL(@DESCSERV, 0) = 0
    BEGIN
        /* Rango 20% */
        IF (@LETRAMLS IN ('AS','BS','CS','DS','ES','FS'))
        BEGIN
            SET @PORCDCTO = 20
        END
        /* Rango 15% */
        ELSE IF (@LETRAMLS IN ('GS','HS','IS','JS','KS','LS','MS','NS','OS','PS','QS','RS'))
        BEGIN
            SET @PORCDCTO = 15
        END

        IF (@PORCDCTO > 0)
        BEGIN
            SET @RESULTADO = 'APLICA'

            SET @PRECIOMONT_DESC = @PRECIOMONT - ((@PRECIOMONT * @PORCDCTO) / 100)
            SET @PRECIOCRT_DESC  = @PRECIOCRT  - ((@PRECIOCRT  * @PORCDCTO) / 100)
            SET @PRECIOSERV_DESC = @PRECIOSERV - ((@PRECIOSERV * @PORCDCTO) / 100)
        END
    END

    /* ------------------------------------------------------------------
       Resultado para el POS
         PRECIOMONT_DESC      precio final de la montura
         PRECIOCRT_DESC       precio final del cristal
         PRECIOAR_DESC        precio final del AR
         PORC_SERVICIO_DESC   % para servicios distintos del AR
         PORCDCTO             % para articulos "otros"
         DCTO_ML_TODAS_LINEAS en venta directa el POS aplica el descuento
                              a todas las lineas M/L, cada una con su rango.
       ------------------------------------------------------------------ */
    IF @RESULTADO = 'APLICA'
    BEGIN
        SELECT
            @RESULTADO       AS RESULTADO,
            '277'            AS CODPROM,
            @LETRAMLS        AS LETRAMLS,
            @PRECIOMONT      AS PRECIOMONT,
            @PRECIOMONT_DESC AS PRECIOMONT_DESC,
            @PRECIOCRT       AS PRECIOCRT,
            @PRECIOCRT_DESC  AS PRECIOCRT_DESC,
            @PRECIOSERV      AS PRECIOSERV,
            @PRECIOSERV_DESC AS PRECIOSERV_DESC,
            @PRECIOSERV_DESC AS PRECIOAR_DESC,
            @PORCDCTO        AS PORCDCTO,
            @PORCDCTO        AS PORC_SERVICIO_DESC,
            1                AS DCTO_ML_TODAS_LINEAS

        /* La prima A000004 no recibe el descuento porcentual */
        SELECT 'A000004' AS CodArticulo
    END
    ELSE
    BEGIN
        SELECT @RESULTADO AS RESULTADO,
               '277'      AS CODPROM,
               @LETRAMLS  AS LETRAMLS
    END
END
GO

/* ----------------------------------------------------------------------------
   2) RAMA '277' EN EL DISPATCHER pEvaluoPromociones
   Se inserta de forma dinamica para conservar las ramas que ya existan en
   cada base de datos (no se reemplaza el procedimiento completo).
   ---------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.pEvaluoPromociones', 'P') IS NULL
BEGIN
    RAISERROR('No existe dbo.pEvaluoPromociones. Ejecute este script sobre la base correcta.', 16, 1)
    RETURN
END
GO

DECLARE @def    NVARCHAR(MAX)
DECLARE @defUp  NVARCHAR(MAX)
DECLARE @branch NVARCHAR(MAX)
DECLARE @pos    INT
DECLARE @start  INT
DECLARE @procEnd INT
DECLARE @err    NVARCHAR(2048)

SET @def = OBJECT_DEFINITION(OBJECT_ID('dbo.pEvaluoPromociones'))

IF @def IS NULL
BEGIN
    RAISERROR('No se pudo leer la definicion de dbo.pEvaluoPromociones (permisos VIEW DEFINITION).', 16, 1)
    RETURN
END

IF @def NOT LIKE '%@CODPROMO = ''277''%'
BEGIN
    SET @branch = N'
      IF @CODPROMO = ''277''
    BEGIN
       SET @PARAMETRO04_BIT = CONVERT(BIT, @PARAMETRO04);
       SET @PARAMETRO05_BIT = CONVERT(BIT, @PARAMETRO05);
       SET @PARAMETRO07_BIT = CONVERT(BIT, @PARAMETRO07);
       EXEC CPOS_AhorrayVeMejor_III @PARAMETRO01, @PARAMETRO02, @PARAMETRO03,@PARAMETRO04_BIT,@PARAMETRO05_BIT,@PARAMETRO06,@PARAMETRO07_BIT,@PARAMETRO08,@PARAMETRO09
    END
'

    /* Ancla preferida: bloque CASADA que ya existe en el dispatcher.
       Se inserta justo antes de esa linea. */
    SET @pos = CHARINDEX('@CODPROMO = ''232''', @def)

    IF @pos > 0
    BEGIN
        /* Retroceder hasta el inicio de la linea del IF */
        WHILE @pos > 1 AND SUBSTRING(@def, @pos - 1, 1) NOT IN (CHAR(10), CHAR(13))
            SET @pos = @pos - 1

        SET @def = STUFF(@def, @pos, 0, @branch)
    END
    ELSE
    BEGIN
        /* Respaldo: insertar despues de los DECLARE de parametros BIT.
           Es seguro porque las variables ya estan declaradas y cada rama
           del dispatcher evalua su propio @CODPROMO. */
        SET @pos = CHARINDEX('PARAMETRO07_BIT', @def)

        IF @pos = 0
        BEGIN
            RAISERROR('No se encontro un punto de insercion seguro en pEvaluoPromociones. No se modifica el procedimiento.', 16, 1)
            RETURN
        END

        SET @pos = CHARINDEX(CHAR(10), @def, @pos)

        IF @pos = 0
        BEGIN
            RAISERROR('No se pudo ubicar el fin de linea de los DECLARE en pEvaluoPromociones. No se modifica el procedimiento.', 16, 1)
            RETURN
        END

        SET @def = STUFF(@def, @pos + 1, 0, @branch)
    END

    /* Convertir CREATE PROCEDURE en ALTER PROCEDURE y descartar texto previo.
       Se busca sobre UPPER() para no depender de mayusculas/minusculas y se
       toleran espacios multiples entre CREATE y PROCEDURE. */
    SET @defUp   = UPPER(@def)
    SET @start   = CHARINDEX('CREATE', @defUp)
    SET @procEnd = CHARINDEX('PROCEDURE', @defUp, @start + 1)

    IF @start = 0 OR @procEnd = 0
    BEGIN
        RAISERROR('No se encontro CREATE PROCEDURE en la definicion de pEvaluoPromociones.', 16, 1)
        RETURN
    END

    SET @def = STUFF(@def, @start, (@procEnd - @start) + LEN('PROCEDURE'), 'ALTER PROCEDURE')
    SET @def = SUBSTRING(@def, @start, LEN(@def))

    BEGIN TRY
        EXEC (@def)
        PRINT 'Rama 277 agregada a pEvaluoPromociones.'
    END TRY
    BEGIN CATCH
        SET @err = ERROR_MESSAGE()
        RAISERROR(@err, 16, 1)
        RETURN
    END CATCH
END
ELSE
BEGIN
    PRINT 'La rama 277 ya existe en pEvaluoPromociones. No se modifica.'
END
GO

/* ----------------------------------------------------------------------------
   3) REGISTRO EN TB_PROMOCIONES
   Todo en un solo batch: si falla un guard, no se inserta ni actualiza nada.
   ---------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.CPOS_AhorrayVeMejor_III', 'P') IS NULL
   OR OBJECT_DEFINITION(OBJECT_ID('dbo.pEvaluoPromociones')) IS NULL
   OR OBJECT_DEFINITION(OBJECT_ID('dbo.pEvaluoPromociones')) NOT LIKE '%@CODPROMO = ''277''%'
BEGIN
    RAISERROR('No se registra la promocion 277: falta el SP o la rama del dispatcher. Ejecute primero los bloques 1 y 2.', 16, 1)
END
ELSE IF EXISTS (SELECT 1 FROM TB_PROMOCIONES WHERE COD_Prom = '277'
                AND Prom_DESCRIP NOT LIKE '%AHORRA%')
BEGIN
    RAISERROR('El codigo 277 ya esta usado por otra promocion. Revise TB_PROMOCIONES.', 16, 1)
END
ELSE IF EXISTS (SELECT 1 FROM TB_PROMOCIONES WHERE COD_Prom = '277')
BEGIN
    UPDATE TB_PROMOCIONES
       SET Prom_DESCRIP             = 'Ahorra y ve Mejor III',
           Prom_FECINI              = '2026-12-05T00:00:00',
           Prom_FECFIN              = '2027-01-15T23:59:00',
           Prom_Cond1               = 'DESCUENTO = 0',
           Fec_Mod                  = GETDATE(),
           USER_Mod                 = '00001',
           AceptaFinanciamiento     = 0,
           Promo_Casada             = 0,
           Cantidad_Minima_Ordenes  = 1,
           Cantidad_Maxima_Ordenes  = 2
     WHERE COD_Prom = '277'

    PRINT 'Promocion 277 actualizada en TB_PROMOCIONES.'
END
ELSE
BEGIN
    INSERT INTO TB_PROMOCIONES
        ( COD_Prom, Prom_DESCRIP, Prom_FECINI, Prom_FECFIN,
          Prom_Cond1, Prom_Cond2, Prom_AccionPrecio, Prom_AccionDescuento,
          Prom_AccionNuevosPro, Fec_Crea, Fec_Mod, USER_Crea, USER_Mod,
          AceptaFinanciamiento, TipoPagoRequerido, TipoBancoRequerido,
          Promo_Casada, Nombre_Store_Promo,
          Cantidad_Minima_Ordenes, Cantidad_Maxima_Ordenes )
    VALUES
        ( '277', 'Ahorra y ve Mejor III', '2026-12-05T00:00:00', '2027-01-15T23:59:00',
          'DESCUENTO = 0', NULL, NULL, NULL,
          NULL, GETDATE(), NULL, '00001', NULL,
          0, NULL, NULL,
          0, NULL,
          1, 2 )

    PRINT 'Promocion 277 insertada en TB_PROMOCIONES.'
END
GO

/* ----------------------------------------------------------------------------
   4) VERIFICACION
   ---------------------------------------------------------------------------- */
SELECT
    CASE WHEN OBJECT_ID('dbo.CPOS_AhorrayVeMejor_III', 'P') IS NOT NULL
         THEN 'OK' ELSE 'FALTA' END AS SP_Promo_277,
    CASE WHEN OBJECT_DEFINITION(OBJECT_ID('dbo.pEvaluoPromociones')) LIKE '%@CODPROMO = ''277''%'
         THEN 'OK' ELSE 'FALTA' END AS Rama_Dispatcher_277,
    CASE WHEN EXISTS (SELECT 1 FROM TB_PROMOCIONES WHERE COD_Prom = '277')
         THEN 'OK' ELSE 'FALTA' END AS Registro_TB_PROMOCIONES
GO

SELECT COD_Prom, Prom_DESCRIP, Prom_FECINI, Prom_FECFIN, Prom_Cond1,
       AceptaFinanciamiento, Promo_Casada
FROM TB_PROMOCIONES
WHERE COD_Prom = '277'
GO

/* ----------------------------------------------------------------------------
   PRUEBA MANUAL (opcional, descomentar y ajustar codigos reales):
   ----------------------------------------------------------------------------
   EXEC dbo.pEvaluoPromociones
        @CODPROMO = '277',
        @PARAMETRO01 = 'Mxxxxxx',   -- montura rango AS..RS
        @PARAMETRO02 = 'Cxxxxxx',   -- cristal
        @PARAMETRO03 = '',
        @PARAMETRO04 = '0',
        @PARAMETRO05 = '0',
        @PARAMETRO06 = 'Sxxxxxx',   -- servicio AR (opcional)
        @PARAMETRO07 = '0',
        @PARAMETRO08 = '002',
        @PARAMETRO09 = 'CONVENCIONAL',
        @PARAMETRO10 = CONVERT(VARCHAR(10), GETDATE(), 111)

   Resultado esperado: RESULTADO = 'APLICA', CODPROM = '277',
   PORCDCTO = 20 o 15 segun el CodRango de la montura.

   Casos que deben devolver NO APLICA:
     - @PARAMETRO02 = ''            (montura sola)
     - @PARAMETRO04 = '1'           (montura propia)
     - @PARAMETRO05 = '1'           (cristal propio)
     - montura/cristal/AR con PorctDescuento > 0
     - montura con CodRango fuera de las listas
   ---------------------------------------------------------------------------- */
