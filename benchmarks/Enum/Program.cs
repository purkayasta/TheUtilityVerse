// ---------------------------------------------------------------
// Copyright (c) Pritom Purkayasta All rights reserved.
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Toolchains;
using BenchmarkDotNet.Toolchains.CsProj;
using BenchmarkDotNet.Toolchains.DotNetCli;

// shortcut: BDN 0.15.8 rejects .NET 11 in SDK validation and parallel builds; use its CLI components serially until native support arrives.
var cli = CsProjCoreToolchain.From(new NetCoreAppSettings("net11.0", null, ".NET 11.0"));
var toolchain = new Toolchain(cli.Name, cli.Generator, cli.Builder, cli.Executor);
var job = Job.Default
    .WithRuntime(CoreRuntime.CreateForNewVersion("net11.0", ".NET 11.0"))
    .WithToolchain(toolchain)
    .AsMutator();

var config = DefaultConfig.Instance
    .AddJob(job)
    .AddLogicalGroupRules(BenchmarkLogicalGroupRule.ByCategory)
    .AddColumn(CategoriesColumn.Default)
    .HideColumns(Column.Type)
    .AddDiagnoser(MemoryDiagnoser.Default)
    .WithOption(ConfigOptions.JoinSummary, true)
    .WithOption(ConfigOptions.DisableParallelBuild, true);

BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args, config);
