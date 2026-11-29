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

    Public Class OutputTypeData
        Public f_NAME As String
        Public Shared f_instance As OutputTypeData

        Shared Sub New()
            OutputTypeData.f_instance = New OutputTypeData()
        End Sub

        Private Sub jfields_OutputTypeData()
            Me.f_NAME = "OUTPUT_TYPE_NAME"
        End Sub
    

        Public Sub New()
            Me.jfields_OutputTypeData()
        End Sub
    

        Public Shared Overloads Function getInstance() As OutputTypeData
        Return OutputTypeData.f_instance
        End Function
    End Class

End Namespace

