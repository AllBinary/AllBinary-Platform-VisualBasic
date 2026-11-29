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

    Public Class Time
        Public f_timeLong As Object
    

        Public Sub New(ByVal time_ As String)
        Me.f_timeLong = JR.boxLong(time_)
        End Sub
    

        Public Sub New(ByVal time_ As Long)
        Me.f_timeLong = JR.boxLong(time_)
        End Sub
    

        Public Overridable Overloads Function getLong() As Object
        Return Me.f_timeLong
        End Function
    

        Public Overridable Overloads Function getlong() As Long
        Return JR.longValue(Me.f_timeLong)
        End Function
    

        Public Overrides Function ToString() As String
        Return JR.toString(Me.getLong())
        End Function
    End Class

End Namespace

