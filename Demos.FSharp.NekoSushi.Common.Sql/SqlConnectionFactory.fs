namespace Demos.FSharp.NekoSushi.Common.Sql

open Microsoft.Data.SqlClient

type ISqlConnectionFactory =
    abstract member Get: unit -> SqlConnection