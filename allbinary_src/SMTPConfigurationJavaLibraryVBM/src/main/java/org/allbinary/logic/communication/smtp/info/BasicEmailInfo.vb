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

    Public Class BasicEmailInfo
        Public f_logUtil As LogUtil
        Public f_subject As String
        Public f_textBody As String
        Public f_emailServerConfigurationInterface As EmailServerConfigurationInterface

        Private Sub jfields_BasicEmailInfo()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal subject As String, ByVal textBody As String)
            Me.jfields_BasicEmailInfo()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.putF(commonStrings_.f_START, Me, commonStrings_.f_CONSTRUCTOR)
        End If
        Me.f_subject = subject
        Me.f_textBody = textBody
        End Sub
    

        Public Overridable Overloads Function getSubject() As String
        Return Me.f_subject
        End Function
    

        Public Overridable Overloads Function getTextBody() As String
        Return Me.f_textBody
        End Function
    

        Public Overridable Overloads Function getEmailServerConfigurationInterface() As EmailServerConfigurationInterface
        Return Me.f_emailServerConfigurationInterface
        End Function
    

        Public Overridable Overloads Sub setEmailServerConfigurationInterface(ByVal emailServerConfigurationInterface_ As EmailServerConfigurationInterface)
        Me.f_emailServerConfigurationInterface = emailServerConfigurationInterface_
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(JR.toString(Me.getEmailServerConfigurationInterface()))
        stringBuffer.append(CommonSeps.getInstance().f_NEW_LINE)
        stringBuffer.append(("Subject: " & ChrW(10) & ""))
        stringBuffer.append(Me.getSubject())
        stringBuffer.append(("" & ChrW(10) & "Text Body: " & ChrW(10) & ""))
        stringBuffer.append(Me.getTextBody())
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Sub init()
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    End Class

End Namespace

