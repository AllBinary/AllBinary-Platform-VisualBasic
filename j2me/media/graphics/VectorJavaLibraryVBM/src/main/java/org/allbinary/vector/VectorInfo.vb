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

    Public Class VectorInfo
        Public f_width As Integer
        Public f_height As Integer
        Public f_points As Integer()()
        Public f_totalFrames As Integer
    

        Public Sub New(ByVal width As Integer, ByVal height As Integer, ByVal points As Integer()(), ByVal totalFrames As Integer)
        Me.f_width = width
        Me.f_height = height
        Me.f_points = points
        Me.f_totalFrames = totalFrames
        End Sub
    

        Public Overridable Overloads Function getWidth() As Integer
        Return Me.f_width
        End Function
    

        Public Overloads Sub setWidth(ByVal width As Integer)
        Me.f_width = width
        End Sub
    

        Public Overridable Overloads Function getHeight() As Integer
        Return Me.f_height
        End Function
    

        Public Overloads Sub setHeight(ByVal height As Integer)
        Me.f_height = height
        End Sub
    

        Public Overridable Overloads Function getPoints() As Integer()()
        Return Me.f_points
        End Function
    

        Public Overloads Sub setPoints(ByVal points As Integer()())
        Me.f_points = points
        End Sub
    

        Public Overridable Overloads Function getTotalFrames() As Integer
        Return Me.f_totalFrames
        End Function
    

        Public Overloads Sub setTotalFrames(ByVal totalFrames As Integer)
        Me.f_totalFrames = totalFrames
        End Sub
    End Class

End Namespace

