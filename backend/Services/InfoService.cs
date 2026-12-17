public class InfoService(IHostEnvironment env) { public AppInfo Read() => new(Project.Name,env.EnvironmentName); }
