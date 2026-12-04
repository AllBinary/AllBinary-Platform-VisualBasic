' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class ViewPosition
        Inherits ViewPositionBase
        Public f_allbinaryLayer As AllBinaryLayer

        Private Sub jfields_ViewPosition()
            Me.f_allbinaryLayer = AllBinaryLayer.f_NULL_ALLBINARY_LAYER
        End Sub
    

        Public Shared Overloads Function getInstanceD() As ViewPosition
        Return New ViewPosition(0, 0, 0)
        End Function
    

        Public Sub New(ByVal x As Integer, ByVal y As Integer, ByVal z As Integer)
            MyBase.New(x, y, z)
            Me.jfields_ViewPosition()
        
        End Sub
    

        Public Overloads Overrides Function getX() As Integer
        Return Me.f_allbinaryLayer.getXP()
        End Function
    

        Public Overloads Overrides Function getY() As Integer
        Return Me.f_allbinaryLayer.getYP()
        End Function
    

        Public Overloads Overrides Function getZ() As Integer
        Return Me.f_allbinaryLayer.getZP()
        End Function
    

        Public Overloads Overrides Function getX2() As Integer
        Return Me.getX() + Me.f_allbinaryLayer.getWidth()
        End Function
    

        Public Overloads Overrides Function getY2() As Integer
        Return Me.getY() + Me.f_allbinaryLayer.getHeight()
        End Function
    

        Public Overloads Overrides Function getZ2() As Integer
        Return CInt((Me.getZ() + Me.f_allbinaryLayer.getDepth()))
        End Function
    

        Public Overloads Overrides Sub setAllbinaryLayer(ByVal allbinaryLayer_ As Object)
        Me.f_allbinaryLayer = CType(allbinaryLayer_, AllBinaryLayer)
        End Sub
    End Class

End Namespace

