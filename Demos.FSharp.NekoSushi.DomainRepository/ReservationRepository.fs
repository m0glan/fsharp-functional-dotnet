namespace Demos.FSharp.NekoSushi.DomainRepository

open Demos.FSharp.NekoSushi.Domain
open Microsoft.Data.SqlClient

module ReservationRepository =
    let getForDate (getSqlConnection: unit -> SqlConnection) (date: ReservationDate) : Async<Result<Reservation list, string>> =
        [] |> Ok |> async.Return
        
    let submit (getSqlConnection: unit -> SqlConnection) (reservation: Reservation) =
        () |> Ok |> async.Return