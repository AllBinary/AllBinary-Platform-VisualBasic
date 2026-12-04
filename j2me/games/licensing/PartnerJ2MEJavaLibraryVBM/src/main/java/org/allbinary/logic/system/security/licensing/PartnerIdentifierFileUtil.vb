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

    Public Class PartnerIdentifierFileUtil
        Public f_logUtil As LogUtil
        Public f_FILE_NAME As String
        Public Shared f_instance As PartnerIdentifierFileUtil

        Shared Sub New()
            PartnerIdentifierFileUtil.f_instance = New PartnerIdentifierFileUtil()
        End Sub

        Public Sub New()
            Me.jfields_PartnerIdentifierFileUtil()
        End Sub

        Private Sub jfields_PartnerIdentifierFileUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_FILE_NAME = "partner.txt"
        End Sub
    

        Public Shared Overloads Function getInstance() As PartnerIdentifierFileUtil
        Return PartnerIdentifierFileUtil.f_instance
        End Function
    

        Public Overridable Overloads Function [get]() As String
        Try
            Dim resourceUtil_ As ResourceUtil = ResourceUtil.getInstance()
            Dim inputStream_ As InputStream = resourceUtil_.getResourceAsStream(Me.f_FILE_NAME)
            Dim inputStreamReader_ As InputStreamReader = New InputStreamReader(inputStream_)
            Dim chars As Char() = New Char((30) - 1) {}
            Dim size As Integer = inputStreamReader_.read(chars)
            Dim partnerString As String = StringUtil.getInstance().f_EMPTY_STRING
            If size > 0 Then
                partnerString = JString.newString(chars, 0, size)
            End If
            inputStreamReader_.close()
            Return partnerString
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_GET, e)
            Return StringUtil.getInstance().f_NULL_STRING
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

