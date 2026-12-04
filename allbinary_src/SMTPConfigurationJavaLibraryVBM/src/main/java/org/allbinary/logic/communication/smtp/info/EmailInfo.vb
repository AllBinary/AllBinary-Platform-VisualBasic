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

    Public Class EmailInfo
        Public f_logUtil As LogUtil
        Public f_basicEmailInfo As BasicEmailInfo
        Public f_htmlAttachment As String
        Public f_contentBase As String

        Private Sub jfields_EmailInfo()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal basicEmailInfo_ As BasicEmailInfo)
            Me.jfields_EmailInfo()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.putF(commonStrings_.f_START, Me, commonStrings_.f_CONSTRUCTOR)
        End If
        Me.init(basicEmailInfo_, Nothing, Nothing)
        End Sub
    

        Public Sub New(ByVal basicEmailInfo_ As BasicEmailInfo, ByVal htmlAttachment As String, ByVal contentBase As String)
            Me.jfields_EmailInfo()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.putF(commonStrings_.f_START, Me, commonStrings_.f_CONSTRUCTOR)
        End If
        Me.init(basicEmailInfo_, Nothing, Nothing)
        End Sub
    

        Public Overloads Sub init(ByVal basicEmailInfo_ As BasicEmailInfo, ByVal htmlAttachment As String, ByVal contentBase As String)
        Me.f_basicEmailInfo = basicEmailInfo_
        Me.f_htmlAttachment = htmlAttachment
        Me.f_contentBase = contentBase
        End Sub
    

        Public Overridable Overloads Function getBasicEmailInfo() As BasicEmailInfo
        Return Me.f_basicEmailInfo
        End Function
    

        Public Overridable Overloads Function getHtmlAttachment() As String
        Return Me.f_htmlAttachment
        End Function
    

        Public Overridable Overloads Function getContentBase() As String
        Return Me.f_contentBase
        End Function
    

        Public Overrides Function ToString() As String
        Return JR.str(("Email Info: " & ChrW(10) & " ")) & JR.str(JR.toString(Me.getBasicEmailInfo()))
        End Function
    End Class

End Namespace

