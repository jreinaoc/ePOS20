/* ============================================================================
   BLINDAJE DE FACTURACION - Script unico (fase 2 + fase 3)

   Contiene los dos SP del blindaje contra la doble facturacion:

     1) SP_CPOS_GET_TbFactura
        - Antes de insertar, si @Fact_Status = 'A' valida que la orden no tenga
          ya una factura vigente (Anulado=0, Fact_Status='A', Nota=0) para la
          misma Cod_Sucursal + NumOrdServ + Revision='0'.
        - Si existe, no inserta y devuelve 'YA_FACTURADA'.
        - Las facturas 'I' y las anuladas no se bloquean.

     2) SP_CPOS_OrdenTieneFacturaVigente
        - Devuelve 1/0 si la orden ya tiene una factura vigente.
        - Lo consume FrmFactutaracion.btnProcesar1_Click junto con la
          validacion de OrSer_Status='002', para cubrir el caso de estado
          inconsistente (por ejemplo 005) con factura existente.

   ORDEN DE DESPLIEGUE
     - Ejecutar este script en cada base de sucursal ANTES de publicar el
       binario con las fases 1 + 3.
     - Si SP_CPOS_OrdenTieneFacturaVigente no existiera, la app degrada de
       forma segura: sigue validando el status 002 y el candado interno del
       SP de facturacion.

   IMPORTANTE
     - La definicion base de SP_CPOS_GET_TbFactura se tomo de BD159JR. Si otra
       base tiene una version distinta, comparar antes de aplicar (el script
       hace DROP + CREATE y reemplaza la version local).
     - No corrige el duplicado historico (en BD159JR, orden 0002446 con las
       facturas 0002206 y 0002207). Eso se anula por el proceso fiscal.

   Idempotente (DROP + CREATE de ambos objetos).
   SQL Server 2008 R2 compatible.
   ESTADO: script entregado SIN EJECUTAR.
   ============================================================================ */

SET NOCOUNT ON;
GO

/* ============================================================================
   FASE 2 - SP_CPOS_GET_TbFactura con candado
   ============================================================================ */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID('dbo.SP_CPOS_GET_TbFactura', 'P') IS NOT NULL
    DROP PROCEDURE dbo.SP_CPOS_GET_TbFactura;
GO
CREATE PROCEDURE [dbo].[SP_CPOS_GET_TbFactura] 
@Cod_Sucursal AS varchar(3),
@Fact_Num AS varchar(7),
@Fecha AS varchar(100),
@CTE_NacioPAG AS varchar(1) ,
@CTE_CedIdenPAG AS varchar(10),
@COD_Empleado AS varchar(5),
@COD_VTA AS varchar(3),
@NumOrdServ AS varchar(7),
@Fact_FecOfecido AS varchar(100),
@Fact_HoraOfrecido AS varchar(100),
@Fact_SubTotal AS numeric(28, 2),
@Fact_Impuesto AS numeric(28, 2),
@Fact_Descuento AS numeric(28, 2),
@Fact_Total AS numeric(28, 2),
@USER_Crea AS varchar(5),
@IvaRetenido AS numeric(28, 2),
@ISLRRetenido AS numeric(28, 2),
@Fact_SerialImpresora AS varchar(10),
@Fact_MontoExento AS numeric(28, 2),
@Fact_MontoGravable AS numeric(28, 2),
@MontoReintegroIva AS numeric(28, 2),
@Fact_IGTF AS numeric(28, 2),
@Fact_Status AS varchar(10),
@FactManual as bit ,
@Fact_NumCtrol as varchar(11)
AS

            
 DECLARE @ControlErrores AS INT = 0;
 DECLARE @Error AS INT;
    
declare @PorcentajeIVA AS numeric(28, 2)
declare @PorcentajeIGTF AS numeric(28, 2)

SET @PorcentajeIVA= ( SELECT TOP (1) Porcentaje FROM TB_IMPDES where COD_Tipo= 'I') 
SET @PorcentajeIGTF=( SELECT TOP (1) Porcentaje FROM TB_IMPDES where COD_Tipo= 'T') 


