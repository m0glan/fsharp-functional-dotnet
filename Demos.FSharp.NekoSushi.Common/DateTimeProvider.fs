namespace Demos.FSharp.Reservation.Common

type IDateTimeProvider =
    abstract member Now : System.DateTime
    
type DateTimeProvider() =
    interface IDateTimeProvider with
        member _.Now = System.DateTime.Now