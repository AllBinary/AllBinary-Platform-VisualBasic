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

    Public Class ItemPaintableFactory
        Inherits ItemPaintable
        Public Shared f_instance As ItemPaintableFactory

        Shared Sub New()
            ItemPaintableFactory.f_instance = New ItemPaintableFactory()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ItemPaintableFactory
        Return ItemPaintableFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getInstanceItemPaintable(ByVal paintableForm_ As PaintableForm) As ItemPaintable
        Return ItemPaintableFactory.f_instance
        End Function
    End Class

End Namespace

