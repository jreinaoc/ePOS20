/* ============================================================================
   SP_CPOS_InsertarAsistenciaManual

   Inserta el primer marcaje de asistencia del dia para un empleado.
   Antes era un INSERT embebido en D_CierreCaja.InsertarAsistenciaManual
   (CapaDatos); la aplicacion ahora solo llama a este SP.

   IMPORTANTE - quien es quien:
     La aplicacion NO envia el COD_USR del empleado que marca. Envia el
     usuario de la sesion de la caja (@CodUsr, el cajero logueado), que puede
     ser otra persona. Por eso el COD_USR que se graba en TB_ASISTENCIA se
     resuelve aqui:

         SELECT COD_USR FROM TB_USUARIO WHERE COD_EMPLEADO = @Carnet

     @Carnet es el COD_EMPLEADO de quien marca (la pantalla lo obtiene del
     login/password que teclea el empleado en FrmAsistencia).

   Columnas que llena (TB_ASISTENCIA):
     COD_USR        char(5)        COD_USR del empleado, buscado en TB_USUARIO
     COD_SUCURSAL   varchar(3)     sucursal de la sesion
     COD_EMPLEADO   varchar(5)     carnet del empleado que marca
     FECHA          varchar(10)    dd/MM/yyyy  (la tabla la guarda como texto)
     ASIS_DIA       varchar(9)     dia de la semana en espanol
     HORAENTRADAT1  varchar(8)     hora del marcaje
     ASIS_Fec_Crea  smalldatetime  fecha de creacion (00:00 del dia si no se envia)
     USER_Crea      char(5)        usuario que registra (el de la sesion)

   Reglas:
     - Si el carnet no tiene usuario en TB_USUARIO, NO se inserta nada y se
       lanza un error. Antes se grababa el COD_USR del cajero logueado, que
       dejaba el marcaje a nombre de otra persona.
     - Se exige que el carnet tenga EXACTAMENTE UN usuario en TB_USUARIO. Si
       encuentra mas de uno, NO se inserta y se lanza un error: es sintoma de
       datos sucios o del indice IX_TB_USUARIO deshabilitado, y elegir uno al
       azar dejaria el marcaje a nombre de quien no es.
     - No valida duplicados: si ya existe el marcaje, la PK
       (COD_USR, COD_SUCURSAL, COD_EMPLEADO, FECHA, ASIS_DIA) falla y el
       llamador recibe el error, igual que cuando el INSERT estaba en C#.
       La pantalla (FrmAsistencia) ya verifica antes de llamar.
     - Los parametros de texto se declaran mas anchos que las columnas
       (VARCHAR(50)) a proposito. Si se declararan al ancho exacto, un valor
       mas largo se truncaria en silencio al enlazar el parametro; con el
       INSERT en C# ese caso fallaba. Por eso se valida el largo al inicio.
     - @Filas devuelve @@ROWCOUNT. Es necesario porque el SP usa SET NOCOUNT ON
       y en ese caso SqlCommand.ExecuteNonQuery() devuelve -1 en .NET.

   El script es idempotente: se puede ejecutar mas de una vez.
   SQL Server 2008 R2 compatible (no usa CREATE OR ALTER ni THROW).

   NOTA: al hacer DROP + CREATE se pierden los GRANT/DENY explicitos que
   tuviera el SP. Si en alguna base se le dio EXECUTE a un usuario puntual
   (distinto de los roles), hay que volver a otorgarlo.
   ============================================================================ */

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID('dbo.SP_CPOS_InsertarAsistenciaManual', 'P') IS NOT NULL
    DROP PROCEDURE dbo.SP_CPOS_InsertarAsistenciaManual;
GO

