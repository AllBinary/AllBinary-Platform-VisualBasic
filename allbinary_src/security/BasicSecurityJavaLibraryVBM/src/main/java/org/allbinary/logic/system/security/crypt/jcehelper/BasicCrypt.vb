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

    Public Class BasicCrypt
        Implements CryptInterface
        Public f_byteUtil As ByteUtil
        Public f_key As SByte()

        Private Sub jfields_BasicCrypt()
            Me.f_byteUtil = ByteUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal keyAsString As String)
            Me.jfields_BasicCrypt()
        Dim key As SByte() = NullUtil.getInstance().f_NULL_BYTE_ARRAY
        Try
            key = TsUtil.getInstance().getByteArray(keyAsString)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            PreLogUtil.putOE(commonStrings_.f_EXCEPTION, Me, "AbCrypt(alg,key)", e)
            Else
                Throw
            End If
        End Try
        Me.f_key = key
        End Sub
    

        Public Overridable Overloads Function encrypt(ByVal array As SByte()) As SByte()
        Try
            Return Me.mutilate(array)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            PreLogUtil.putOE("Encrypt Failed", Me, "encrypt", e)
            Return NullUtil.getInstance().f_NULL_BYTE_ARRAY
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function decrypt(ByVal array As SByte()) As SByte()
        Try
            Return Me.mutilate(array)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            PreLogUtil.putOE("decrypt Failed", Me, "decrypt", e)
            Return NullUtil.getInstance().f_NULL_BYTE_ARRAY
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function mutilate(ByVal array As SByte()) As SByte()
        Dim value As SByte = CSByte(0)
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_key.Length
            value = Me.f_key(index)
            array = Me.f_byteUtil.[xor](array, value)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return array
        End Function

        Private Function jimpl_CryptInterface_encrypt_1(ByVal jp0 As SByte()) As SByte() Implements CryptInterface.encrypt
            Return Me.encrypt(jp0)
        End Function

        Private Function jimpl_CryptInterface_decrypt_2(ByVal jp0 As SByte()) As SByte() Implements CryptInterface.decrypt
            Return Me.decrypt(jp0)
        End Function
    End Class

End Namespace

