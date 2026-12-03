using Examcore.DataAccess;
using Examcore.DataAccess.Exceptions;

namespace Examcore
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                SqliteConnectionFactory connectionFactory = SqliteConnectionFactory.CreateDefault();
                new DatabaseInitializer(connectionFactory).Initialize();
            }
            catch (DataAccessException exception)
            {
                MessageBox.Show(
                    $"ExamCore could not open its local database.\n\n{exception.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            catch (IOException exception)
            {
                MessageBox.Show(
                    $"ExamCore could not create or access its local data folder.\n\n{exception.Message}",
                    "Storage Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }
            catch (UnauthorizedAccessException exception)
            {
                MessageBox.Show(
                    $"ExamCore does not have permission to access its local data folder.\n\n{exception.Message}",
                    "Storage Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new Form1());
        }
    }
}