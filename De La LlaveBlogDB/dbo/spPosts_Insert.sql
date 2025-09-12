CREATE PROCEDURE [dbo].[spPosts_Insert]
    @UserId INT,
    @Title NVARCHAR(200),
    @Content NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Posts (UserId, Title, Content)
    VALUES (@UserId, @Title, @Content);
END
