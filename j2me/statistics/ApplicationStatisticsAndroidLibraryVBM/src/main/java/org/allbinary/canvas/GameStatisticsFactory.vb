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

    Public Class GameStatisticsFactory
        Inherits AndroidGameStatistics
        Public f_stringBuffer As StringMaker
        Public Shared f_SINGLETON As AndroidGameStatistics

        Shared Sub New()
            GameStatisticsFactory.f_SINGLETON = New GameStatisticsFactory()
        End Sub

        Public Sub New()
            Me.jfields_GameStatisticsFactory()
        End Sub

        Private Sub jfields_GameStatisticsFactory()
            Me.f_stringBuffer = New StringMaker()
        End Sub
    

        Public Shared Overloads Function getInstance() As AndroidGameStatistics
        Return GameStatisticsFactory.f_SINGLETON
        End Function
    

        Public Overloads Overrides Sub add(ByVal [string] As String)
        If Me.f_stringBuffer.length() > 12000 Then
            Me.f_stringBuffer.delete(0, Me.f_stringBuffer.length())
            Me.f_stringBuffer.append("Old Stats Cleared")
        End If
        Me.f_stringBuffer.append([string])
        End Sub
    

        Public Overrides Function ToString() As String
        Return JR.toString(New StringMaker().append(MyBase.ToString()).append(JR.toString(Me.f_stringBuffer)))
        End Function
    End Class

End Namespace

