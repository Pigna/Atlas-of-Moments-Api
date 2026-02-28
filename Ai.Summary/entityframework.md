# Create a new migration
dotnet ef migrations add InitialCreate

# Update the database
dotnet ef database update

# List migrations
dotnet ef migrations list

# Remove last migration
dotnet ef migrations remove