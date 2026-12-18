using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using TALXIS.DevKit.Build.Dataverse.Tasks.Tests.Support;
using Xunit;

namespace TALXIS.DevKit.Build.Dataverse.Tasks.Tests
{
    public class GenerateGitVersionTests : IDisposable
    {
        private const string Day1 = "2026-10-01T08:14:00+00:00";
        private const string Day2Morning = "2026-10-02T09:00:00+00:00";
        private const string Day2Afternoon = "2026-10-02T15:15:00+00:00";

        private readonly string _root = Path.Combine(Path.GetTempPath(), "gitversion-" + Guid.NewGuid().ToString("N"));
        private readonly FakeBuildEngine _engine = new FakeBuildEngine();

        public GenerateGitVersionTests()
        {
            Directory.CreateDirectory(Path.Combine(_root, "SolutionA"));
            Directory.CreateDirectory(Path.Combine(_root, "SolutionB"));
            File.WriteAllText(Path.Combine(_root, "SolutionA", "SolutionA.cdsproj"), "<Project />");
            File.WriteAllText(Path.Combine(_root, "SolutionB", "SolutionB.cdsproj"), "<Project />");
            Git(null, "init", "-b", "master");
            Commit("SolutionA/a.txt", "initial A", Day1, Day1);
        }

        public void Dispose()
        {
            foreach (var file in Directory.GetFiles(_root, "*", SearchOption.AllDirectories))
            {
                File.SetAttributes(file, FileAttributes.Normal);
            }
            Directory.Delete(_root, true);
        }

        [Fact]
        public void Merge_commit_counts_on_its_merge_day_when_the_merged_commits_are_older()
        {
            Git(null, "switch", "-c", "feature");
            Commit("SolutionA/fix.txt", "fix A", Day1, Day1);
            Git(null, "switch", "master");
            Commit("SolutionB/b.txt", "other PR", Day2Morning, Day2Morning);
            Assert.Equal("1.0.2610.2000", VersionOf("SolutionA"));

            Git(new Dictionary<string, string> { ["GIT_AUTHOR_DATE"] = Day2Afternoon, ["GIT_COMMITTER_DATE"] = Day2Afternoon },
                "merge", "--no-ff", "-m", "merge feature", "feature");

            Assert.Equal("1.0.2610.2001", VersionOf("SolutionA"));
        }

        [Fact]
        public void Rebased_commit_counts_on_its_committer_day_when_authored_earlier()
        {
            Commit("SolutionB/b.txt", "other PR", Day2Morning, Day2Morning);
            Assert.Equal("1.0.2610.2000", VersionOf("SolutionA"));

            Commit("SolutionA/fix.txt", "fix A rebased", Day1, Day2Afternoon);

            Assert.Equal("1.0.2610.2001", VersionOf("SolutionA"));
        }

        [Fact]
        public void Merged_pull_request_counts_once_whatever_number_of_commits_it_has()
        {
            Git(null, "switch", "-c", "feature");
            Commit("SolutionA/one.txt", "first", Day2Morning, Day2Morning);
            Commit("SolutionA/two.txt", "second", Day2Morning, Day2Morning);
            Git(null, "switch", "master");
            Git(new Dictionary<string, string> { ["GIT_AUTHOR_DATE"] = Day2Afternoon, ["GIT_COMMITTER_DATE"] = Day2Afternoon },
                "merge", "--no-ff", "-m", "merge feature", "feature");

            Assert.Equal("1.0.2610.2001", VersionOf("SolutionA"));
        }

        private string VersionOf(string project)
        {
            var task = new GenerateGitVersion
            {
                BuildEngine = _engine,
                VersionMajor = 1,
                VersionMinor = 0,
                ProjectPath = Path.Combine(_root, project) + Path.DirectorySeparatorChar,
                ProjectFileName = project + ".cdsproj",
                Version = "1.0.0.0",
                GitVersionNumberProductionBranches = "master",
                GitVersionBranch = "master",
                LocalBuildVersionNumber = "0.0.20000.0",
                IsRunningInCI = "true",
            };
            Assert.True(task.Execute(), string.Join(Environment.NewLine, _engine.Errors));
            return task.VersionOutput;
        }

        private void Commit(string file, string message, string authorDate, string committerDate)
        {
            File.WriteAllText(Path.Combine(_root, file), message);
            Git(null, "add", "-A");
            Git(new Dictionary<string, string> { ["GIT_AUTHOR_DATE"] = authorDate, ["GIT_COMMITTER_DATE"] = committerDate },
                "commit", "-m", message);
        }

        private void Git(IDictionary<string, string> environment, params string[] args)
        {
            var info = new ProcessStartInfo("git")
            {
                WorkingDirectory = _root,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
            };
            foreach (var arg in new[] { "-c", "user.name=Test", "-c", "user.email=test@example.com", "-c", "commit.gpgsign=false" })
            {
                info.ArgumentList.Add(arg);
            }
            foreach (var arg in args)
            {
                info.ArgumentList.Add(arg);
            }
            if (environment != null)
            {
                foreach (var pair in environment)
                {
                    info.Environment[pair.Key] = pair.Value;
                }
            }

            using var process = Process.Start(info);
            var stderr = process.StandardError.ReadToEnd();
            process.StandardOutput.ReadToEnd();
            process.WaitForExit();
            if (process.ExitCode != 0) throw new InvalidOperationException($"git {string.Join(" ", args)} failed: {stderr}");
        }
    }
}
