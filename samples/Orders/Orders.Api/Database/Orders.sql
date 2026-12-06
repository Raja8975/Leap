CREATE TABLE dbo.OrderNotes
(
    Id      int           NOT NULL PRIMARY KEY,
    Body    ntext         NULL,
    Title   nvarchar(200) NOT NULL
);
GO

CREATE PROCEDURE dbo.GetOrders @filter nvarchar(200)
AS
BEGIN
    DECLARE @sql nvarchar(max) = N'SELECT * FROM dbo.Orders (NOLOCK) WHERE ' + @filter;
    EXEC(@sql);
END
GO
