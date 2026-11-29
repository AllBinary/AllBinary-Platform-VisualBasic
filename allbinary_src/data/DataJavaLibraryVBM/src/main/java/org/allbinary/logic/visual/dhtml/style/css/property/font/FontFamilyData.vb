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

    Public Class FontFamilyData
        Public f_NAME As String
        Public f_VALUE As String
        Public Shared f_instance As FontFamilyData

        Shared Sub New()
            FontFamilyData.f_instance = New FontFamilyData()
        End Sub

        Private Sub jfields_FontFamilyData()
            Me.f_NAME = "FONT_FAMILY_NAME"
            Me.f_VALUE = "font-family"
        End Sub
    

        Public Shared Overloads Function getInstance() As FontFamilyData
        Return FontFamilyData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_FontFamilyData()
        End Sub
    End Class

End Namespace

