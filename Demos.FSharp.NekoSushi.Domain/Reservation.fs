namespace Demos.FSharp.NekoSushi.Domain

open System
open System.Text.RegularExpressions
open Demos.FSharp.NekoSushi.Common

// Guest

type Name = private Name of string

module Name =
    let create = String.elevateNotNullOrWhiteSpace Name "Name"
        
    let value (Name nameRaw) = nameRaw
    
type PhoneNumber = private PhoneNumber of string

module PhoneNumber =
    let create (phoneNumberRaw: string) =
        match phoneNumberRaw with
        | phoneNumberRaw when Regex.IsMatch (phoneNumberRaw, @"\d{6}") -> Ok (PhoneNumber phoneNumberRaw)
        | _ -> Error $"'{phoneNumberRaw}' is not a valid phone number."
        
    let value (PhoneNumber phn) = phn

type Submitter = {
    Name: Name
    PhoneNumber: PhoneNumber
}

// Table

type TableCapacity = private TableCapacity of byte

module TableCapacity =
    let create capacityRaw =
        if (capacityRaw < 1uy) then
            Error "Table capacity cannot be less than 1."
        else
            Ok (TableCapacity capacityRaw)
            
    let value (TableCapacity tc) = tc
    
type TableId = private TableId of Guid

module TableId =
    let create =
        function | g when g = Guid.Empty -> Error "TableId cannot be empty" | g -> Ok (TableId g)
        
    let value (TableId id) = id
    
type Table = { Id: TableId ; Capacity: TableCapacity }

// Reservation
    
type ReservationTimeSlot = private { From: int ; To: int }

module ReservationTimeSlot =
    let all = [ OperationTime.minH .. OperationTime.maxH ] |> List.map (fun h -> { From = h ; To = h + 1 })
    
    let create (from: int) : Result<ReservationTimeSlot, string> =
        if (from < OperationTime.minH || from > OperationTime.maxH) then
            Error $"Valid reservation time range from {OperationTime.minH}:00 to {OperationTime.maxH}:00."
        else
            Ok { From = from ; To = (from + 1)  }
            
type ReservationPartySize = private ReservationPartySize of byte
with
    member this.Value =
        let (ReservationPartySize c) = this
        c

module ReservationPartySize =
    let create = Byte.elevateStrictlyPositive ReservationPartySize "ReservationPartySize"
    
type ReservationNotes = ReservationNotes of string

type ReservationDate = private ReservationDate of DateOnly
with
    member this.Value
        with get () =
            let (ReservationDate d) = this
            d

module ReservationDate =
    let create dateRaw =
        if not (OperationTime.isOpenOnDate dateRaw) then
            Error "The reservation date cannot be outside business hours."
        else
            Ok (ReservationDate dateRaw)
            
    let value (ReservationDate d) = d
    
type ReservationRequest = {
    Submitter: Submitter
    Date: ReservationDate
    TimeSlot: ReservationTimeSlot
    PartySize: ReservationPartySize
    Notes: ReservationNotes
}
with
    member this.StartTime
        with get () =
            let dateOnly = this.Date.Value
            let timeOnly = TimeOnly this.TimeSlot.From
            DateTime(dateOnly, timeOnly)
            
type Reservation =
    {
        Request: ReservationRequest
        Tables: Table list
    }
with
    member this.Submitter = this.Request.Submitter
    member this.Date = this.Request.Date
    member this.TimeSlot = this.Request.TimeSlot
    member this.PartySize = this.Request.PartySize
    member this.Notes = this.Request.Notes
    
module Reservation =
    let private pickTables (tables: Table list) (partySize: ReservationPartySize) =
        let sorted = tables |> List.sortByDescending _.Capacity

        let rec pickTables remaining available chosen =
            if (remaining <= 0uy) then
                List.rev chosen |> Ok
            else
                match available with
                | [] -> Error $"Cannot make {partySize.Value} guests: not enough capacity."
                | best :: rest ->
                    let cap = best.Capacity |> TableCapacity.value
                    pickTables (remaining - cap) rest (best :: chosen)
                
        pickTables partySize.Value sorted []

    let make (now: DateTime) (reservationsForDate: Reservation list) (tables: Table list) (req: ReservationRequest) =
        if (req.StartTime |> OperationTime.canReserve |> not) then
            Error "Date is not available for reservation as it is outside of operation time."
        else if (now > req.StartTime.AddHours(-1)) then
            Error "Reservation cannot be made less than 1h before the chosen time slot."
        else
            let occupiedTables =
                reservationsForDate
                |> List.filter (fun r -> r.Date = req.Date && r.TimeSlot = req.TimeSlot)
                |> List.collect _.Tables
            let availableTables = tables |> List.except occupiedTables
            
            pickTables availableTables req.PartySize
            |> Result.map (fun ts -> { Request = req ; Tables = ts })