/* ============================================================================
   SP_CPOS_ObtenerNroTransferenciaSeguros

   Obtiene el numero de transferencia asociado a una orden con la promocion
   de Seguros Mercantil (COD_Prom = '259').

   Reglas:
     - Solo considera ordenes con la promocion 259.
     - Solo considera pagos cuyo metodo sea "Transferencia".
     - Solo considera pagos no anulados.
     - Devuelve el primer pago registrado que tenga al menos un digito
       en Abo_CVCNROCHEQUE.
     - El valor devuelto es el valor almacenado, sin la letra A cuando la
       orden es antigua; la aplicacion agrega la A y conserva los digitos.
     - Si no aplica, devuelve NULL para que la factura no imprima la linea.

   El script es idempotente: se puede ejecutar mas de una vez.
   SQL Server 2008 R2 compatible (no usa CREATE OR ALTER ni THROW).
   ============================================================================ */

SET NOCOUNT ON;
GO

IF OBJECT_ID('dbo.SP_CPOS_ObtenerNroTransferenciaSeguros', 'P') IS NOT NULL
    DROP PROCEDURE dbo.SP_CPOS_ObtenerNroTransferenciaSeguros;
GO

CREATE PROCEDURE dbo.SP_CPOS_ObtenerNroTransferenciaSeguros
    @CodSucursal VARCHAR(10),
    @NumOrdserv  VARCHAR(20),
    @Revision    VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @NroTransferenciaSeguros VARCHAR(50);
    SET @NroTransferenciaSeguros = NULL;

    SELECT TOP (1)
           @NroTransferenciaSeguros = LTRIM(RTRIM(A.Abo_CVCNROCHEQUE))
    FROM TB_ABONO A
    INNER JOIN TB_TIPOPAGO P
            ON P.COD_PAGO = A.Tipo_Pago
    WHERE A.Cod_Sucursal = @CodSucursal
      AND A.NumOrdserv  = @NumOrdserv
      AND A.Revision    = @Revision
      AND ISNULL(A.Anulado, 0) = 0
      AND UPPER(LTRIM(RTRIM(P.DescripPago))) = 'TRANSFERENCIA'
      AND LTRIM(RTRIM(A.Abo_CVCNROCHEQUE)) <> ''
      AND LTRIM(RTRIM(A.Abo_CVCNROCHEQUE)) LIKE '%[0-9]%'
      AND EXISTS
      (
          SELECT 1
          FROM TB_DEORDSER D
          WHERE D.CodSucursal = @CodSucursal
            AND D.NumOrdserv  = @NumOrdserv
            AND D.Revision    = @Revision
            AND LTRIM(RTRIM(D.COD_Prom)) = '259'
      )
    ORDER BY A.ID_Abono;

    SELECT @NroTransferenciaSeguros AS NroTransferenciaSeguros;
END
GO
