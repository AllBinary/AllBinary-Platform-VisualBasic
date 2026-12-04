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

    Public Class EmailEvent
        Inherits EventObject
        Public f_emailInfo As EmailInfo
        Public f_userEmailEventNameData As UserEmailEventNameData
        Public f_attempts As Integer
    

        Public Sub New(ByVal emailEventHandler As Object, ByVal userEmailEventNameData_ As UserEmailEventNameData, ByVal emailInfo_ As EmailInfo, ByVal attempts As Integer)
            MyBase.New(emailEventHandler)
        
        Me.f_userEmailEventNameData = userEmailEventNameData_
        Me.f_emailInfo = emailInfo_
        End Sub
    

        Public Overridable Overloads Function getEmailInfo() As EmailInfo
        Return Me.f_emailInfo
        End Function
    

        Public Overridable Overloads Function getAttempts() As Integer
        Return Me.f_attempts
        End Function
    

        Public Overridable Overloads Sub setAttempts(ByVal attempts As Integer)
        Me.f_attempts = attempts
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(("EmailEvent Log: " & ChrW(10) & ""))
        stringBuffer.append("Event Name: ")
        stringBuffer.append(JR.toString(Me.f_userEmailEventNameData))
        stringBuffer.append(JR.toString(Me.getEmailInfo()))
        stringBuffer.append(("" & ChrW(10) & "Number of Attempts: "))
        stringBuffer.appendint(Me.getAttempts())
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

