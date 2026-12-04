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

    Public Class RectangleLayerBounds
        Inherits LayerBounds
    

        Public Sub New(ByVal rectangle_ As Rectangle)
            MyBase.New(rectangle_)
        
        End Sub
    

        Public Overloads Overrides Sub visit(ByVal boundsVisitorInterface_ As BoundsVisitorInterface)
        If boundsVisitorInterface_.getX() > Me.f_rectangle.getMaxX() Then
            boundsVisitorInterface_.maxX()
        End If
        If boundsVisitorInterface_.getY() > Me.f_rectangle.getMaxY() Then
            boundsVisitorInterface_.maxY()
        End If
        If boundsVisitorInterface_.getX() < Me.f_rectangle.getPoint().getX() Then
            boundsVisitorInterface_.minX()
        End If
        If boundsVisitorInterface_.getY() < Me.f_rectangle.getPoint().getY() Then
            boundsVisitorInterface_.minY()
        End If
        End Sub
    End Class

End Namespace

