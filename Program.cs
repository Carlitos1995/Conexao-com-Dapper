using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using BaltaDataAcess.Models;



namespace BaltaDataAcess
{
    class Program
    {
        static void Main(string[] args)
        {
            //const string connectionString = "Server=localhost,1433;Database=Balta;Integrated Security=SSPI";
            //const string connectionString = "Server=127.0.0.1;Database=Balta;Integrated Security=True;TrustServerCertificate=True;";
            const string connectionString = "Server=tcp:localhost,1433;Database=Balta;Integrated Security=True;TrustServerCertificate=True;";

            using (var connection = new SqlConnection(connectionString))
            {

                //CreateManyCategory(connection);
                //UpdateCategory(connection);
                //ListCategories(connection);
                // CreateCategory(connection);
                //DeleteCategory(connection);
                //GetCategory(connection);
                //ExecuteProcedure(connection);
                //ExecuteReadProcedure(connection);
                //ExecuteScalar(connection);
                //ReadView(connection);
                // OneToOne(connection);
                //OneToMany(connection);
                // QueryMultiple(connection);
                //SelectIn(connection);
                //Like(connection, "Pr");
                Transaction(connection);

            }

        }

        static void ListCategories(SqlConnection connection)
        {
            var categories = connection.Query<Category>("SELECT [Id], [Titulo] FROM [Category]");
            foreach (var item in categories)
            {
                Console.WriteLine($"{item.Id} - {item.Titulo}");
            }
        }

        static void CreateCategory(SqlConnection connection)
        {
            var category = new Category();
            category.Id = Guid.NewGuid();
            category.Titulo = "Amazon AWS";
            category.Url = "amazon";
            category.Description = "Categoria destinada a serviços do AWS";
            category.Order = 4;
            category.Summary = "AWS Cloud";
            category.Featured = false;

            var insertSql = @"INSERT INTO 
                      [Category]
            VALUES(
                @Id, 
                @Titulo,
                @Url, 
                @Summary, 
                @Order, 
                @Description, 
                @Featured)";


            var rows = connection.Execute(insertSql, new
            {
                category.Id,
                category.Titulo,
                category.Url,
                category.Description,
                category.Order,
                category.Summary,
                category.Featured
            });
            Console.WriteLine($"{rows} linhas inseridas");

        }

        static void UpdateCategory(SqlConnection connection)
        {
            var updateQuery = "UPDATE [Category] SET [Titulo]=@titulo WHERE [Id]=@id";
            var rows = connection.Execute(updateQuery, new
            {
                id = new Guid("41DADCE3-D6B5-4628-9A93-54D7958E5625"),
                titulo = "Frontend 2026"
            });

            Console.WriteLine($"{rows} registros atualizados");
        }


        static void CreateManyCategory(SqlConnection connection)
        {
            var category = new Category();
            category.Id = Guid.NewGuid();
            category.Titulo = "ADS";
            category.Url = "ADS";
            category.Description = "Analise e Desenvolvimento de Sistema";
            category.Order = 5;
            category.Summary = "Análise";
            category.Featured = true;

            var category2 = new Category();
            category2.Id = Guid.NewGuid();
            category2.Titulo = "Categoria Nova";
            category2.Url = "categoria nova";
            category2.Description = "categoria nova";
            category2.Order = 6;
            category2.Summary = "Categoria";
            category2.Featured = true;


            var insertSql = @"INSERT INTO 
                      [Category]
            VALUES(
                @Id, 
                @Titulo,
                @Url, 
                @Summary, 
                @Order, 
                @Description, 
                @Featured)";


            var rows = connection.Execute(insertSql, new[]{
                new
                {
                category.Id,
                category.Titulo,
                category.Url,
                category.Description,
                category.Order,
                category.Summary,
                category.Featured
                },
                new
                {
                category2.Id,
                category2.Titulo,
                category2.Url,
                category2.Description,
                category2.Order,
                category2.Summary,
                category2.Featured
                }

            });
            Console.WriteLine($"{rows} linhas inseridas");

        }

        static void ExecuteProcedure(SqlConnection connection)
        {
            var procedure = "sqDeleteStudent";
            var pars = new { StudentId = "B4D147E9-7C44-4621-BFC4-C65EA1DAE9AA" };
            var affectedRows = connection.Execute(
               procedure,
               pars,
               commandType: CommandType.StoredProcedure);

            Console.WriteLine($"{affectedRows} linhas afetadas");
        }

        static void ExecuteReadProcedure(SqlConnection connection)
        {
            var procedure = "spGetCoursesByCategory";
            var pars = new { CategoryId = "6F4F9064-79C3-49EC-BF3C-5F2F4855AFBF" };
            var courses = connection.Query(
               procedure,
               pars,
               commandType: CommandType.StoredProcedure);

            foreach (var item in courses)
            {
                Console.WriteLine(item.Titulo);
            }
        }


