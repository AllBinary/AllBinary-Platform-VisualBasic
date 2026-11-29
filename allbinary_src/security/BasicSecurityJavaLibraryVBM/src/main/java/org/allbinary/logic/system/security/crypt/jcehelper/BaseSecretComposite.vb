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

    Public Class BaseSecretComposite
        Public Shared f_NULL_SECRET_COMPOSITE As BaseSecretComposite

        Shared Sub New()
            BaseSecretComposite.f_NULL_SECRET_COMPOSITE = New BaseSecretComposite()
        End Sub

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function encrypt(ByVal array As SByte()) As SByte()
        Return NullUtil.getInstance().f_NULL_BYTE_ARRAY
        End Function
    

        Public Overridable Overloads Function decrypt(ByVal array As SByte()) As SByte()
        Return NullUtil.getInstance().f_NULL_BYTE_ARRAY
        End Function
    End Class

End Namespace

