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

    Public Class BasicCryptUtil
        Public f_logUtil As LogUtil
        Public f_tsUtil As TsUtil
        Public f_XML_START As String
        Public Shared f_instance As BasicCryptUtil

        Shared Sub New()
            BasicCryptUtil.f_instance = New BasicCryptUtil()
        End Sub

        Public Sub New()
            Me.jfields_BasicCryptUtil()
        End Sub

        Private Sub jfields_BasicCryptUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_tsUtil = TsUtil.getInstance()
            Me.f_XML_START = "<?xml"
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicCryptUtil
        Return BasicCryptUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getDecryptedInputStream(ByVal inputStream_ As InputStream, ByVal cryptInterface_ As CryptInterface) As InputStream
        Dim buffer As ByteArrayOutputStream = New ByteArrayOutputStream()
        Dim ch As Integer = 0
        Do While True
            ch = inputStream_.read()
            If ch = (-1) Then
                GoTo jbreak1
            End If
            buffer.write(ch)
        jcontinue1:
        Loop
        jbreak1:
        Dim decrypted As SByte() = cryptInterface_.decrypt(buffer.toByteArray())
        Dim decryptedString As String = JString.newString(decrypted)
        Dim index As Integer = JString.indexOf(decryptedString, Me.f_XML_START)
        If index > 0 Then
            decryptedString = JString.substring(decryptedString, index)
        End If
        Return New ByteArrayInputStream(Me.f_tsUtil.getByteArray(decryptedString))
        End Function
    End Class

End Namespace

