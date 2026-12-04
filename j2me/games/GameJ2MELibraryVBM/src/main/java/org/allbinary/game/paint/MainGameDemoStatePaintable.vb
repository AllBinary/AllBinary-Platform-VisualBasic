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

    Public Class MainGameDemoStatePaintable
        Inherits Paintable
        Public f_ownershipPaintableInterface As Paintable
        Public f_menuPaintableInterface As Paintable
    

        Public Sub New(ByVal ownershipPaintableInterface As Paintable, ByVal menuPaintableInterface As Paintable)
        Me.f_ownershipPaintableInterface = ownershipPaintableInterface
        Me.f_menuPaintableInterface = menuPaintableInterface
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_menuPaintableInterface.paint(graphics_)
        Me.f_ownershipPaintableInterface.paint(graphics_)
        End Sub
    

        Public Overridable Overloads Function getOwnershipPaintableInterface() As Paintable
        Return Me.f_ownershipPaintableInterface
        End Function
    

        Public Overridable Overloads Function getMenuPaintableInterface() As Paintable
        Return Me.f_menuPaintableInterface
        End Function
    End Class

End Namespace