set @IvaRetenido= ISNULL((select sum (isnull(Abo_Monto,0)) from TEMP_ABONO where Cod_Sucursal= @Cod_Sucursal and NumOrdserv= @NumOrdServ and  Revision= '0' and Anulado= 0 and Tipo_Pago= '013'),0)

set @ISLRRetenido= ISNULL((select sum (isnull(Abo_Monto,0)) from TEMP_ABONO where Cod_Sucursal= @Cod_Sucursal and NumOrdserv= @NumOrdServ and  Revision= '0' and Anulado= 0 and Tipo_Pago= '014'),0)

declare @ImpuestoMunucipalNumero AS numeric(28, 2)
set @ImpuestoMunucipalNumero= ISNULL((select sum (isnull(Abo_Monto,0)) from TEMP_ABONO where Cod_Sucursal= @Cod_Sucursal and NumOrdserv= @NumOrdServ and  Revision= '0' and Anulado= 0 and Tipo_Pago= '028'),0)



    /* ------------------------------------------------------------------
       BLINDAJE: no permitir una segunda factura 'A' vigente para la misma
       orden. Se valida ANTES de abrir la transaccion para no dejar nada
       a medias. La carrera entre dos cajas simultaneas queda cubierta por
       la revalidacion en C# (btnProcesar1_Click) y, opcionalmente, por el
       indice unico filtrado de la fase 3.
       ------------------------------------------------------------------ */
    IF (@Fact_Status = 'A')
    BEGIN
        IF EXISTS (SELECT 1
                     FROM dbo.TB_FACTURAS
                    WHERE Cod_Sucursal = @Cod_Sucursal
                      AND NumOrdServ   = @NumOrdServ
                      AND Revision     = '0'
                      AND Anulado      = 0
                      AND Fact_Status  = 'A'
                      AND ISNULL(Nota, 0) = 0)
        BEGIN
            SELECT 'YA_FACTURADA' AS resultado;
            RETURN;
        END
    END
begin tran
  if(@FactManual= 0)
  begin 

insert into TB_FACTURAS (Cod_Sucursal, Fact_Num, Fecha, Fact_NumCtrol, CTE_NacioPAG, CTE_CedIdenPAG, COD_Empleado, COD_VTA, NumOrdServ, Revision, Fact_FecOfecido, Fact_HoraOfrecido, 
                      Fact_SubTotal, Fact_Impuesto, Fact_Descuento, Fact_Total, Fact_Status, Fact_FecCrea, Fact_FecMod, USER_Crea, USER_Mod, Anulado, Nota, IvaRetenido, ComprobRetencionIva, ISLRRetenido, 
                      ComprobRetencionISLR, FechaRegistroComprobISLR, FechaRegistroComprobIVA, Cod_TipoNControl, Fact_SerialImpresora, Fact_MontoExento, Fact_MontoGravable, Fact_AlicuotaIva, NCF, 
                      CodDocVta, MontoReintegroIva, Fact_IGTF, Fact_AlicuotaIGTF, ImpuestoMunicipal)
