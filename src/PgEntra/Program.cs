using PgEntra.Cli;

return await PgEntraRootCommand.Create().Parse(args).InvokeAsync();
