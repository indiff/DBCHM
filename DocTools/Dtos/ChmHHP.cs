using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DocTools.Dtos
{
    public class ChmHHP
    {
        public ChmHHP()
        { }

        public ChmHHP(string chmFile, string workTmpDir)
        {
            this.ChmFile = Path.GetFullPath(chmFile);
            this.CompiledFile = Path.GetFileName(this.ChmFile);
            this.WorkTmpDir = workTmpDir;

            if (!string.IsNullOrWhiteSpace(this.WorkTmpDir))
            {
                this.Files = Directory.GetFiles(this.WorkTmpDir, "*.html", SearchOption.AllDirectories).ToList();
            }
        }

        public string ChmFile { get; set; }

        public string CompiledFile { get; set; }

        public string WorkTmpDir { get; set; }

        public string DefaultFile { get; set; } = "数据库目录.html";

        public string Title
        {
            get
            {
                if (string.IsNullOrWhiteSpace(this.ChmFile))
                {
                    return string.Empty;
                }
                return Path.GetFileNameWithoutExtension(this.ChmFile);
            }
        }

        public List<string> Files { get; private set; }
    }
}