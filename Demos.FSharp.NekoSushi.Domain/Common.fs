namespace Demos.FSharp.NekoSushi.Domain

open System

module OperationTime =
    let minH = 9
    let maxH = 20
    
    let days = [
        DayOfWeek.Tuesday
        DayOfWeek.Wednesday
        DayOfWeek.Thursday
        DayOfWeek.Friday
        DayOfWeek.Saturday
        DayOfWeek.Sunday
    ]
    
    let isOutsideBusinessHours (date: DateTime) =
        date.Hour < minH || date.Hour > maxH
        
    let isOpenOnDate (date: DateOnly) =
        match date with
        | date when days |> List.exists (fun d -> d = date.DayOfWeek) -> true
        | _ -> false
    
    let isOpen (date: DateTime) =
        match date with
        | date when date.Date |> DateOnly.FromDateTime |> isOpenOnDate -> true
        | date when date |> isOutsideBusinessHours -> false
        | _ -> true
        
    let canReserve (date: DateTime) = date |> isOpen && date.Hour <= (maxH - 1)