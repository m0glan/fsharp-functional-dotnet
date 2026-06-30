namespace Demos.FSharp.NekoSushi.Facade

open System
open System.Threading.Tasks
open Demos.FSharp.NekoSushi.Common.Sql
open Demos.FSharp.Reservation.Common
open Demos.FSharp.NekoSushi
open Demos.FSharp.NekoSushi.Common
open Demos.FSharp.NekoSushi.DomainRepository

type Submitter = { Name : string ; PhoneNumber : string }

type ReservationRequest = {
    Submitter: Submitter
    Date: DateOnly
    TimeSlot: int
    PartySize: byte
    Notes: string
}

type ReservationException (errMsg: string, ex) =
    inherit Exception (errMsg, ex)

type IReservationService =
    abstract member MakeReservationAsync: ReservationRequest -> Task
    
type ReservationService (dtProvider: IDateTimeProvider, sqlConnectionFactory: ISqlConnectionFactory) =
    let mapDomainReq (req: ReservationRequest): Result<Domain.ReservationRequest, string> =
        result {
            let! name = req.Submitter.Name |> Domain.Name.create
            let! phoneNumber = req.Submitter.PhoneNumber |> Domain.PhoneNumber.create
            let submitter: Domain.Submitter = { Name = name ; PhoneNumber = phoneNumber }
            
            let! date = req.Date |> Domain.ReservationDate.create
            let! timeSlot = req.TimeSlot |> Domain.ReservationTimeSlot.create
            let! partySize = req.PartySize |> Domain.ReservationPartySize.create
            let notes = req.Notes |> Domain.ReservationNotes
            
            let req: Domain.ReservationRequest = {
                Submitter = submitter
                Date = date
                TimeSlot = timeSlot
                PartySize = partySize
                Notes = notes
            }
            return req
        }
    
    interface IReservationService with
        member _.MakeReservationAsync (req: ReservationRequest) =
            asyncResult {
                try
                    let! domainReq = mapDomainReq req |> async.Return
                    
                    let now = dtProvider.Now
                    let! tables = TableRepository.getAll sqlConnectionFactory.Get
                    let! reservations = ReservationRepository.getForDate sqlConnectionFactory.Get domainReq.Date
                    let! newReservation = Domain.Reservation.make now reservations tables domainReq |> async.Return
                    
                    do! ReservationRepository.submit sqlConnectionFactory.Get newReservation
                with
                | ex ->
                    ReservationException("Something went wrong trying to create the reservation. See inner exceptions for details.", ex)
                    |> raise
            } |> AsyncResult.mapError (fun err -> ReservationException (err, null) |> raise) |> Async.StartAsTask :> Task