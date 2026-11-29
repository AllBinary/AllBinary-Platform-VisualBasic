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

    Public Class LapInfo
        Public f_numberOfLaps As Integer
        Public f_totalLaps As Integer
        Public Shared f_NULL_LAP_INFO As LapInfo

        Shared Sub New()
            LapInfo.f_NULL_LAP_INFO = New LapInfo(-1)
        End Sub
    

        Public Sub New(ByVal totalLaps As Integer)
        Me.f_totalLaps = totalLaps
        Me.f_numberOfLaps = 1
        End Sub
    

        Public Overridable Overloads Sub add()
        Me.f_numberOfLaps += 1
        End Sub
    

        Public Overridable Overloads Function getCurrentLap() As Integer
        Return Me.f_numberOfLaps
        End Function
    

        Public Overridable Overloads Function getTotalLaps() As Integer
        Return Me.f_totalLaps
        End Function
    

        Public Overridable Overloads Function isDone() As Boolean
        If Me.f_numberOfLaps >= Me.f_totalLaps Then
            Return True
        End If
        Return False
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("isDone: ")
        stringBuffer.appendboolean(Me.isDone())
        stringBuffer.append(" CurrentLap: ")
        stringBuffer.appendint(Me.getCurrentLap())
        stringBuffer.append(" Total Laps: ")
        stringBuffer.appendint(Me.getTotalLaps())
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

