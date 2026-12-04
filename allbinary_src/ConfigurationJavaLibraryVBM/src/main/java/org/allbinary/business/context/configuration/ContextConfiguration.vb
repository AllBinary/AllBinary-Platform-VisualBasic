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

    Public Class ContextConfiguration
        Implements ContextConfigurationInterface
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_emailServerConfigurationInterface As EmailServerConfigurationInterface

        Private Sub jfields_ContextConfiguration()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_ContextConfiguration()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "ContextConfiguration")
        Me.setEmailServerConfigurationInterface(CType(New EmailServerConfiguration(), EmailServerConfigurationInterface))
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap)
            Me.jfields_ContextConfiguration()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "ContextConfiguration(HashMap)")
        Me.setEmailServerConfigurationInterface(CType(New EmailServerConfiguration(hashMap), EmailServerConfigurationInterface))
        End Sub
    

        Public Overridable Overloads Function getEmailServerConfigurationInterface() As EmailServerConfigurationInterface
        Return Me.f_emailServerConfigurationInterface
        End Function
    

        Public Overridable Overloads Sub setEmailServerConfigurationInterface(ByVal emailServerConfigurationInterface_ As EmailServerConfigurationInterface)
        Me.f_emailServerConfigurationInterface = emailServerConfigurationInterface_
        End Sub

        Private Function jimpl_ContextConfigurationInterface_getEmailServerConfigurationInterface_1() As EmailServerConfigurationInterface Implements ContextConfigurationInterface.getEmailServerConfigurationInterface
            Return Me.getEmailServerConfigurationInterface()
        End Function

        Private Sub jimpl_ContextConfigurationInterface_setEmailServerConfigurationInterface_2(ByVal jp0 As EmailServerConfigurationInterface) Implements ContextConfigurationInterface.setEmailServerConfigurationInterface
            Me.setEmailServerConfigurationInterface(jp0)
        End Sub
    End Class

End Namespace

