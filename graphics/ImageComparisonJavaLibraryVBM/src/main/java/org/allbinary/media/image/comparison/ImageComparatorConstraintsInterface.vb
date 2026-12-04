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

    Public Interface ImageComparatorConstraintsInterface
        Overloads Function getMaxNonMatchingPixelDeltas() As Integer
        Overloads Function isCollisionWithAvoidRectangles(ByVal rectangle_ As Rectangle) As Boolean
        Overloads Function isCollisionWithAvoidRectangles(ByVal point As GPoint) As Boolean
        Overloads Function isColorAllowed(ByVal frame As Integer, ByVal point As GPoint, ByVal color_ As Color) As Boolean
        Overloads Function isImageValid(ByVal bufferedImage As BufferedImage) As Boolean
        Overloads Function isFrameAllowed(ByVal frame As Integer) As Boolean
    End Interface

End Namespace

