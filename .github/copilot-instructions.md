We are developing ExamCore, an existing C# Windows Forms Computer-Based Testing application.

These instructions apply to all future development.

### PROJECT RULES

1. Preserve the existing project and architecture.
2. Do not restart or recreate the application.
3. Reuse existing models, repositories, services and database tables.
4. Do not duplicate existing functionality.
5. Write simple, readable C# code that a second-year Computer Science student can understand and explain.
6. Avoid unnecessary abstractions, excessive design patterns and complicated implementations.
7. Maintain the existing navy, white and purple visual identity.
8. Keep the interface professional, clean and practical. Avoid generic AI-generated dashboard designs, excessive gradients and unnecessary animations.
9. All application data must persist in the existing SQLite database.
10. Never replace actual functionality with mock data or placeholder buttons.

### DEVELOPMENT APPROACH

Work incrementally, but minimise unnecessary back-and-forth.

For each development phase:
1. Inspect the existing implementation.
2. Identify files that need modification.
3. Implement all closely related requirements together.
4. Build the solution.
5. Fix compilation errors.
6. Test the functionality.
7. Report completed features and outstanding issues.

Do not rewrite working features unnecessarily.

### PROJECT FEATURES

The application must eventually support:

1. Teacher authentication and dashboard.
2. Question Bank: create, view, edit and delete questions.
3. Student account management.
4. Examination creation and management.
5. Examination publication and availability.
6. Student examination interface.
7. Examination timer and automatic submission.
8. Automatic grading.
9. Student results.
10. Teacher gradebook.
11. CSV result export.

### IMPORTANT

Before implementing a new feature, inspect the existing project and determine what is already functional.

Do not move to the next major feature until the current one builds successfully and its core functionality has been tested.

Do not commit or push changes automatically. I will manage Git commits and pushes.

Keep the code understandable, maintainable and appropriate for a university group project.