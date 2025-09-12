CREATE PROCEDURE [dbo].[spPosts_GetById]
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.Id, p.Title, p.Content, p.DateCreated, u.UserName
    FROM Posts p
    INNER JOIN Users u ON p.UserId = u.Id
    WHERE p.Id = @Id;
END
