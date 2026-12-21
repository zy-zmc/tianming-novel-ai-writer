# 天命 · 第三方版权与许可声明

天命自身的许可见 [LICENSE](LICENSE)。第三方软件、模型、数据、字体和图标适用各自的许可。天命的商业授权仅涵盖权利人有权许可的内容。

本文按天命 2.8.8（.NET 8、Windows）的项目配置和 NuGet 还原结果列出 25 个直接依赖和 66 个传递依赖。下表采用软件包的版本、许可标识和版权声明；未单列版权声明的包列出作者或发布者。实际分发范围取决于所使用的平台、运行时和发布方式。

## 随附数据、模型与图标

| 资源 | 来源与许可说明 |
|---|---|
| 中文语义检索模型 | 配置标识为 `BAAI/bge-small-zh-v1.5`。随附 ONNX 文件、词表及分词配置的具体版本、转换记录和再分发条件需按实际文件核对。 |
| 中文选词模型 | 随附的 `chinese-roberta-tiny` 包含 ONNX 文件与词表。现有配置未标明原始发布者、版本及完整许可。请在取得来源与授权依据后再分发。 |
| IP 地理位置数据 | `ip2region_v4.xdb` 为查询数据库。`IP2Region.Net` 的 Apache-2.0 许可针对软件包；数据库所含数据及其版本的再分发条件需单独核实。 |
| 应用与服务商图标 | 名称、图形及商标归各自权利人所有。服务商标识仅用于辨认服务。分发图片时须核对相应来源、许可及品牌规范。 |
| Lato 字体 | QuestPDF 包含 Lato 字体，适用 SIL Open Font License 1.1，保留字体名称为 Lato。随附字体时应保留其版权声明及许可原文。 |

## 主程序直接引用的软件包

