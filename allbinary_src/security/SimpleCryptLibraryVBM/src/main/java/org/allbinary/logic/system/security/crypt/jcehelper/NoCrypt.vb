' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class NoCrypt
        Implements CryptInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function encrypt(ByVal array As SByte()) As SByte()
        Return array
        End Function
    

        Public Overridable Overloads Function decrypt(ByVal array As SByte()) As SByte()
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

