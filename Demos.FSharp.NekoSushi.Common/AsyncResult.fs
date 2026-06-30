namespace Demos.FSharp.Reservation.Common

type AsyncResult<'T, 'E> = Async<Result<'T, 'E>>

module AsyncResult =
    let mapError f x =
        async {
            let! r = x
            
            match r with
            | Ok x -> return Ok x
            | Error e -> return Error (f e)
        }

type AsyncResultBuilder() =
    member _.Return(value: 'T) : AsyncResult<'T, 'E> =
        async { return Ok value }

    member _.ReturnFrom(asyncResult: AsyncResult<'T, 'E>) : AsyncResult<'T, 'E> =
        asyncResult

    member _.Bind(asyncResult: AsyncResult<'T, 'E>, f: 'T -> AsyncResult<'U, 'E>) : AsyncResult<'U, 'E> =
        async {
            match! asyncResult with
            | Ok value -> return! f value
            | Error e  -> return Error e
        }

    member _.Zero() : AsyncResult<unit, 'E> =
        async { return Ok () }

    member _.Delay(f: unit -> AsyncResult<'T, 'E>) : AsyncResult<'T, 'E> =
        async { return! f () }

    member this.Combine(a: AsyncResult<unit, 'E>, b: AsyncResult<'T, 'E>) : AsyncResult<'T, 'E> =
        this.Bind(a, fun () -> b)

    member _.TryWith(body: AsyncResult<'T, 'E>, handler: exn -> AsyncResult<'T, 'E>) : AsyncResult<'T, 'E> =
        async {
            try return! body
            with ex -> return! handler ex
        }

    member _.TryFinally(body: AsyncResult<'T, 'E>, compensation: unit -> unit) : AsyncResult<'T, 'E> =
        async {
            try return! body
            finally compensation ()
        }

    member _.Using(resource: 'R when 'R :> System.IDisposable, body: 'R -> AsyncResult<'T, 'E>) : AsyncResult<'T, 'E> =
        async {
            use r = resource
            return! body r
        }

[<AutoOpen>]
module AsyncResultBuilder =
    let asyncResult = AsyncResultBuilder()

