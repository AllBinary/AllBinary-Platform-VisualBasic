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

    Public Class AbCrypt
        Implements CryptInterface
        Public f_tsUtil As TsUtil
        Public f_secretComposite As BaseSecretComposite
        Public f_algorithm As String

        Private Sub jfields_AbCrypt()
            Me.f_tsUtil = TsUtil.getInstance()
            Me.f_secretComposite = BaseSecretComposite.f_NULL_SECRET_COMPOSITE
        End Sub
    

        Public Sub New(ByVal algorithm As String)
            Me.jfields_AbCrypt()
        Me.f_algorithm = algorithm
        End Sub
    

        Public Overridable Overloads Sub init(ByVal keyAsString As String)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Try
            Try
                Security.addProvider(New BouncyCastleProvider())
            Catch jex2 As System.Exception
                Dim jt2 As Object = JR.throwable(jex2)
                If TypeOf jt2 Is JException Then
                    Dim e As JException = jt2
                PreLogUtil.putOE(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_INIT, e)
                Else
                    Throw
                End If
            End Try
            Dim key As SByte() = Me.f_tsUtil.getByteArray(keyAsString)
            Dim keySpec As KeySpec = KeySpecFactory.getInstance().getInstance(Me.f_algorithm, key)
            Dim keyFactory As SecretKeyFactory = SecretKeyFactory.getInstance(Me.f_algorithm)
            Dim secretKey As SecretKey = keyFactory.generateSecret(keySpec)
            Dim cipher As Cipher = Cipher.getInstance(Me.f_algorithm)
            Me.f_secretComposite = New SecretComposite(secretKey, cipher, key)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            PreLogUtil.putOE("init Failed", Me, commonStrings_.f_INIT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function encrypt(ByVal array As SByte()) As SByte()
        Try
            Return Me.f_secretComposite.encrypt(array)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            PreLogUtil.putOE("Encrypt Failed", Me, "encrypt", e)
            Return NullUtil.getInstance().f_NULL_BYTE_ARRAY
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function decrypt(ByVal array As SByte()) As SByte()
        Try
            Return Me.f_secretComposite.decrypt(array)
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            PreLogUtil.putOE("decrypt Failed", Me, "decrypt", e)
            Return NullUtil.getInstance().f_NULL_BYTE_ARRAY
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

