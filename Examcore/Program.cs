using Examcore.BusinessLogic.Services;
using Examcore.DataAccess;
using Examcore.DataAccess.Exceptions;
using Examcore.DataAccess.Repositories;
using Examcore.Presentation;
using Examcore.Presentation.Forms;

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
            ProgramServices services;

            try
            {
                SqliteConnectionFactory connectionFactory = SqliteConnectionFactory.CreateDefault();
                new DatabaseInitializer(connectionFactory).Initialize();

                var userRepository = new UserRepository(connectionFactory);
                var examinationRepository = new ExaminationRepository(connectionFactory);
                var questionRepository = new QuestionRepository(connectionFactory);
                var attemptRepository = new AttemptRepository(connectionFactory);
                var resultRepository = new ResultRepository(connectionFactory);
                services = new ProgramServices(
                    new AuthenticationService(userRepository),
                    new TeacherDashboardService(userRepository, examinationRepository, questionRepository),
                    new StudentDashboardService(examinationRepository, attemptRepository, resultRepository),
                    new QuestionBankService(questionRepository));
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

            Application.Run(new LoginForm(services));
        }
    }
}