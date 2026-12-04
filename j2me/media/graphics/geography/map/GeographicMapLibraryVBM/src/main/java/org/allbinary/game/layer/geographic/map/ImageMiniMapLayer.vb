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

    Public Class ImageMiniMapLayer
        Inherits MiniMapLayer
        Public f_image As Image
        Public f_anchor As Integer

        Private Sub jfields_ImageMiniMapLayer()
            Me.f_image = NullImage.f_NULL_IMAGE
            Me.f_anchor = Anchor.f_TOP_LEFT
        End Sub
    

        Public Sub New(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal viewPosition As ViewPositionBase)
            MyBase.New(geographicMapInterface_, viewPosition)
            Me.jfields_ImageMiniMapLayer()
        
        End Sub
    

        Public Overloads Overrides Sub init()
        Dim aWidth As Integer = Me.f_allBinaryTiledLayer.getWidth()
        Dim aHeight As Integer = Me.f_allBinaryTiledLayer.getHeight()
        Me.f_image = PaintableToImageUtil.getImage(Me.f_allBinaryTiledLayer, aWidth, aHeight)
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        graphics_.drawImage(Me.f_image, Me.f_x, Me.f_y, Me.f_anchor)
        Me.paintDots(graphics_)
        End Sub
    End Class

End Namespace

