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

    Public Class CssPropertyData
        Public f_NAME As String
        Public f_VALUES As String
        Public Shared f_instance As CssPropertyData

        Shared Sub New()
            CssPropertyData.f_instance = New CssPropertyData()
        End Sub

        Private Sub jfields_CssPropertyData()
            Me.f_NAME = "CSS_PROPERTY_NAME"
            Me.f_VALUES = "CSS_PROPERTY_VALUES"
        End Sub
    

        Public Shared Overloads Function getInstance() As CssPropertyData
        Return CssPropertyData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_CssPropertyData()
        End Sub
    End Class

End Namespace