values (@Cod_Sucursal,@Fact_Num,@Fecha,'',@CTE_NacioPAG, @CTE_CedIdenPAG, @COD_Empleado,@COD_VTA, @NumOrdServ,'0',@Fact_FecOfecido,@Fact_HoraOfrecido,@Fact_SubTotal,@Fact_Impuesto, @Fact_Descuento,@Fact_Total, @Fact_Status,
GETDATE(),null,@USER_Crea,null,0,0,@IvaRetenido, null, @ISLRRetenido, null,null ,null,null,@Fact_SerialImpresora,

case 
	 WHEN @Fact_Status = 'I' THEN NULL
	 else  @Fact_MontoExento
	 END,
	 
case 
	 WHEN @Fact_Status = 'I' THEN NULL
	 else  @Fact_MontoGravable
	 END, 
 
 case 
     WHEN @Fact_Status = 'I' THEN NULL
	 WHEN @Fact_MontoGravable = 0 THEN 0.00
	 else  @PorcentajeIVA
	 END,
	 
	 null,
     null, 
     @MontoReintegroIva, 
     @Fact_IGTF,

 case 
	 WHEN @Fact_IGTF = 0 THEN 0.00
	 else  @PorcentajeIGTF
	 END,
	 
	 @ImpuestoMunucipalNumero
	 
	 )
  
   END
  
  if(@FactManual= 1)
  begin 
  
  insert into TB_FACTURAS (Cod_Sucursal, Fact_Num, Fecha, Fact_NumCtrol, CTE_NacioPAG, CTE_CedIdenPAG, COD_Empleado, COD_VTA, NumOrdServ, Revision, Fact_FecOfecido, Fact_HoraOfrecido, 
                      Fact_SubTotal, Fact_Impuesto, Fact_Descuento, Fact_Total, Fact_Status, Fact_FecCrea, Fact_FecMod, USER_Crea, USER_Mod, Anulado, Nota, IvaRetenido, ComprobRetencionIva, ISLRRetenido, 
                      ComprobRetencionISLR, FechaRegistroComprobISLR, FechaRegistroComprobIVA, Cod_TipoNControl, Fact_SerialImpresora, Fact_MontoExento, Fact_MontoGravable, Fact_AlicuotaIva, NCF, 
                      CodDocVta, MontoReintegroIva, Fact_IGTF, Fact_AlicuotaIGTF,ImpuestoMunicipal)
values (@Cod_Sucursal,@Fact_Num,@Fecha,@Fact_NumCtrol,@CTE_NacioPAG, @CTE_CedIdenPAG, @COD_Empleado,@COD_VTA, @NumOrdServ,'0',@Fact_FecOfecido,@Fact_HoraOfrecido,@Fact_SubTotal,@Fact_Impuesto, @Fact_Descuento,@Fact_Total, @Fact_Status,
GETDATE(),null,@USER_Crea,null,0,0,@IvaRetenido, null, @ISLRRetenido, null,null ,null,null,'FACTMANUAL',@Fact_MontoExento, @Fact_MontoGravable,
 
 case 
	 WHEN @Fact_MontoGravable = 0 THEN 0.00
	 else  @PorcentajeIVA
	 END,
	 
	 null,
     null, 
     @MontoReintegroIva, 
     @Fact_IGTF,

 case 
	 WHEN @Fact_IGTF = 0 THEN 0.00
	 else  @PorcentajeIGTF
	 END,
	 
	 @ImpuestoMunucipalNumero
	 
	 )
  
 END
 
--IF @@ERROR <> 0  
--SET @ControlErrores = @ControlErrores + 1
  
if (@Fact_Status = 'A') 
begin 
	update TB_CAORDSER
	set OrSer_Status = '002'
	where Cod_Sucursal= @Cod_Sucursal and NumOrdserv= @NumOrdServ and Revision= '0'
	
	IF @@ERROR <> 0  
    SET @ControlErrores = @ControlErrores + 1  
END



------------------------------------SI el saldo tiene una diferencia de 0.01 o 0.02 0 0.03 se ponen en 0------------------------------------------
--------------------------esto sucede por un tema de redondeo en epos haciendo que la orden queden con esa diferencia ------------------------
DECLARE @StatusOS AS VARCHAR (3)
DECLARE @Saldo AS NUMERIC(28,2)

select @Saldo = OrSer_Saldo ,@StatusOS = orser_status
from TB_CAORDSER WHERE (Cod_Sucursal = @Cod_Sucursal and NumOrdserv= @NumOrdServ  and Revision = '0')

IF ((@StatusOS = '002') AND (@Saldo IN (0.01, 0.02, 0.03, -0.01, -0.02, -0.03)))
begin 
	UPDATE TB_CAORDSER 
	SET OrSer_Saldo= 0.00
	, OrSer_Saldo_Mon = 0.000000
	WHERE Cod_Sucursal = @Cod_Sucursal and NumOrdserv= @NumOrdServ  and Revision = '0'
	
	
	IF @@ERROR <> 0  
    SET @ControlErrores = @ControlErrores + 1  
    
