# Third-party notices

The root [MIT license](LICENSE) applies to Shankar Tikaram's eligible original code and documentation. The components below retain their own licenses.

The MVC project contains scaffolded or adapted material from the [ASP.NET Core MVC template](https://github.com/dotnet/aspnetcore/tree/main/src/ProjectTemplates/Web.ProjectTemplates/content/StarterWeb-CSharp). This includes the shared layout and its styles, default Home/Error views and controller, view support, and site styles and script. The [.NET Foundation and Contributors notice](docs/licenses/aspnetcore-mit.txt) applies to the upstream portions.

| Bundled asset | Version | Upstream notice |
| --- | --- | --- |
| Bootstrap CSS and bundled JavaScript | 5.3.3 | [MIT](WebApp/wwwroot/lib/bootstrap/LICENSE) |
| jQuery | 3.7.1 | [MIT](WebApp/wwwroot/lib/jquery/LICENSE.txt) |
| jQuery Validation | As supplied in the archive | [MIT](WebApp/wwwroot/lib/jquery-validation/LICENSE.md) |
| jQuery Validation Unobtrusive | As supplied in the archive | [MIT](WebApp/wwwroot/lib/jquery-validation-unobtrusive/LICENSE.txt) |

The Bootstrap distribution bundle includes Popper. The [bundled Popper MIT notice](docs/licenses/popper-mit.txt) and the [upstream package notice](https://app.unpkg.com/@popperjs/core@2.11.8/files/LICENSE.md) describe its terms.

The projects reference ASP.NET Core/.NET and Visual Studio container targets, [MassTransit](https://github.com/MassTransit/MassTransit/tree/v8.5.7) and [Serilog](https://github.com/serilog) packages through NuGet. Dockerfiles reference [Microsoft .NET SDK and ASP.NET images](https://github.com/dotnet/dotnet-docker). The deployment references the [RabbitMQ Docker image](https://hub.docker.com/_/rabbitmq). Each dependency and image retains its upstream terms. Refer to the project files, Dockerfiles and manifests for the versions and tags.

Product photos and the archived favicon were omitted because their redistribution terms could not be established.
