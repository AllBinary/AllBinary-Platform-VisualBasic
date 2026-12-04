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

    Public Class UserEmailConfiguration
        Implements UserEmailConfigurationInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_userEmailEventsConfigurationInterface As UserEmailEventsConfigurationInterface

        Private Sub jfields_UserEmailConfiguration()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_UserEmailConfiguration()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_CONSTRUCTOR, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        Me.setUserEmailEventsConfigurationInterface(New UserEmailEventsConfiguration())
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
            Me.jfields_UserEmailConfiguration()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_CONSTRUCTOR, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        Me.setUserEmailEventsConfigurationInterface(New UserEmailEventsConfiguration(hashMap))
        End Sub
    

        Public Overridable Overloads Function getUserEmailEventsConfigurationInterface() As UserEmailEventsConfigurationInterface
        Return Me.f_userEmailEventsConfigurationInterface
        End Function
    

        Public Overridable Overloads Sub setUserEmailEventsConfigurationInterface(ByVal userEmailEventsConfigurationInterface_ As UserEmailEventsConfigurationInterface)
        Me.f_userEmailEventsConfigurationInterface = userEmailEventsConfigurationInterface_
        End Sub

        Private Function jimpl_UserEmailConfigurationInterface_getUserEmailEventsConfigurationInterface_1() As UserEmailEventsConfigurationInterface Implements UserEmailConfigurationInterface.getUserEmailEventsConfigurationInterface
            Return Me.getUserEmailEventsConfigurationInterface()
        End Function

        Private Sub jimpl_UserEmailConfigurationInterface_setUserEmailEventsConfigurationInterface_2(ByVal jp0 As UserEmailEventsConfigurationInterface) Implements UserEmailConfigurationInterface.setUserEmailEventsConfigurationInterface
            Me.setUserEmailEventsConfigurationInterface(jp0)
        End Sub
    End Class

End Namespace

