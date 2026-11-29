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

    Public Class PasswordValidator
        Inherits TextFieldItemValidator
    

        Public Sub New(ByVal textFieldItem As ABTextFieldItem, ByVal min As Integer, ByVal max As Integer, ByVal allowOnEmpty As Boolean)
            MyBase.New(textFieldItem, min, max, allowOnEmpty)
        
        End Sub
    End Class

End Namespace

