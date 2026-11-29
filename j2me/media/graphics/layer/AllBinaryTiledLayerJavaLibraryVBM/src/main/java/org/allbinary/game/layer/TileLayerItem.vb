' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2006 AllBinary 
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

    Public Class TileLayerItem
        Inherits ABCustomItem
        Implements ABCustomItemInterface
        Public f_tiledLayer As AllBinaryTiledLayer
    

        Public Sub New(ByVal label As String, ByVal tiledLayer As AllBinaryTiledLayer, ByVal layout As Integer, ByVal altText As String, ByVal backgroundBasicColor As BasicColor, ByVal foregroundBasicColor As BasicColor)
            MyBase.New(label, backgroundBasicColor, foregroundBasicColor)
        
        Me.f_tiledLayer = tiledLayer
        End Sub
    

        Public Overloads Overrides Sub setOwner(ByVal owner As Screen)
        End Sub
    

        Public Overloads Overrides Function getMinimumWidth() As Integer
        Return Me.f_tiledLayer.getWidth()
        End Function
    

        Public Overloads Overrides Function getMinimumHeight() As Integer
        Return Me.f_tiledLayer.getHeight()
        End Function
    

        Public Overloads Overrides Function getMinContentHeight() As Integer
        Return Me.f_tiledLayer.getHeight()
        End Function
    

        Public Overloads Overrides Function getMinContentWidth() As Integer
        Return Me.f_tiledLayer.getWidth()
        End Function
    

        Public Overloads Overrides Function getPrefContentHeight(ByVal width As Integer) As Integer
        Return Me.f_tiledLayer.getHeight()
        End Function
    

        Public Overloads Overrides Function getPrefContentWidth(ByVal height As Integer) As Integer
        Return Me.f_tiledLayer.getWidth()
        End Function
    

        Public Overloads Overrides Sub paintXY(ByVal graphics As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_tiledLayer.setPosition(x, y, Me.f_tiledLayer.getZP())
        Me.f_tiledLayer.paint(graphics)
        End Sub
    

        Public Overloads Overrides Sub paintUnselected(ByVal graphics As Graphics, ByVal x As Integer, ByVal y As Integer)
        End Sub
    

        Public Overloads Overrides Function getLabel() As String
        Return MyBase.getLabel()
        End Function

        Private Function jimpl_ABCustomItemInterface_getMinimumWidth_1() As Integer Implements ABCustomItemInterface.getMinimumWidth
            Return Me.getMinimumWidth()
        End Function

        Private Function jimpl_ABCustomItemInterface_getMinimumHeight_2() As Integer Implements ABCustomItemInterface.getMinimumHeight
            Return Me.getMinimumHeight()
        End Function

        Private Function jimpl_ABCustomItemInterface_getLabel_3() As String Implements ABCustomItemInterface.getLabel
            Return Me.getLabel()
        End Function

        Private Sub jimpl_ABCustomItemInterface_paintXY_4(ByVal jp0 As Graphics, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements ABCustomItemInterface.paintXY
            Me.paintXY(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_ABCustomItemInterface_paintUnselected_5(ByVal jp0 As Graphics, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements ABCustomItemInterface.paintUnselected
            Me.paintUnselected(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_CustomItemInterface_setOwner_1(ByVal jp0 As Screen) Implements CustomItemInterface.setOwner
            Me.setOwner(jp0)
        End Sub

        Private Function jimpl_CustomItemInterface_getMinimumWidth_2() As Integer Implements CustomItemInterface.getMinimumWidth
            Return Me.getMinimumWidth()
        End Function

        Private Function jimpl_CustomItemInterface_getMinimumHeight_3() As Integer Implements CustomItemInterface.getMinimumHeight
            Return Me.getMinimumHeight()
        End Function

        Private Function jimpl_CustomItemInterface_getLabel_4() As String Implements CustomItemInterface.getLabel
            Return Me.getLabel()
        End Function

        Private Sub jimpl_CustomItemInterface_paintXY_5(ByVal jp0 As Graphics, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements CustomItemInterface.paintXY
            Me.paintXY(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_CustomItemInterface_paintUnselected_6(ByVal jp0 As Graphics, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements CustomItemInterface.paintUnselected
            Me.paintUnselected(jp0, jp1, jp2)
        End Sub
    End Class

End Namespace

