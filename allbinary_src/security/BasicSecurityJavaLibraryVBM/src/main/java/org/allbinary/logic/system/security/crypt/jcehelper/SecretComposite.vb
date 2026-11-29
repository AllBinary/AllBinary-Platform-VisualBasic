' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class SecretComposite
        Inherits BaseSecretComposite
        Public f_byteUtil As ByteUtil
        Public f_cipher As Cipher
        Public f_secretKey As SecretKey
        Public f_key As SByte()

        Private Sub jfields_SecretComposite()
            Me.f_byteUtil = ByteUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal secretKey As SecretKey, ByVal cipher As Cipher, ByVal key As SByte())
            Me.jfields_SecretComposite()
        Me.f_secretKey = secretKey
        Me.f_cipher = cipher
        Me.f_key = key
        End Sub
    

        Public Overloads Overrides Function encrypt(ByVal array As SByte()) As SByte()
        array = Me.mutilate(array)
        Me.f_cipher.init(Cipher.f_ENCRYPT_MODE, Me.f_secretKey)
        Return Me.f_cipher.doFinal(array)
        End Function
    

        Public Overloads Overrides Function decrypt(ByVal array As SByte()) As SByte()
        Me.f_cipher.init(Cipher.f_DECRYPT_MODE, Me.f_secretKey)
        Return Me.mutilate(Me.f_cipher.doFinal(array))
        End Function
    

        Public Overloads Function mutilate(ByVal array As SByte()) As SByte()
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_key.Length
            Dim value As SByte = Me.f_key(index)
            If (value < 8) AndAlso (value > 0) Then
                array = Me.f_byteUtil.xorByte(array, CInt(value))
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return array
        End Function
    End Class

End Namespace

