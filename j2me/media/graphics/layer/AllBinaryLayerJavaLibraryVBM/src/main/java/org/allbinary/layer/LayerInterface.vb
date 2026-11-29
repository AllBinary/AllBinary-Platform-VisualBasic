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

    Public Interface LayerInterface
        Inherits NamedInterface, PaintableInterface, GroupInterfaceCompositeInterface, PositionInterface
        Overloads Function getHeight() As Integer
        Overloads Function getWidth() As Integer
        Overloads Function getHalfHeight() As Integer
        Overloads Function getHalfWidth() As Integer
        Overloads Function getXP() As Integer
        Overloads Function getYP() As Integer
        Overloads Function getZP() As Integer
        Overloads Function getX2() As Integer
        Overloads Function getY2() As Integer
        Overloads Function getZ2() As Integer
        Overloads Function isVisible() As Boolean
        Overloads Sub moveDXYZ(ByVal dx As Integer, ByVal dy As Integer, ByVal dz As Integer)
        Overloads Sub setVisible(ByVal visible As Boolean)
        Overloads Function implmentsTickableInterface() As Boolean
        Overloads Function implmentsCollidableInterface() As Boolean
        Overloads Function implmentsGameInputInterface() As Boolean
        Overloads Function implmentsArtificialIntelligenceCompositeInterface() As Boolean
        Overloads Function [getType]() As Integer
    End Interface

End Namespace

