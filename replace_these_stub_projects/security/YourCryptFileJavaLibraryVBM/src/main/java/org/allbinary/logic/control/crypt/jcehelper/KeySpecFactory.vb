' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2002 AllBinary 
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

    Public Class KeySpecFactory
        Public Const f_DES As String = "DES"
        Public Const f_DESEDE As String = "DESede"
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal algorithm As String, ByVal keyData As SByte()) As KeySpec
        Return Nothing
        End Function
    End Class

End Namespace

