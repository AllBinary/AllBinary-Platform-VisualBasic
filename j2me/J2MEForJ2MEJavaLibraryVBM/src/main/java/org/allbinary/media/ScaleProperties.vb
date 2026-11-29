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

    Public Class ScaleProperties
        Public f_scaleX As Single
        Public f_scaleY As Single
        Public f_scaleWidth As Integer
        Public f_scaleHeight As Integer
        Public f_shouldScale As Boolean
        Public Shared f_instance As ScaleProperties

        Shared Sub New()
            ScaleProperties.f_instance = New ScaleProperties()
        End Sub

        Public Sub New()
            Me.jfields_ScaleProperties()
        End Sub

        Private Sub jfields_ScaleProperties()
            Me.f_scaleX = 1.0F
            Me.f_scaleY = 1.0F
        End Sub
    

        Public Overrides Function ToString() As String
        Return JR.toString(New StringMaker().append(CommonLabels.getInstance().f_COLON_SEP).appendboolean(Me.f_shouldScale).append("scaleX: ").appendfloat(Me.f_scaleX).append("scaleY: ").appendfloat(Me.f_scaleY).append("scaleWidth: ").appendint(Me.f_scaleWidth).append("scaleHeight: ").appendint(Me.f_scaleHeight))
        End Function
    End Class

End Namespace