| 软件包 | 版本 | 许可 | 版权或署名 |
|---|---|---|---|
| `DiffPlex.Wpf` | 1.9.1 | Apache-2.0 | Matthew Manela |
| `DocumentFormat.OpenXml` | 3.5.1 | MIT | © Microsoft Corporation. All rights reserved. |
| `HtmlAgilityPack` | 1.12.4 | MIT | Copyright © ZZZ Projects Inc. |
| `IP2Region.Net` | 3.0.2 | Apache-2.0 | Alan Lee, Argo Zhang |
| `Markdig` | 0.45.0 | BSD-2-Clause | Alexandre Mutel |
| `Markdig.Wpf` | 0.5.0.1 | MIT | Copyright © Nicolas Musset 2016-2021 |
| `Microsoft.CodeAnalysis.CSharp.Scripting` | 5.0.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.Extensions.DependencyInjection` | 10.0.7 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.ML.OnnxRuntime` | 1.25.1 | MIT | Copyright (c) Microsoft Corporation |
| `Microsoft.ML.Tokenizers` | 2.0.0 | MIT | Copyright (c) .NET Foundation and Contributors. All rights reserved. |
| `Microsoft.SemanticKernel` | 1.75.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.SemanticKernel.Agents.Core` | 1.75.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.SemanticKernel.Connectors.Google` | 1.75.0-alpha | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.SemanticKernel.Connectors.OpenAI` | 1.75.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.Toolkit.Uwp.Notifications` | 7.1.3 | MIT | Copyright © .NET Foundation and Contributors. All rights reserved. |
| `Microsoft.Web.WebView2` | 1.0.3912.50 | BSD 三条款（随包文本） | Copyright (C) Microsoft Corporation. All rights reserved. |
| `NAudio` | 2.3.0 | MIT | © Mark Heath 2026 |
| `Polly.Extensions` | 8.6.6 | BSD-3-Clause | Copyright (c) 2015-2026, App vNext |
| `QRCoder` | 1.8.0 | MIT | Copyright © 2013-2025 Raffael Herrmann. Copyright © 2024-2025 Shane Krueger. All rights reserved. |
| `QuestPDF` | 2026.2.4 | [QuestPDF 分级许可](https://www.nuget.org/packages/QuestPDF/2026.2.4/License) | Marcin Ziąbek, QuestPDF contributors |
| `System.Drawing.Common` | 10.0.7 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.Management` | 10.0.7 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.Security.Cryptography.ProtectedData` | 10.0.7 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.Speech` | 10.0.7 | MIT | © Microsoft Corporation. All rights reserved. |
| `zxcvbn-core` | 7.0.92 | MIT | Copyright (c) 2012 Dropbox, Inc. Copyright (c) 2020-2021 Tony Richards |

## 主程序间接引用的软件包

| 软件包 | 版本 | 许可 | 版权或署名 |
|---|---|---|---|
| `Azure.AI.OpenAI` | 2.9.0-beta.1 | MIT | © Microsoft Corporation. All rights reserved. |
| `Azure.Core` | 1.51.1 | MIT | © Microsoft Corporation. All rights reserved. |
| `DiffPlex` | 1.9.0 | Apache-2.0 | Matthew Manela |
| `DocumentFormat.OpenXml.Framework` | 3.5.1 | MIT | © Microsoft Corporation. All rights reserved. |
| `Google.Apis` | 1.73.0 | Apache-2.0 | Copyright 2021 Google LLC |
| `Google.Apis.Auth` | 1.73.0 | Apache-2.0 | Copyright 2021 Google LLC |
| `Google.Apis.Core` | 1.73.0 | Apache-2.0 | Copyright 2021 Google LLC |
| `Google.GenAI` | 0.11.0 | Apache-2.0 | Google LLC |
| `Google.Protobuf` | 3.30.2 | BSD-3-Clause | Copyright 2015, Google Inc. |
| `Microsoft.Agents.AI.Abstractions` | 1.0.0-preview.251009.1 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.Bcl.AsyncInterfaces` | 10.0.2 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.Bcl.HashCode` | 1.1.1 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.CodeAnalysis.Analyzers` | 3.11.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.CodeAnalysis.Common` | 5.0.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.CodeAnalysis.CSharp` | 5.0.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.CodeAnalysis.Scripting.Common` | 5.0.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.Extensions.AI` | 10.5.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.Extensions.AI.Abstractions` | 10.5.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.Extensions.AI.OpenAI` | 10.5.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.Extensions.Caching.Abstractions` | 10.0.6 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.Extensions.Configuration.Abstractions` | 10.0.3 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.Extensions.DependencyInjection.Abstractions` | 10.0.7 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.Extensions.Diagnostics.Abstractions` | 10.0.3 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.Extensions.FileProviders.Abstractions` | 10.0.3 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.Extensions.Hosting.Abstractions` | 10.0.3 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.Extensions.Logging.Abstractions` | 10.0.6 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.Extensions.Options` | 10.0.3 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.Extensions.Primitives` | 10.0.6 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.Extensions.VectorData.Abstractions` | 10.1.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.ML.OnnxRuntime.Managed` | 1.25.1 | MIT | Copyright (c) Microsoft Corporation |
| `Microsoft.NETCore.Platforms` | 3.1.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.SemanticKernel.Abstractions` | 1.75.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.SemanticKernel.Agents.Abstractions` | 1.75.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.SemanticKernel.Connectors.AzureOpenAI` | 1.75.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.SemanticKernel.Core` | 1.75.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.Win32.Registry` | 4.7.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `Microsoft.Win32.SystemEvents` | 10.0.7 | MIT | © Microsoft Corporation. All rights reserved. |
| `MimeTypes` | 2.5.2 | Apache-2.0 | Copyright © Kristian Hellang 2024 |
| `NAudio.Asio` | 2.3.0 | MIT | © Mark Heath 2026 |
| `NAudio.Core` | 2.3.0 | MIT | © Mark Heath 2026 |
| `NAudio.Midi` | 2.3.0 | MIT | © Mark Heath 2026 |
| `NAudio.Wasapi` | 2.3.0 | MIT | © Mark Heath 2026 |
| `NAudio.WinForms` | 2.3.0 | MIT | © Mark Heath 2026 |
| `NAudio.WinMM` | 2.3.0 | MIT | © Mark Heath 2023 |
| `Newtonsoft.Json` | 13.0.4 | MIT | Copyright (c) 2007 James Newton-King；Copyright © James Newton-King 2008 |
| `OpenAI` | 2.10.0 | MIT | Copyright (c) 2026 OpenAI (https://openai.com) |
| `Polly.Core` | 8.6.6 | BSD-3-Clause | Copyright (c) 2015-2026, App vNext |
| `System.ClientModel` | 1.10.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.CodeDom` | 10.0.7 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.Collections.Immutable` | 9.0.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.Diagnostics.DiagnosticSource` | 10.0.6 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.IO.Packaging` | 8.0.1 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.IO.Pipelines` | 10.0.6 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.Linq.AsyncEnumerable` | 10.0.4 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.Memory` | 4.5.5 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.Memory.Data` | 10.0.3 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.Net.ServerSentEvents` | 10.0.2 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.Numerics.Tensors` | 10.0.6 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.Reflection.Emit` | 4.7.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.Reflection.Metadata` | 9.0.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.Security.AccessControl` | 4.7.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.Security.Principal.Windows` | 4.7.0 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.Text.Encodings.Web` | 10.0.6 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.Text.Json` | 10.0.6 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.Threading.Channels` | 10.0.6 | MIT | © Microsoft Corporation. All rights reserved. |
| `System.ValueTuple` | 4.5.0 | MIT | © Microsoft Corporation. All rights reserved. |

## 再分发说明

- **QuestPDF**：本项目直接引用该组件。请按 2026.2.4 版随包的 [PackageLicense.md](https://www.nuget.org/packages/QuestPDF/2026.2.4/License) 核实 Community MIT 资格或所需的 Professional、Enterprise 许可。源码公开本身不能证明使用者具备免费授权资格。请一并保留适用的 `ExternalDependencyLicenses` 和随附字体声明。
- **WebView2**：下文列出 SDK 包许可和 `NOTICE.txt` 所列两项附加声明。另行分发 Microsoft Edge WebView2 Runtime 时，应遵守该运行时的发行条款。
- **运行时及原生组件**：发布时请核对实际包含的二进制文件，保留适用的许可和上游通知，包括 .NET、Windows Community Toolkit、ML.NET 和 ONNX Runtime 随包的 `ThirdPartyNotices.txt`、`THIRD-PARTY-NOTICES.TXT` 等。软件包级清单不替代内含材料的独立许可或源码提供义务。
- **修改与分发**：保留所含材料的署名、版权、免责声明和适用许可。修改受 Apache-2.0 许可的文件时，按其要求标明变更，并保留上游适用的 `NOTICE` 声明。请先核实来源及再分发权限，再发布含模型、数据或图标的源码及程序包。

## MIT 许可

以下条款与各项相应的版权声明共同适用。部分 .NET 包还附有以下版权声明：Copyright (c) .NET Foundation and Contributors. All rights reserved. `zxcvbn-core` 所附许可另列 Copyright (c) 2012 Dropbox, Inc. 和 Copyright (c) 2020 Tony Richards。

```text
MIT License

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## BSD 两条款许可 · Markdig

```text
Copyright (c) Alexandre Mutel

Redistribution and use in source and binary forms, with or without modification,
are permitted provided that the following conditions are met:

1. Redistributions of source code must retain the above copyright notice, this
   list of conditions and the following disclaimer.
2. Redistributions in binary form must reproduce the above copyright notice,
   this list of conditions and the following disclaimer in the documentation
   and/or other materials provided with the distribution.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS"
AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE
IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT HOLDER OR CONTRIBUTORS BE LIABLE
FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL
DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR
SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER
CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY,
OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE
OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
```

## BSD 三条款许可

### Polly.Core 与 Polly.Extensions

```text
BSD 3-Clause License

Copyright (c) 2015-2025, App vNext

Redistribution and use in source and binary forms, with or without
modification, are permitted provided that the following conditions are met:

1. Redistributions of source code must retain the above copyright notice, this
   list of conditions and the following disclaimer.

2. Redistributions in binary form must reproduce the above copyright notice,
   this list of conditions and the following disclaimer in the documentation
   and/or other materials provided with the distribution.

3. Neither the name of the copyright holder nor the names of its
   contributors may be used to endorse or promote products derived from
   this software without specific prior written permission.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS"
AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE
IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT HOLDER OR CONTRIBUTORS BE LIABLE
FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL
DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR
SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER
CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY,
OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE
OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
```

### Google.Protobuf

```text
Copyright 2008 Google Inc.  All rights reserved.

Redistribution and use in source and binary forms, with or without
modification, are permitted provided that the following conditions are
met:

    * Redistributions of source code must retain the above copyright
notice, this list of conditions and the following disclaimer.
    * Redistributions in binary form must reproduce the above
copyright notice, this list of conditions and the following disclaimer
in the documentation and/or other materials provided with the
distribution.
    * Neither the name of Google Inc. nor the names of its
contributors may be used to endorse or promote products derived from
this software without specific prior written permission.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS
"AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT
LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR
A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT
OWNER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL,
SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT
LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE,
DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY
THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT
(INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE
OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.

Code generated by the Protocol Buffer compiler is owned by the owner
of the input file used when generating it.  This code is not
standalone and requires a support library to be linked with it.  This
support library is itself covered by the above license.
```

### Microsoft.Web.WebView2

```text
Copyright (C) Microsoft Corporation. All rights reserved.

Redistribution and use in source and binary forms, with or without
modification, are permitted provided that the following conditions are
met:

   * Redistributions of source code must retain the above copyright
notice, this list of conditions and the following disclaimer.
   * Redistributions in binary form must reproduce the above
copyright notice, this list of conditions and the following disclaimer
in the documentation and/or other materials provided with the
distribution.
   * The name of Microsoft Corporation, or the names of its contributors
may not be used to endorse or promote products derived from this
software without specific prior written permission.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS
"AS IS" AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT
LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR
A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT
OWNER OR CONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL,
SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT
LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE,
DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY
THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT
(INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE
OF THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
```

### WebView2 附带的 Antlr3.Runtime 3.5.2-rc1 与 StringTemplate4 4.0.9-rc1

```text
[The "BSD license"]
Copyright (c) 2011 The ANTLR Project
All rights reserved.

Redistribution and use in source and binary forms, with or without
modification, are permitted provided that the following conditions
are met:

 1. Redistributions of source code must retain the above copyright
    notice, this list of conditions and the following disclaimer.
 2. Redistributions in binary form must reproduce the above copyright
    notice, this list of conditions and the following disclaimer in the
    documentation and/or other materials provided with the distribution.
 3. Neither the name of the copyright holder nor the names of its
    contributors may be used to endorse or promote products derived from
    this software without specific prior written permission.

THIS SOFTWARE IS PROVIDED BY THE AUTHOR ``AS IS'' AND ANY EXPRESS OR
IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES
OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE DISCLAIMED.
IN NO EVENT SHALL THE AUTHOR BE LIABLE FOR ANY DIRECT, INDIRECT,
INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES (INCLUDING, BUT
NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES; LOSS OF USE,
DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON ANY
THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT
(INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF
THIS SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
```

## SIL 开放字体许可 1.1 · Lato

```text
Copyright (c) 2010-2014 by tyPoland Lukasz Dziedzic (team@latofonts.com) with Reserved Font Name "Lato"

This Font Software is licensed under the SIL Open Font License, Version 1.1.
This license is copied below, and is also available with a FAQ at:
http://scripts.sil.org/OFL

-----------------------------------------------------------
SIL OPEN FONT LICENSE Version 1.1 - 26 February 2007
-----------------------------------------------------------

PREAMBLE
The goals of the Open Font License (OFL) are to stimulate worldwide
development of collaborative font projects, to support the font creation
efforts of academic and linguistic communities, and to provide a free and
open framework in which fonts may be shared and improved in partnership
with others.

The OFL allows the licensed fonts to be used, studied, modified and
redistributed freely as long as they are not sold by themselves. The
fonts, including any derivative works, can be bundled, embedded,
redistributed and/or sold with any software provided that any reserved
names are not used by derivative works. The fonts and derivatives,
however, cannot be released under any other type of license. The
requirement for fonts to remain under this license does not apply
to any document created using the fonts or their derivatives.

DEFINITIONS
"Font Software" refers to the set of files released by the Copyright
Holder(s) under this license and clearly marked as such. This may
include source files, build scripts and documentation.

"Reserved Font Name" refers to any names specified as such after the
copyright statement(s).

"Original Version" refers to the collection of Font Software components as
distributed by the Copyright Holder(s).

"Modified Version" refers to any derivative made by adding to, deleting,
or substituting -- in part or in whole -- any of the components of the
Original Version, by changing formats or by porting the Font Software to a
new environment.

"Author" refers to any designer, engineer, programmer, technical
writer or other person who contributed to the Font Software.

PERMISSION & CONDITIONS
Permission is hereby granted, free of charge, to any person obtaining
a copy of the Font Software, to use, study, copy, merge, embed, modify,
redistribute, and sell modified and unmodified copies of the Font
Software, subject to the following conditions:

1) Neither the Font Software nor any of its individual components,
in Original or Modified Versions, may be sold by itself.

2) Original or Modified Versions of the Font Software may be bundled,
redistributed and/or sold with any software, provided that each copy
contains the above copyright notice and this license. These can be
included either as stand-alone text files, human-readable headers or
in the appropriate machine-readable metadata fields within text or
binary files as long as those fields can be easily viewed by the user.

3) No Modified Version of the Font Software may use the Reserved Font
Name(s) unless explicit written permission is granted by the corresponding
Copyright Holder. This restriction only applies to the primary font name as
presented to the users.

4) The name(s) of the Copyright Holder(s) or the Author(s) of the Font
Software shall not be used to promote, endorse or advertise any
Modified Version, except to acknowledge the contribution(s) of the
Copyright Holder(s) and the Author(s) or with their explicit written
permission.

5) The Font Software, modified or unmodified, in part or in whole,
must be distributed entirely under this license, and must not be
distributed under any other license. The requirement for fonts to
remain under this license does not apply to any document created
using the Font Software.

TERMINATION
This license becomes null and void if any of the above conditions are
not met.

DISCLAIMER
THE FONT SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND,
EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO ANY WARRANTIES OF
MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT
OF COPYRIGHT, PATENT, TRADEMARK, OR OTHER RIGHT. IN NO EVENT SHALL THE
COPYRIGHT HOLDER BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY,
INCLUDING ANY GENERAL, SPECIAL, INDIRECT, INCIDENTAL, OR CONSEQUENTIAL
DAMAGES, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING
FROM, OUT OF THE USE OR INABILITY TO USE THE FONT SOFTWARE OR FROM
OTHER DEALINGS IN THE FONT SOFTWARE.
```

## Apache 许可 2.0

```text
                                 Apache License
                           Version 2.0, January 2004
                        http://www.apache.org/licenses/

   TERMS AND CONDITIONS FOR USE, REPRODUCTION, AND DISTRIBUTION

   1. Definitions.

      "License" shall mean the terms and conditions for use, reproduction,
      and distribution as defined by Sections 1 through 9 of this document.

      "Licensor" shall mean the copyright owner or entity authorized by
      the copyright owner that is granting the License.

      "Legal Entity" shall mean the union of the acting entity and all
      other entities that control, are controlled by, or are under common
      control with that entity. For the purposes of this definition,
      "control" means (i) the power, direct or indirect, to cause the
      direction or management of such entity, whether by contract or
      otherwise, or (ii) ownership of fifty percent (50%) or more of the
      outstanding shares, or (iii) beneficial ownership of such entity.

      "You" (or "Your") shall mean an individual or Legal Entity
      exercising permissions granted by this License.

      "Source" form shall mean the preferred form for making modifications,
      including but not limited to software source code, documentation
      source, and configuration files.

      "Object" form shall mean any form resulting from mechanical
      transformation or translation of a Source form, including but
      not limited to compiled object code, generated documentation,
      and conversions to other media types.

      "Work" shall mean the work of authorship, whether in Source or
      Object form, made available under the License, as indicated by a
      copyright notice that is included in or attached to the work
      (an example is provided in the Appendix below).

      "Derivative Works" shall mean any work, whether in Source or Object
      form, that is based on (or derived from) the Work and for which the
      editorial revisions, annotations, elaborations, or other modifications
      represent, as a whole, an original work of authorship. For the purposes
      of this License, Derivative Works shall not include works that remain
      separable from, or merely link (or bind by name) to the interfaces of,
      the Work and Derivative Works thereof.

      "Contribution" shall mean any work of authorship, including
      the original version of the Work and any modifications or additions
      to that Work or Derivative Works thereof, that is intentionally
      submitted to Licensor for inclusion in the Work by the copyright owner
      or by an individual or Legal Entity authorized to submit on behalf of
      the copyright owner. For the purposes of this definition, "submitted"
      means any form of electronic, verbal, or written communication sent
      to the Licensor or its representatives, including but not limited to
      communication on electronic mailing lists, source code control systems,
      and issue tracking systems that are managed by, or on behalf of, the
      Licensor for the purpose of discussing and improving the Work, but
      excluding communication that is conspicuously marked or otherwise
      designated in writing by the copyright owner as "Not a Contribution."

      "Contributor" shall mean Licensor and any individual or Legal Entity
      on behalf of whom a Contribution has been received by Licensor and
      subsequently incorporated within the Work.

   2. Grant of Copyright License. Subject to the terms and conditions of
      this License, each Contributor hereby grants to You a perpetual,
      worldwide, non-exclusive, no-charge, royalty-free, irrevocable
      copyright license to reproduce, prepare Derivative Works of,
      publicly display, publicly perform, sublicense, and distribute the
      Work and such Derivative Works in Source or Object form.

   3. Grant of Patent License. Subject to the terms and conditions of
      this License, each Contributor hereby grants to You a perpetual,
      worldwide, non-exclusive, no-charge, royalty-free, irrevocable
      (except as stated in this section) patent license to make, have made,
      use, offer to sell, sell, import, and otherwise transfer the Work,
      where such license applies only to those patent claims licensable
      by such Contributor that are necessarily infringed by their
      Contribution(s) alone or by combination of their Contribution(s)
      with the Work to which such Contribution(s) was submitted. If You
      institute patent litigation against any entity (including a
      cross-claim or counterclaim in a lawsuit) alleging that the Work
      or a Contribution incorporated within the Work constitutes direct
      or contributory patent infringement, then any patent licenses
      granted to You under this License for that Work shall terminate
      as of the date such litigation is filed.

   4. Redistribution. You may reproduce and distribute copies of the
      Work or Derivative Works thereof in any medium, with or without
      modifications, and in Source or Object form, provided that You
      meet the following conditions:

      (a) You must give any other recipients of the Work or
          Derivative Works a copy of this License; and

      (b) You must cause any modified files to carry prominent notices
          stating that You changed the files; and

      (c) You must retain, in the Source form of any Derivative Works
          that You distribute, all copyright, patent, trademark, and
          attribution notices from the Source form of the Work,
          excluding those notices that do not pertain to any part of
          the Derivative Works; and

      (d) If the Work includes a "NOTICE" text file as part of its
          distribution, then any Derivative Works that You distribute must
          include a readable copy of the attribution notices contained
          within such NOTICE file, excluding those notices that do not
          pertain to any part of the Derivative Works, in at least one
          of the following places: within a NOTICE text file distributed
          as part of the Derivative Works; within the Source form or
          documentation, if provided along with the Derivative Works; or,
          within a display generated by the Derivative Works, if and
          wherever such third-party notices normally appear. The contents
          of the NOTICE file are for informational purposes only and
          do not modify the License. You may add Your own attribution
          notices within Derivative Works that You distribute, alongside
          or as an addendum to the NOTICE text from the Work, provided
          that such additional attribution notices cannot be construed
          as modifying the License.

      You may add Your own copyright statement to Your modifications and
      may provide additional or different license terms and conditions
      for use, reproduction, or distribution of Your modifications, or
      for any such Derivative Works as a whole, provided Your use,
      reproduction, and distribution of the Work otherwise complies with
      the conditions stated in this License.

   5. Submission of Contributions. Unless You explicitly state otherwise,
      any Contribution intentionally submitted for inclusion in the Work
      by You to the Licensor shall be under the terms and conditions of
      this License, without any additional terms or conditions.
      Notwithstanding the above, nothing herein shall supersede or modify
      the terms of any separate license agreement you may have executed
      with Licensor regarding such Contributions.

   6. Trademarks. This License does not grant permission to use the trade
      names, trademarks, service marks, or product names of the Licensor,
      except as required for reasonable and customary use in describing the
      origin of the Work and reproducing the content of the NOTICE file.

   7. Disclaimer of Warranty. Unless required by applicable law or
      agreed to in writing, Licensor provides the Work (and each
      Contributor provides its Contributions) on an "AS IS" BASIS,
      WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or
      implied, including, without limitation, any warranties or conditions
      of TITLE, NON-INFRINGEMENT, MERCHANTABILITY, or FITNESS FOR A
      PARTICULAR PURPOSE. You are solely responsible for determining the
      appropriateness of using or redistributing the Work and assume any
      risks associated with Your exercise of permissions under this License.

   8. Limitation of Liability. In no event and under no legal theory,
      whether in tort (including negligence), contract, or otherwise,
      unless required by applicable law (such as deliberate and grossly
      negligent acts) or agreed to in writing, shall any Contributor be
      liable to You for damages, including any direct, indirect, special,
      incidental, or consequential damages of any character arising as a
      result of this License or out of the use or inability to use the
      Work (including but not limited to damages for loss of goodwill,
      work stoppage, computer failure or malfunction, or any and all
      other commercial damages or losses), even if such Contributor
      has been advised of the possibility of such damages.

   9. Accepting Warranty or Additional Liability. While redistributing
      the Work or Derivative Works thereof, You may choose to offer,
      and charge a fee for, acceptance of support, warranty, indemnity,
      or other liability obligations and/or rights consistent with this
      License. However, in accepting such obligations, You may act only
      on Your own behalf and on Your sole responsibility, not on behalf
      of any other Contributor, and only if You agree to indemnify,
      defend, and hold each Contributor harmless for any liability
      incurred by, or claims asserted against, such Contributor by reason
      of your accepting any such warranty or additional liability.

   END OF TERMS AND CONDITIONS

   APPENDIX: How to apply the Apache License to your work.

      To apply the Apache License to your work, attach the following
      boilerplate notice, with the fields enclosed by brackets "[]"
      replaced with your own identifying information. (Don't include
      the brackets!)  The text should be enclosed in the appropriate
      comment syntax for the file format. We also recommend that a
      file or class name and description of purpose be included on the
      same "printed page" as the copyright notice for easier
      identification within third-party archives.

   Copyright [yyyy] [name of copyright owner]

   Licensed under the Apache License, Version 2.0 (the "License");
   you may not use this file except in compliance with the License.
   You may obtain a copy of the License at

       http://www.apache.org/licenses/LICENSE-2.0

   Unless required by applicable law or agreed to in writing, software
   distributed under the License is distributed on an "AS IS" BASIS,
   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
   See the License for the specific language governing permissions and
   limitations under the License.
```
