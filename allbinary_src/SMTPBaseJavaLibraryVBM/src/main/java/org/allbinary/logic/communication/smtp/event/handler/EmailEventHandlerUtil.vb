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

    Public Class EmailEventHandlerUtil
        Public f_logUtil As LogUtil
        Public Shared f_instance As EmailEventHandlerUtil

        Shared Sub New()
            EmailEventHandlerUtil.f_instance = New EmailEventHandlerUtil()
        End Sub

        Private Sub jfields_EmailEventHandlerUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As EmailEventHandlerUtil
        Return EmailEventHandlerUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_EmailEventHandlerUtil()
        End Sub
    

        Public Overridable Overloads Function getEventHandler(ByVal abeClientInformation As AbeClientInformationInterface, ByVal userEmailEventNameData As UserEmailEventNameData, ByVal userVector As BasicArrayList) As UserEmailEventHandler
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Returning UserEmailEventHandler for ")
            stringBuffer.appendint(userVector.size())
            stringBuffer.append(" users.")
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "getEventHandler")
        End If
        Dim userEmailEventHandler As UserEmailEventHandler = New UserEmailEventHandler()
        userEmailEventHandler.addListener(New LogUserEmailEventListenerModule())
        Dim size As Integer = userVector.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim userInterface As UserInterface = CType(userVector.[get](index), UserInterface)
            Dim vector As BasicArrayList = EmailEventHandlerUtil.getUserEmailEventListenerVector(abeClientInformation, userEmailEventNameData, userInterface)
            userEmailEventHandler.addListener(vector)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return userEmailEventHandler
        End Function
    

        Public Shared Overloads Function getUserEmailEventListenerVector(ByVal abeClientInformation As AbeClientInformationInterface, ByVal userEmailEventNameData As UserEmailEventNameData, ByVal userInterface As UserInterface) As BasicArrayList
        Dim userConfigurationInterface As UserConfigurationInterface = userInterface.getUserConfigurationInterface()
        Dim userEmailConfigurationInterface As UserEmailConfigurationInterface = userConfigurationInterface.getUserEmailConfigurationInterface()
        Dim userEmailEventsConfigurationInterface As UserEmailEventsConfigurationInterface = userEmailConfigurationInterface.getUserEmailEventsConfigurationInterface()
        Dim userEmailEventListenerInterface As UserEmailEventListenerInterface = userEmailEventsConfigurationInterface.getEventListener(abeClientInformation, userEmailEventNameData, userInterface)
        Dim vector As BasicArrayList = New BasicArrayListD()
        vector.add(userEmailEventListenerInterface)
        Return vector
        End Function
    End Class

End Namespace

