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

    Public Class AbCryptUtil
        Public f_streamUtil As StreamUtil
        Public Shared f_instance As AbCryptUtil

        Shared Sub New()
            AbCryptUtil.f_instance = New AbCryptUtil()
        End Sub

        Private Sub jfields_AbCryptUtil()
            Me.f_streamUtil = StreamUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As AbCryptUtil
        Return AbCryptUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AbCryptUtil()
        End Sub
    

        Public Overridable Overloads Function decrypt(ByVal inputStream_ As InputStream, ByVal key As String) As SByte()
        Dim outputStream_ As ByteArrayOutputStream = Nothing
        Try
            outputStream_ = CType(Me.f_streamUtil.[get](inputStream_, New ByteArrayOutputStream(), New SByte((16384) - 1) {}), ByteArrayOutputStream)
            Dim abCrypt_ As AbCrypt = New AbCrypt(KeySpecFactory.getInstance().f_DESEDE)
            abCrypt_.init(key)
            Return abCrypt_.decrypt(outputStream_.toByteArray())
        Finally
            Me.f_streamUtil.close(outputStream_)
            Me.f_streamUtil.close(inputStream_)
        End Try
        End Function
    End Class

End Namespace

