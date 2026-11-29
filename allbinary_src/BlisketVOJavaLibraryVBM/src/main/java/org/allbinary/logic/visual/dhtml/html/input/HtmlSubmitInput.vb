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

    Public Class HtmlSubmitInput
        Inherits HtmlValueInput
    

        Public Sub New(ByVal before As String, ByVal name As String, ByVal value As String, ByVal after As String)
            MyBase.New(before, HtmlInputData.getInstance().f_SUBMIT, name, value, after)
        
        End Sub
    End Class

End Namespace

