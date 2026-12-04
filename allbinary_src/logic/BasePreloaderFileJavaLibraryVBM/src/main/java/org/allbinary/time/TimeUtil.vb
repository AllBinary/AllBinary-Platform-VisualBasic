' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class TimeUtil
        Public Shared f_instance As TimeUtil
        Public Shared f_calendar As Calendar

        Shared Sub New()
            TimeUtil.f_instance = New TimeUtil()
            TimeUtil.f_calendar = Calendar.getInstance()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As TimeUtil
        Return TimeUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub setCalendar(ByVal calendar_ As Calendar, ByVal yearString As String, ByVal monthString As String, ByVal dayString As String, ByVal hourString As String)
        Dim year As Integer = JR.intValue(JR.boxInteger(yearString))
        Dim month As Integer = JR.intValue(JR.boxInteger(monthString))
        Dim day As Integer = JR.intValue(JR.boxInteger(dayString))
        Dim hour As Integer = JR.intValue(JR.boxInteger(hourString))
        calendar_.[set](year, month, day, hour, 0)
        End Sub
    

        Public Overridable Overloads Sub setCalendarWithTime(ByVal calendar_ As Calendar, ByVal yearString As String, ByVal monthString As String, ByVal dayString As String, ByVal hourString As String, ByVal minuteString As String, ByVal secondString As String)
        Dim year As Integer = JR.intValue(JR.boxInteger(yearString))
        Dim month As Integer = JR.intValue(JR.boxInteger(monthString))
        Dim day As Integer = JR.intValue(JR.boxInteger(dayString))
        Dim hour As Integer = JR.intValue(JR.boxInteger(hourString))
        Dim minute As Integer = JR.intValue(JR.boxInteger(minuteString))
        Dim second As Integer = JR.intValue(JR.boxInteger(secondString))
        calendar_.[set](year, month, day, hour, minute, second)
        End Sub
    

        Public Overridable Overloads Sub setExpirationCalendar(ByVal calendar_ As Calendar, ByVal yearsString As String, ByVal monthsString As String, ByVal daysString As String, ByVal hoursString As String, ByVal minutesString As String, ByVal secondsString As String)
        Dim year As Integer = calendar_.[get](Calendar.f_YEAR) + JR.intValue(JR.boxInteger(yearsString))
        Dim month As Integer = calendar_.[get](Calendar.f_MONTH) + JR.intValue(JR.boxInteger(monthsString))
        Dim day As Integer = calendar_.[get](Calendar.f_DAY_OF_MONTH) + JR.intValue(JR.boxInteger(daysString))
        Dim hour As Integer = calendar_.[get](Calendar.f_HOUR) + JR.intValue(JR.boxInteger(hoursString))
        Dim minute As Integer = calendar_.[get](Calendar.f_MINUTE) + JR.intValue(JR.boxInteger(minutesString))
        Dim second As Integer = calendar_.[get](Calendar.f_SECOND) + JR.intValue(JR.boxInteger(secondsString))
        calendar_.[set](year, month, day, hour, minute, second)
        End Sub
    

        Public Overridable Overloads Function getTotalTime(ByVal yearString As String, ByVal monthString As String, ByVal dayString As String, ByVal hourString As String, ByVal minuteString As String, ByVal secondString As String) As Long
        Dim time As Long = TimeUtil.f_calendar.getTimeInMillis()
        Me.setExpirationCalendar(TimeUtil.f_calendar, yearString, monthString, dayString, hourString, minuteString, secondString)
        Dim timeDelta As Long = TimeUtil.f_calendar.getTimeInMillis()
        Return timeDelta - time
        End Function
    End Class

End Namespace