CREATE PROCEDURE dbo.SP_CPOS_InsertarAsistenciaManual
    @CodUsr      VARCHAR(50),               -- usuario logueado en la caja (sesion)
    @Sucursal    VARCHAR(50),               -- sucursal de la sesion
    @Carnet      VARCHAR(50),               -- COD_EMPLEADO del empleado que marca
    @Fecha       VARCHAR(50),               -- dd/MM/yyyy
    @AsisDia     VARCHAR(50),               -- Lunes, Martes, ...
    @HoraEntrada VARCHAR(50),               -- hh:mm:ss
    @UserCrea    VARCHAR(50) = NULL,        -- quien registra; si no llega se usa @CodUsr
    @FecCrea     SMALLDATETIME = NULL,      -- si no llega se usa GETDATE()
    @Filas       INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SET @Filas = 0;
    SET @Carnet = LTRIM(RTRIM(ISNULL(@Carnet, '')));

    -- Largos maximos: COD_USR 5, COD_SUCURSAL 3, COD_EMPLEADO 5, FECHA 10,
    -- ASIS_DIA 9, HORAENTRADAT1 8, USER_Crea 5.
    IF LEN(ISNULL(@CodUsr, ''))      > 5
    OR LEN(ISNULL(@Sucursal, ''))    > 3
    OR LEN(@Carnet)                  > 5
    OR LEN(ISNULL(@Fecha, ''))       > 10
    OR LEN(ISNULL(@AsisDia, ''))     > 9
    OR LEN(ISNULL(@HoraEntrada, '')) > 8
    OR LEN(ISNULL(@UserCrea, ''))    > 5
    BEGIN
        RAISERROR('SP_CPOS_InsertarAsistenciaManual: valor mas largo que la columna (COD_USR<=5, COD_SUCURSAL<=3, COD_EMPLEADO<=5, FECHA<=10, ASIS_DIA<=9, HORAENTRADAT1<=8, USER_Crea<=5).', 16, 1);
        RETURN;
    END

    IF LEN(@Carnet) = 0
    BEGIN
        RAISERROR('SP_CPOS_InsertarAsistenciaManual: el COD_EMPLEADO (carnet) llego vacio.', 16, 1);
        RETURN;
    END

    -- El COD_USR del marcaje es el del empleado, no el del usuario logueado.
    -- Se valida que el carnet tenga exactamente un usuario en TB_USUARIO: si no
    -- tiene, no se puede grabar, y si tuviera varios no se puede elegir uno al azar.
    DECLARE @UsuariosDelCarnet INT;
    DECLARE @CodUsrEmpleado CHAR(5);

    SET @UsuariosDelCarnet = 0;
    SET @CodUsrEmpleado = NULL;

    SELECT @UsuariosDelCarnet = COUNT(*)
    FROM dbo.TB_USUARIO U
    WHERE U.COD_EMPLEADO = @Carnet;

    IF @UsuariosDelCarnet = 0
    BEGIN
        RAISERROR('SP_CPOS_InsertarAsistenciaManual: no existe usuario en TB_USUARIO con COD_EMPLEADO = %s.', 16, 1, @Carnet);
        RETURN;
    END

    IF @UsuariosDelCarnet > 1
    BEGIN
        RAISERROR('SP_CPOS_InsertarAsistenciaManual: hay %d usuarios en TB_USUARIO con COD_EMPLEADO = %s. Debe haber uno solo; revise el indice IX_TB_USUARIO.', 16, 1, @UsuariosDelCarnet, @Carnet);
        RETURN;
    END

    SELECT @CodUsrEmpleado = U.COD_USR
    FROM dbo.TB_USUARIO U
    WHERE U.COD_EMPLEADO = @Carnet;

    IF @CodUsrEmpleado IS NULL
    BEGIN
        RAISERROR('SP_CPOS_InsertarAsistenciaManual: el usuario del carnet %s tiene COD_USR nulo en TB_USUARIO.', 16, 1, @Carnet);
        RETURN;
    END

    INSERT INTO dbo.TB_ASISTENCIA
    (
        COD_USR,
        COD_SUCURSAL,
        COD_EMPLEADO,
        FECHA,
        ASIS_DIA,
        HORAENTRADAT1,
        ASIS_Fec_Crea,
        USER_Crea
    )
    VALUES
    (
        @CodUsrEmpleado,
        @Sucursal,
        @Carnet,
        @Fecha,
        @AsisDia,
        @HoraEntrada,
        ISNULL(@FecCrea, GETDATE()),
        ISNULL(@UserCrea, @CodUsr)
    );

    SET @Filas = @@ROWCOUNT;
END
GO

/* ------------------------------------------------------------
   Verificacion (opcional)
   ------------------------------------------------------------ */
-- DECLARE @F INT;
-- EXEC dbo.SP_CPOS_InsertarAsistenciaManual
--      @CodUsr      = '00009',   -- cajero logueado (otro usuario)
--      @Sucursal    = '001',
--      @Carnet      = '00001',   -- empleado que marca
--      @Fecha       = '07/12/2026',
--      @AsisDia     = 'Lunes',
--      @HoraEntrada = '08:00:00',
--      @UserCrea    = '00009',
--      @Filas       = @F OUTPUT;
-- SELECT @F AS FilasInsertadas;
-- SELECT COD_USR, COD_EMPLEADO, USER_Crea FROM dbo.TB_ASISTENCIA WHERE COD_EMPLEADO = '00001';
GO

/* ------------------------------------------------------------
   Diagnostico (opcional, solo lectura)
   Carnets con mas de un usuario en TB_USUARIO. Si devuelve filas, el SP va a
   rechazar el marcaje de esos carnets hasta que se corrija el dato.
   ------------------------------------------------------------ */
SELECT U.COD_EMPLEADO,
       COUNT(*)              AS Usuarios,
       MIN(U.COD_USR)        AS PrimerCodUsr,
       MAX(U.COD_USR)        AS UltimoCodUsr
FROM   dbo.TB_USUARIO U
WHERE  U.COD_EMPLEADO IS NOT NULL
GROUP  BY U.COD_EMPLEADO
HAVING COUNT(*) > 1;
GO
