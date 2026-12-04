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

    Public Class MultipleScrollSelectionFormHorizontalPaintable
        Inherits ItemIndexPaintable
        Public f_multipleScrollSelectionForm As MultipleScrollSelectionHorizontalForm
    

        Public Sub New(ByVal multipleScrollSelectionForm As MultipleScrollSelectionHorizontalForm)
        Me.f_multipleScrollSelectionForm = multipleScrollSelectionForm
        End Sub
    

        Public Overloads Overrides Function paint(ByVal graphics_ As Graphics, ByVal index As Integer, ByVal item As ABCustomItem, ByVal dx As Integer, ByVal dy As Integer) As Integer
        Return Me.f_multipleScrollSelectionForm.paintHorizontal(graphics_, index, item, dx, dy)
        End Function
    End Class

End Namespace

