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

    Public Class UserConfiguration
        Implements UserConfigurationInterface
        Public f_userEmailConfigurationInterface As UserEmailConfigurationInterface
        Public f_timeCreated As TimeCreated
        Public f_timeLastModified As TimeLastModified
    

        Public Sub New()
        Me.f_userEmailConfigurationInterface = CType(New UserEmailConfiguration(), UserEmailConfigurationInterface)
        Me.f_timeCreated = New TimeCreated(0)
        Me.f_timeLastModified = New TimeLastModified(0)
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
        Me.f_userEmailConfigurationInterface = CType(New UserEmailConfiguration(hashMap), UserEmailConfigurationInterface)
        Me.f_timeCreated = New TimeCreated(CType(hashMap.[get](EntryData.getInstance().f_TIMECREATED), String))
        Me.f_timeLastModified = New TimeLastModified(CType(hashMap.[get](EntryData.getInstance().f_LASTMODIFIED), String))
        End Sub
    

        Public Overridable Overloads Function getUserEmailConfigurationInterface() As UserEmailConfigurationInterface
        Return Me.f_userEmailConfigurationInterface
        End Function
    

        Public Overridable Overloads Sub setUserEmailConfigurationInterface(ByVal userEmailConfigurationInterface_ As UserEmailConfigurationInterface)
        Me.f_userEmailConfigurationInterface = userEmailConfigurationInterface_
        End Sub
    

        Public Overridable Overloads Function getTimeCreated() As TimeCreated
        Return Me.f_timeCreated
        End Function
    

        Public Overridable Overloads Function getTimeLastModified() As TimeLastModified
        Return Me.f_timeLastModified
        End Function
    

        Public Overridable Overloads Sub setTimeCreated(ByVal timeCreated_ As TimeCreated)
        Me.f_timeCreated = timeCreated_
        End Sub
    

        Public Overridable Overloads Sub setTimeLastModified(ByVal timeLastModified_ As TimeLastModified)
        Me.f_timeLastModified = timeLastModified_
        End Sub

        Private Function jimpl_UserConfigurationInterface_getUserEmailConfigurationInterface_1() As UserEmailConfigurationInterface Implements UserConfigurationInterface.getUserEmailConfigurationInterface
            Return Me.getUserEmailConfigurationInterface()
        End Function

        Private Sub jimpl_UserConfigurationInterface_setUserEmailConfigurationInterface_2(ByVal jp0 As UserEmailConfigurationInterface) Implements UserConfigurationInterface.setUserEmailConfigurationInterface
            Me.setUserEmailConfigurationInterface(jp0)
        End Sub

        Private Function jimpl_UserConfigurationInterface_getTimeCreated_3() As TimeCreated Implements UserConfigurationInterface.getTimeCreated
            Return Me.getTimeCreated()
        End Function

        Private Function jimpl_UserConfigurationInterface_getTimeLastModified_4() As TimeLastModified Implements UserConfigurationInterface.getTimeLastModified
            Return Me.getTimeLastModified()
        End Function

        Private Sub jimpl_UserConfigurationInterface_setTimeCreated_5(ByVal jp0 As TimeCreated) Implements UserConfigurationInterface.setTimeCreated
            Me.setTimeCreated(jp0)
        End Sub

        Private Sub jimpl_UserConfigurationInterface_setTimeLastModified_6(ByVal jp0 As TimeLastModified) Implements UserConfigurationInterface.setTimeLastModified
            Me.setTimeLastModified(jp0)
        End Sub
    End Class

End Namespace

