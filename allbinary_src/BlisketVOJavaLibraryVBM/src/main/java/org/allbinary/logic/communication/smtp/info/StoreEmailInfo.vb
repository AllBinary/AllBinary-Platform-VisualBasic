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

    Public Class StoreEmailInfo
        Inherits BasicEmailInfo
        Public f_logUtil As LogUtil
        Public f_storeFrontInterface As StoreFrontInterface

        Private Sub jfields_StoreEmailInfo()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal storeFrontInterface As StoreFrontInterface, ByVal subject As String, ByVal textBody As String)
            MyBase.New(subject, textBody)
            Me.jfields_StoreEmailInfo()
        
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Dim commonStrings As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.putF(commonStrings.f_START, Me, commonStrings.f_CONSTRUCTOR)
        End If
        Me.f_storeFrontInterface = storeFrontInterface
        Me.init()
        End Sub
    

        Public Overloads Overrides Sub init()
        Dim contextConfigurationInterface As ContextConfigurationInterface = Me.f_storeFrontInterface.getContextConfigurationInterface()
        Dim emailServerConfigurationInterface As EmailServerConfigurationInterface = contextConfigurationInterface.getEmailServerConfigurationInterface()
        Me.setEmailServerConfigurationInterface(emailServerConfigurationInterface)
        End Sub
    End Class

End Namespace