end

Declare @Contador int 
set @Contador= (select COUNT(*)FROM TB_CAORDSER T  WHERE T.NumOrdserv = @NumOrdServ  AND T.Cod_Sucursal = @Cod_Sucursal AND CAST(T.Revision AS INT) > 0)
IF ((@StatusOS = '002') and @Contador > 0)
begin 

 UPDATE T
    SET 
        Orser_Total_Mon = R0.Orser_Total_Mon,
        VtaImpuestoIGTF = R0.VtaImpuestoIGTF,
        VtaTotal = R0.VtaTotal,
        OrSer_Saldo = R0.OrSer_Saldo,
        OrSer_Saldo_Mon = R0.OrSer_Saldo_Mon,
        OrSer_Tipo_Mon = R0.OrSer_Tipo_Mon,
        OrSer_FecMod = GETDATE(),
        USER_Mod = @User_Crea
    FROM TB_CAORDSER T
    INNER JOIN TB_CAORDSER R0 ON 
        T.Cod_Sucursal = R0.Cod_Sucursal 
        AND T.NumOrdserv = R0.NumOrdserv
        AND R0.Revision = 0
    WHERE T.NumOrdserv = @NumOrdServ 
      AND T.Cod_Sucursal = @Cod_Sucursal
      AND CAST(T.Revision AS INT) > 0;
      
end

UPDATE TB_CTEPPAL 
SET USER_MOD = @USER_Crea
, CTE_FecMod = GETDATE()
WHERE CTE_Nacio = @CTE_NacioPAG and CTE_CedIden = @CTE_CedIdenPAG

IF @ControlErrores <> 0  
BEGIN  
	ROLLBACK TRAN  
	SELECT 'FALLIDO' AS resultado
END  
ELSE  
BEGIN  
	COMMIT TRAN   
	SELECT 'SATISFACTORIO' AS resultado  
END
GO

/* ============================================================================
   FASE 3 - SP_CPOS_OrdenTieneFacturaVigente
   ============================================================================ */
SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID('dbo.SP_CPOS_OrdenTieneFacturaVigente', 'P') IS NOT NULL
    DROP PROCEDURE dbo.SP_CPOS_OrdenTieneFacturaVigente;
GO

CREATE PROCEDURE dbo.SP_CPOS_OrdenTieneFacturaVigente
    @Cod_Sucursal VARCHAR(3),
    @NumOrdServ   VARCHAR(7),
    @Revision     VARCHAR(2) = '0'
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CASE
               WHEN EXISTS
               (
                   SELECT 1
                     FROM dbo.TB_FACTURAS
                    WHERE Cod_Sucursal = @Cod_Sucursal
                      AND NumOrdServ   = @NumOrdServ
                      AND Revision     = ISNULL(@Revision, '0')
                      AND Anulado      = 0
                      AND Fact_Status  = 'A'
                      AND ISNULL(Nota, 0) = 0
               )
               THEN 1
               ELSE 0
           END AS TieneFacturaVigente;
END
GO

/* ----------------------------------------------------------------------------
   Verificacion rapida (descomentar y ejecutar con una orden real)
   ---------------------------------------------------------------------------- */
-- EXEC dbo.SP_CPOS_OrdenTieneFacturaVigente @Cod_Sucursal='159', @NumOrdServ='0002446', @Revision='0';
-- -- Debe devolver 1 (esa orden tiene facturas vigentes hoy).
GO

/* ============================================================================
   VERIFICACION (solo lectura)
   ============================================================================ */
SELECT name, type_desc
  FROM sys.objects
 WHERE name IN ('SP_CPOS_GET_TbFactura', 'SP_CPOS_OrdenTieneFacturaVigente')
 ORDER BY name;

-- Prueba rapida con una orden real (descomentar):
-- EXEC dbo.SP_CPOS_OrdenTieneFacturaVigente @Cod_Sucursal='159', @NumOrdServ='0002446', @Revision='0';
GO