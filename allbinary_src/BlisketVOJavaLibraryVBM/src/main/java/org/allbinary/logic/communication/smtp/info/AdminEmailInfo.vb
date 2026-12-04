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

    Public Class AdminEmailInfo
        Inherits BasicEmailInfo
        Public f_logUtil As LogUtil

        Private Sub jfields_AdminEmailInfo()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal subject As String, ByVal textBody As String)
            MyBase.New(subject, textBody)
            Me.jfields_AdminEmailInfo()
        
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.putF(commonStrings_.f_START, Me, commonStrings_.f_CONSTRUCTOR)
        End If
        Me.init()
        End Sub
    

        Public Overloads Overrides Sub init()
        Dim adminConfigurationInterface_ As AdminConfigurationInterface = CType(New AdminConfiguration(), AdminConfigurationInterface)
        Dim contextConfigurationInterface_ As ContextConfigurationInterface = adminConfigurationInterface_.getContextConfigurationInterface()
        Dim emailServerConfigurationInterface_ As EmailServerConfigurationInterface = contextConfigurationInterface_.getEmailServerConfigurationInterface()
        Me.setEmailServerConfigurationInterface(emailServerConfigurationInterface_)
        End Sub
    End Class

End Namespace