        static void ExecuteScalar(SqlConnection connection)
        {
            var category = new Category();
            category.Id = Guid.NewGuid();
            category.Titulo = "Amazon AWS";
            category.Url = "amazon";
            category.Description = "Categoria destinada a serviços do AWS";
            category.Order = 7;
            category.Summary = "AWS Cloud";
            category.Featured = false;

            var insertSql = @"INSERT INTO 
                      [Category]
                OUTPUT inserted.[Id]
            VALUES(
                NEWID(), 
                @Titulo,
                @Url, 
                @Summary, 
                @Order, 
                @Description, 
                @Featured)
              ";


            var id = connection.ExecuteScalar<Guid>(insertSql, new
            {

                category.Titulo,
                category.Url,
                category.Description,
                category.Order,
                category.Summary,
                category.Featured
            });
            Console.WriteLine($"A categoria inserida foi: {id}");
        }

        static void ReadView(SqlConnection connection)
        {
            var sql = "SELECT * FROM [vwCourses]";
            var courses = connection.Query(sql);

            foreach (var item in courses)
            {
                Console.WriteLine($"{item.Id} -  {item.Titulo}");
            }
        }

        static void OneToOne(SqlConnection connection)
        {
            var sql = @"
               SELECT
                *
               FROM
                [CareerItem]
               INNER JOIN
                 [Course] ON [CareerItem].[CourseId] = [Course].[Id]";

            var items = connection.Query<CareerItem, Course, CareerItem>(
                sql,
                (careerItem, course) =>
                {
                    careerItem.Course = course;
                    return careerItem;
                }, splitOn: "Id");

            foreach (var item in items)
            {
                Console.WriteLine($"{item.Titulo} - Curso: {item.Course.Titulo}");
            }
        }


        static void OneToMany(SqlConnection connection)
        {
            var sql = @"
              SELECT
	         [Carreira].[Id],
	         [Carreira].[Titulo],
	         [CareerItem].[CareerId],
	         [CareerItem].[Titulo]
             FROM
	         [Carreira]
             INNER JOIN
             [CareerItem] ON [CareerItem].[CareerId] = [Carreira].[Id]
             ORDER BY
  	        [Carreira].[Titulo]";

            var careers = new List<Carreira>();
            var items = connection.Query<Carreira, CareerItem, Carreira>(
                sql,
                (career, item) =>
                {
                    var car = careers.Where(x => x.Id == career.Id).FirstOrDefault();
                    if (car == null)
                    {
                        car = career;
                        car.Items.Add(item);
                        careers.Add(car);
                    }
                    else
                    {
                        career.Items.Add(item);
                    }

                    return career;
                }, splitOn: "CareerId");

            foreach (var career in careers)
            {
                Console.WriteLine($"{career.Titulo}");
                foreach (var item in career.Items)
                {
                    Console.WriteLine($" - {item.Titulo}");
                }
            }
        }

        static void QueryMultiple(SqlConnection connection)
        {
            var query = "SELECT * FROM [Category]; SELECT *FROM [Course]";

            using (var multi = connection.QueryMultiple(query))
            {
                var categories = multi.Read<Category>();
                var courses = multi.Read<Course>();

                foreach (var item in categories)
                {
                    Console.WriteLine(item.Titulo);
                }

                foreach (var item in courses)
                {
                    Console.WriteLine(item.Titulo);
                }
            }
        }

        static void SelectIn(SqlConnection connection)
        {
            var query = @"select * from Carreira where [Id] IN @Id";

            var items = connection.Query<Carreira>(query, new
            {
                Id = new[]{
                    "DE0F6F0D-0E66-4867-9B48-2BA2CDC0EC32",
                    "1A01F8FA-4041-4851-9DEF-2CAE7D3059B8"
                }
            });

            foreach (var item in items)
            {
                Console.WriteLine(item.Titulo);
            }
        }

        static void Like(SqlConnection connection, string term)
        {

            var query = @"select * from [Course] where [Titulo] LIKE @exp";

            var items = connection.Query<Course>(query, new
            {
                exp = $"%{term}%"
            });

            foreach (var item in items)
            {
                Console.WriteLine(item.Titulo);
            }
        }

        static void Transaction(SqlConnection connection)
        {
            var category = new Category();
            category.Id = Guid.NewGuid();
            category.Titulo = "Categoria nao quero";
            category.Url = "amazon";
            category.Description = "Categoria destinada a serviços do AWS";
            category.Order = 8;
            category.Summary = "AWS Cloud";
            category.Featured = false;

            var insertSql = @"INSERT INTO 
                      [Category]
            VALUES(
                @Id, 
                @Titulo,
                @Url, 
                @Summary, 
                @Order, 
                @Description, 
                @Featured)";

            connection.Open();
            using (var transaction = connection.BeginTransaction())
            {
                var rows = connection.Execute(insertSql, new
                {
                    category.Id,
                    category.Titulo,
                    category.Url,
                    category.Description,
                    category.Order,
                    category.Summary,
                    category.Featured
                }, transaction);

                transaction.Commit();
                //transaction.Rollback();

                Console.WriteLine($"{rows} linhas inseridas");
            }


        }
    }
}
