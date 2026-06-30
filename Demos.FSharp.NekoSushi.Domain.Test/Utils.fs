module Demos.FSharp.NekoSushi.Domain.Test.Utils

module Result =
    let get = function | Ok x -> x | Error msg -> raise (exn msg)
