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

    Public Class UserEmailEventConfiguration
        Implements UserEmailEventConfigurationInterface
        Public f_logUtil As LogUtil
        Public f_name As String
        Public f_eventListenerClassPath As String

        Private Sub jfields_UserEmailEventConfiguration()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_UserEmailEventConfiguration()
        Me.setName(StringUtil.getInstance().f_EMPTY_STRING)
        Me.setEventListenerClassPath(StringUtil.getInstance().f_EMPTY_STRING)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Me.f_logUtil.putF("New", Me, " Constructor")
        End If
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
            Me.jfields_UserEmailEventConfiguration()
        Me.setName(CType(hashMap.[get](UserEmailEventConfigurationData.f_NAME), String))
        Me.setEventListenerClassPath(CType(hashMap.[get](UserEmailEventConfigurationData.f_LISTENER_CLASSPATH), String))
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Me.f_logUtil.putF("Log: " & JR.str(Me.log()), Me, " Constructor")
        End If
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Sub setName(ByVal name As String)
        Me.f_name = name
        End Sub
    

        Public Overridable Overloads Function getEventListenerClassPath() As String
        Return Me.f_eventListenerClassPath
        End Function
    

        Public Overridable Overloads Sub setEventListenerClassPath(ByVal eventListenerClassPath As String)
        Me.f_eventListenerClassPath = eventListenerClassPath
        End Sub
    

        Public Overridable Overloads Function log() As String
        Return JR.str(("" & ChrW(10) & "User Email Event Log Info:")) & JR.str(("" & ChrW(10) & "Name: ")) & JR.str(Me.getName()) & JR.str(("" & ChrW(10) & "EventListenerClassPath: ")) & JR.str(Me.getEventListenerClassPath())
        End Function

        Private Function jimpl_UserEmailEventConfigurationInterface_getName_1() As String Implements UserEmailEventConfigurationInterface.getName
            Return Me.getName()
        End Function

        Private Sub jimpl_UserEmailEventConfigurationInterface_setName_2(ByVal jp0 As String) Implements UserEmailEventConfigurationInterface.setName
            Me.setName(jp0)
        End Sub

        Private Function jimpl_UserEmailEventConfigurationInterface_getEventListenerClassPath_3() As String Implements UserEmailEventConfigurationInterface.getEventListenerClassPath
            Return Me.getEventListenerClassPath()
        End Function

        Private Sub jimpl_UserEmailEventConfigurationInterface_setEventListenerClassPath_4(ByVal jp0 As String) Implements UserEmailEventConfigurationInterface.setEventListenerClassPath
            Me.setEventListenerClassPath(jp0)
        End Sub

        Private Function jimpl_UserEmailEventConfigurationInterface_log_5() As String Implements UserEmailEventConfigurationInterface.log
            Return Me.log()
        End Function
    End Class

End Namespace

