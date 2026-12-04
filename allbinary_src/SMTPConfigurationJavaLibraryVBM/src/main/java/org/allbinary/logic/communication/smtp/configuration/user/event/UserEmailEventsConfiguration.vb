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

    Public Class UserEmailEventsConfiguration
        Implements UserEmailEventsConfigurationInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_emailEventHashMap As HashMap

        Private Sub jfields_UserEmailEventsConfiguration()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_UserEmailEventsConfiguration()
        Me.init()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
            Me.jfields_UserEmailEventsConfiguration()
        Me.init()
        End Sub
    

        Public Overloads Sub init()
        Me.f_emailEventHashMap = StdUtil.getInstance().createHashMap()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_CONSTRUCTOR, Me, " Constructor")
        End If
        End Sub
    

        Public Overridable Overloads Function getEventConfigurationHashMap() As HashMap
        Return Me.f_emailEventHashMap
        End Function
    

        Public Overridable Overloads Sub addUserEmailEventConfiguration(ByVal userEmailEventConfigurationInterface_ As UserEmailEventConfigurationInterface)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Me.f_logUtil.putF("Adding: " & JR.str(userEmailEventConfigurationInterface_.log()), Me, "addUserEmailEventConfiguration")
        End If
        Me.f_emailEventHashMap.put(userEmailEventConfigurationInterface_.getName(), userEmailEventConfigurationInterface_)
        End Sub
    

        Public Overridable Overloads Function getEventListener(ByVal abeClientInformation As AbeClientInformationInterface, ByVal userEmailEventNameData_ As UserEmailEventNameData, ByVal userInterface_ As UserInterface) As UserEmailEventListenerInterface
        Dim userEmailEventConfigurationInterface_ As UserEmailEventConfigurationInterface = CType(Me.f_emailEventHashMap.[get](JR.toString(userEmailEventNameData_)), UserEmailEventConfigurationInterface)
        Return UserEmailEventListenerFactory.getInstance(abeClientInformation, userEmailEventConfigurationInterface_, userInterface_)
        End Function

        Private Function jimpl_UserEmailEventsConfigurationInterface_getEventConfigurationHashMap_1() As HashMap Implements UserEmailEventsConfigurationInterface.getEventConfigurationHashMap
            Return Me.getEventConfigurationHashMap()
        End Function

        Private Sub jimpl_UserEmailEventsConfigurationInterface_addUserEmailEventConfiguration_2(ByVal jp0 As UserEmailEventConfigurationInterface) Implements UserEmailEventsConfigurationInterface.addUserEmailEventConfiguration
            Me.addUserEmailEventConfiguration(jp0)
        End Sub

        Private Function jimpl_UserEmailEventsConfigurationInterface_getEventListener_3(ByVal jp0 As AbeClientInformationInterface, ByVal jp1 As UserEmailEventNameData, ByVal jp2 As UserInterface) As UserEmailEventListenerInterface Implements UserEmailEventsConfigurationInterface.getEventListener
            Return Me.getEventListener(jp0, jp1, jp2)
        End Function
    End Class

End Namespace

