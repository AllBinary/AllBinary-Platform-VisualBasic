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

    Public Class UserEmailEventHandler
        Public f_emailVector As BasicArrayList
        Public f_emailInfo As EmailInfo
        Public f_userEmailEventNameData As UserEmailEventNameData
    

        Public Sub New()
        Me.f_emailVector = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Sub receiveEmailInfo(ByVal userEmailEventNameData_ As UserEmailEventNameData, ByVal emailInfo_ As EmailInfo)
        Me.f_userEmailEventNameData = userEmailEventNameData_
        Me.f_emailInfo = emailInfo_
        Me.fireEmailEvent()
        End Sub
    

        Public Overridable Overloads Sub addListener(ByVal vector_ As BasicArrayList)
        Dim size As Integer = vector_.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim userEmailEventListenerInterface_ As UserEmailEventListenerInterface = CType(vector_.[get](index), UserEmailEventListenerInterface)
            Me.addListener(userEmailEventListenerInterface_)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub addListener(ByVal emailEventListenerInterface As UserEmailEventListenerInterface)
        Me.f_emailVector.add(emailEventListenerInterface)
        End Sub
    

        Public Overridable Overloads Sub removeListener(ByVal emailEventListenerInterface As UserEmailEventListenerInterface)
        Me.f_emailVector.remove(emailEventListenerInterface)
        End Sub
    

        Public Overridable Overloads Sub fireEmailEvent()
        Dim emailEvent_ As EmailEvent = New EmailEvent(Me, Me.f_userEmailEventNameData, Me.f_emailInfo, 0)
        Dim size As Integer = Me.f_emailVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim emailEventListenerInterface As UserEmailEventListenerInterface = CType(Me.f_emailVector.[get](index), UserEmailEventListenerInterface)
            emailEventListenerInterface.onEmailSendRequest(emailEvent_)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    End Class

End Namespace

