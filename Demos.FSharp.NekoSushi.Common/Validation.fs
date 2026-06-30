[<AutoOpen>]
module Demos.FSharp.NekoSushi.Common.Validation

open System

module String =
    let elevateNotNullOrWhiteSpace<'TElevated> (elevate: string -> 'TElevated) (elevatedTypeName: string) s =
        match s with
        | s when s |> String.IsNullOrWhiteSpace -> Error $"'{s}' is not a valid {elevatedTypeName}."
        | _ -> Ok (elevate s)
        
module Byte =
    let elevateStrictlyPositive<'TElevated> (elevate: byte -> 'TElevated) (elevateTypeName: string) n =
        match n with
        | n when n < 1uy -> Error $"{elevateTypeName} must be greater than 1 (actual {n})."
        | _ -> Ok (elevate n)