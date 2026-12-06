# 🤝 Contributing To Sempai

Thank you for considering contributing to this project! We welcome contributions of all kinds, including bug fixes, new features, documentation improvements, and more.

## 📝 How to Contribute

1. **Fork the repository**
2. **Create a new branch** for your feature or bugfix (`git checkout -b feature/my-feature`)
3. **Make your changes** with clear, descriptive commit messages
4. **Test your changes** to ensure they work as expected and do not break existing functionality
5. **Push to your fork** and submit a pull request (PR) to the `main` branch
6. **Describe your PR**: Provide a clear description of your changes and reference any related issues

## Testing

Run `dotnet test src/sempai.sln --configuration Release`. Tests that call a live AI model are skipped by default; the package publishing workflow runs the remaining tests.

To run the live tests, configure `DefaultAgentConnectors:Basic` for an accessible model using environment variables (for example `DefaultAgentConnectors__Basic__Provider`, `DefaultAgentConnectors__Basic__ApiKey`, `DefaultAgentConnectors__Basic__Model`, and `DefaultAgentConnectors__Basic__ResourceUri`) or an untracked `src/Sempai.Tests/appsettings.Development.json`. Set `SEMPAI_RUN_LIVE_TESTS=1` and run the test command. Live calls may incur charges and require provider-specific credentials and network access.

## 💡 Best Practices

- Follow the existing code style and conventions
- Write clear, concise commit messages
- Add or update documentation as needed
- Include tests for new features or bug fixes
- Keep pull requests focused and small; large PRs are harder to review
- Be respectful and constructive in code reviews and discussions

## 🛡️ Code of Conduct

This project follows a [Code of Conduct](https://opensource.microsoft.com/codeofconduct/). By participating, you are expected to uphold this code.

## 📄 License

By contributing, you agree that your contributions will be licensed under the same license as the project.

## 🙋 Need Help?

If you have questions, open an issue or start a discussion. We're here to help!
