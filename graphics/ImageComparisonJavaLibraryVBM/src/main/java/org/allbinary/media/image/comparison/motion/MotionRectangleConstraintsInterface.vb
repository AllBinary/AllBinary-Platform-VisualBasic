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

    Public Interface MotionRectangleConstraintsInterface
        Overloads Function getMaxMotionRectangles() As Integer
        Overloads Function getMinDimension() As Dimension
        Overloads Function getMinArea() As Integer
        Overloads Function getMaxDimension() As Dimension
        Overloads Function isTooSmall(ByVal rectangle_ As Rectangle) As Boolean
        Overloads Function isAreaTooSmall(ByVal rectangle_ As Rectangle) As Boolean
        Overloads Function isTooBig(ByVal rectangle_ As Rectangle) As Boolean
        Overloads Function isValid(ByVal frame As Object, ByVal bufferedImage As BufferedImage, ByVal rectangle_ As Rectangle) As Boolean
    End Interface

End Namespace

