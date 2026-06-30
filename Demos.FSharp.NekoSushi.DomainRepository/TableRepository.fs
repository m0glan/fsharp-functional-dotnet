namespace Demos.FSharp.NekoSushi.DomainRepository

open Microsoft.Data.SqlClient
open Demos.FSharp.NekoSushi.Domain

module TableRepository =
    let getAll (getSqlConnection: unit -> SqlConnection): Async<Result<Table list, string>> =
        [] |> Ok |> async.Return