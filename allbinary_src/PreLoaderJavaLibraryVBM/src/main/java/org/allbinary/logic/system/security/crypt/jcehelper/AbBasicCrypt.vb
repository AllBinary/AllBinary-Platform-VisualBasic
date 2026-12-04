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

    Public Class AbBasicCrypt
        Implements CryptInterface
        Public f_cipher As Cipher
        Public f_secretKey As SecretKey
        Public f_algorithm As String
        Public f_key As SByte()
    

        Public Sub New(ByVal algorithm As String, ByVal key As String)
        Try
            Me.f_algorithm = algorithm
            Me.f_key = JString.getBytes(key)
            Me.init()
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
        End Sub
    

        Public Overloads Sub init()
        Try
            Dim sunJce As Provider = New SunJCE()
            Security.addProvider(sunJce)
            Dim keySpec As KeySpec = KeySpecFactory.getInstance().getInstance(Me.f_algorithm, Me.f_key)
            Dim keyFactory As SecretKeyFactory = SecretKeyFactory.getInstance(Me.f_algorithm)
            Me.f_secretKey = keyFactory.generateSecret(keySpec)
            Me.f_cipher = Cipher.getInstance(Me.f_algorithm)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            PreLogUtil.putOE("init Failed", Me, commonStrings_.f_INIT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function encrypt(ByVal array As SByte()) As SByte()
        Try
            Me.f_cipher.init(Cipher.f_ENCRYPT_MODE, Me.f_secretKey)
            Dim ivArray As SByte() = Me.f_secretKey.getEncoded()
            Dim encrypted As SByte() = Me.f_cipher.doFinal(array)
            Dim result As SByte() = New SByte((ivArray.Length + encrypted.Length) - 1) {}
            PreLogUtil.put("ivArray Length: " & JR.str(ivArray.Length), Me, "encrypt")
            If True Then
            Dim index As Integer = 0
            Do While index < ivArray.Length
                result(index) = ivArray(index)
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            If True Then
            Dim index As Integer = 0
            Do While index < encrypted.Length
                result(index + ivArray.Length) = encrypted(index)
            jcontinue2:
                index += 1
            Loop
            End If
            jbreak2:
            Return result
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            PreLogUtil.putOE("Encrypt Failed", Me, "encrypt", e)
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function decrypt(ByVal array As SByte()) As SByte()
        Try
            Me.f_cipher.init(Cipher.f_DECRYPT_MODE, Me.f_secretKey)
            Dim ivArray As SByte() = New SByte((8) - 1) {}
            If True Then
            Dim index As Integer = 0
            Do While index < 8
                ivArray(index) = array(index)
            jcontinue3:
                index += 1
            Loop
            End If
            jbreak3:
            PreLogUtil.put("ivArray Length: " & JR.str(ivArray.Length), Me, "encrypt")
            Dim result As SByte() = New SByte((array.Length - ivArray.Length) - 1) {}
            If True Then
            Dim index As Integer = ivArray.Length
            Do While index < array.Length
                result(index - ivArray.Length) = array(index)
            jcontinue4:
                index += 1
            Loop
            End If
            jbreak4:
            Dim decrypted As SByte() = Me.f_cipher.doFinal(result)
            Return result
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            PreLogUtil.putOE("decrypt Failed", Me, "decrypt", e)
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function

        Private Function jimpl_CryptInterface_encrypt_1(ByVal jp0 As SByte()) As SByte() Implements CryptInterface.encrypt
            Return Me.encrypt(jp0)
        End Function

        Private Function jimpl_CryptInterface_decrypt_2(ByVal jp0 As SByte()) As SByte() Implements CryptInterface.decrypt
            Return Me.decrypt(jp0)
        End Function
    End Class

End Namespace

