module Demos.FSharp.NekoSushi.Domain.Test.DomainReservationTests

open System
open Demos.FSharp.NekoSushi.Domain
open Xunit
open FsUnit.Xunit
open Utils

[<Fact>]
let ``makes reservation when enough capacity is available for the chosen timeslot at a date`` () =
    let tables: Table list = [
        {
            Id = TableId.create (Guid.NewGuid ()) |> Result.get
            Capacity = 4uy |> TableCapacity.create |> Result.get
        }
        {
            Id = TableId.create (Guid.NewGuid ()) |> Result.get
            Capacity = 4uy |> TableCapacity.create |> Result.get
        }
    ]
    let reservations: Reservation list = [
        {
            Request = {
                Submitter = { Name = "Rogers" |> Name.create |> Result.get ; PhoneNumber = "123456" |> PhoneNumber.create |> Result.get }
                PartySize = 3uy |> ReservationPartySize.create |> Result.get
                TimeSlot = 10 |> ReservationTimeSlot.create |> Result.get
                Date = DateOnly (2026, 6, 30) |> ReservationDate.create |> Result.get
                Notes = ReservationNotes ""
            }
            Tables = [ tables |> List.head ]
        }
    ]
    let now = DateTime (2026, 6, 29, 10, 10, 10)
    
    let rres =
        {
            Submitter = { Name = "Spencer" |> Name.create |> Result.get ; PhoneNumber = "234567" |> PhoneNumber.create |> Result.get }
            PartySize = 4uy |> ReservationPartySize.create |> Result.get
            TimeSlot = 10 |> ReservationTimeSlot.create |> Result.get
            Date = DateOnly (2026, 06, 30) |> ReservationDate.create |> Result.get
            Notes = ReservationNotes ""
        }
        |> Reservation.make now reservations tables
    match rres with
    | Ok res ->
        res.Tables |> List.length |> should equal 1
        res.Tables |> List.head |> _.Id |> should equal tables[1].Id
        res.Submitter |> _.Name |> Name.value |> should equal "Spencer"
    | Error e -> failwithf $"Expected OK but was error '{e}'."
    
[<Fact>]
let ``does not make reservation when not enough capacity is available for the chosen timeslot at a date`` () =
    let tables: Table list = [
        {
            Id = TableId.create (Guid.NewGuid ()) |> Result.get
            Capacity = 4uy |> TableCapacity.create |> Result.get
        }
        {
            Id = TableId.create (Guid.NewGuid ()) |> Result.get
            Capacity = 4uy |> TableCapacity.create |> Result.get
        }
    ]
    let reservations: Reservation list = [
        {
            Request = {
                Submitter = { Name = "Rogers" |> Name.create |> Result.get ; PhoneNumber = "123456" |> PhoneNumber.create |> Result.get }
                PartySize = 3uy |> ReservationPartySize.create |> Result.get
                TimeSlot = 10 |> ReservationTimeSlot.create |> Result.get
                Date = DateOnly (2026, 6, 30) |> ReservationDate.create |> Result.get
                Notes = ReservationNotes ""
            }
            Tables = [ tables |> List.head ]
        }
    ]
    let now = DateTime (2026, 6, 29, 10, 10, 10)
    
    let rres =
        {
            Submitter = { Name = "Spencer" |> Name.create |> Result.get ; PhoneNumber = "234567" |> PhoneNumber.create |> Result.get }
            PartySize = 5uy |> ReservationPartySize.create |> Result.get
            TimeSlot = 10 |> ReservationTimeSlot.create |> Result.get
            Date = DateOnly (2026, 06, 30) |> ReservationDate.create |> Result.get
            Notes = ReservationNotes ""
        }
        |> Reservation.make now reservations tables
    match rres with
    | Ok res -> failwithf $"Expected to fail but got OK '%A{res}'"
    | Error e ->
        e |> should haveSubstring "capacity"