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

    Public Class UserEmailEventHandlerSingletons
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_userEmailEventHandlerHashMap As HashMap
        Public Shared f_instance As UserEmailEventHandlerSingletons

        Shared Sub New()
            UserEmailEventHandlerSingletons.f_instance = New UserEmailEventHandlerSingletons()
        End Sub

        Private Sub jfields_UserEmailEventHandlerSingletons()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_userEmailEventHandlerHashMap = StdUtil.getInstance().createHashMap()
        End Sub
    

        Public Shared Overloads Function getInstance() As UserEmailEventHandlerSingletons
        Return UserEmailEventHandlerSingletons.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_UserEmailEventHandlerSingletons()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal abeClientInformation As AbeClientInformationInterface, ByVal userEmailEventNameData As UserEmailEventNameData, ByVal userInterface As UserInterface) As UserEmailEventHandler
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_GET_INSTANCE)
        End If
        Dim userEmailEventHandler As UserEmailEventHandler = CType(Me.f_userEmailEventHandlerHashMap.[get](userEmailEventNameData), UserEmailEventHandler)
        If userEmailEventHandler Is Nothing Then
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
                Me.f_logUtil.putF("Creating New Named UserEmailEventHandler", Me, Me.f_commonStrings.f_GET_INSTANCE)
            End If
            Dim newUserEmailEventHandler As UserEmailEventHandler = New UserEmailEventHandler()
            Dim vector As BasicArrayList = EmailEventHandlerUtil.getUserEmailEventListenerVector(abeClientInformation, userEmailEventNameData, userInterface)
            newUserEmailEventHandler.addListener(vector)
            newUserEmailEventHandler.addListener(New LogUserEmailEventListenerModule())
            Me.f_userEmailEventHandlerHashMap.put(userEmailEventNameData, newUserEmailEventHandler)
            Return newUserEmailEventHandler
        Else
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
                Me.f_logUtil.putF("Returning existing UserEmailEventHandler", Me, Me.f_commonStrings.f_GET_INSTANCE)
            End If
            Return userEmailEventHandler
        End If
        End Function
    End Class

End Namespace

