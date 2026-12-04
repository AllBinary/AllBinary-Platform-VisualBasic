' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class TimeTypeUtil
        Public f_NIGHT As String
        Public f_DAY As String
        Public Shared f_instance As TimeTypeUtil

        Shared Sub New()
            TimeTypeUtil.f_instance = New TimeTypeUtil()
        End Sub

        Public Sub New()
            Me.jfields_TimeTypeUtil()
        End Sub

        Private Sub jfields_TimeTypeUtil()
            Me.f_NIGHT = "Night"
            Me.f_DAY = "Day"
        End Sub
    

        Public Shared Overloads Function getInstance() As TimeTypeUtil
        Return TimeTypeUtil.f_instance
        End Function
    

        Public Overridable Overloads Function isNight() As Boolean
        Dim hoursOfDay As Integer = Me.getHourOfDay()
        Return (hoursOfDay < 6) OrElse (hoursOfDay > 18)
        End Function
    

        Public Overridable Overloads Function getHourOfDay() As Integer
        Dim calendar_ As Calendar = Calendar.getInstance()
        Return calendar_.[get](Calendar.f_HOUR_OF_DAY)
        End Function
    

        Public Overridable Overloads Function getNightOrDay() As String
        Return If(Me.isNight(), Me.f_NIGHT, Me.f_DAY)
        End Function
    

        Public Overridable Overloads Function getHourOfDay(ByVal timeInMillis As Long) As Integer
        Dim calendar_ As Calendar = Calendar.getInstance()
        calendar_.setTimeInMillis(timeInMillis)
        Return calendar_.[get](Calendar.f_HOUR_OF_DAY)
        End Function
    

        Public Overridable Overloads Function isNight(ByVal timeInMillis As Long) As Boolean
        Dim hoursOfDay As Integer = Me.getHourOfDay(timeInMillis)
        Return (hoursOfDay < 6) OrElse (hoursOfDay > 18)
        End Function
    

        Public Overridable Overloads Function getNightOrDay(ByVal timeInMillis As Long) As String
        Return If(Me.isNight(timeInMillis), Me.f_NIGHT, Me.f_DAY)
        End Function
    End Class

End Namespace

