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

    Public Class HealthBarTwodAnimation
        Inherits HealthBarAnimation
    

        Public Sub New(ByVal layerInterface_ As AllBinaryLayer, ByVal location As Integer)
            MyBase.New(layerInterface_, location)
        
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Dim ax As Integer = Me.f_allbinaryLayer.getViewPosition().getX()
        Me.f_basicSetColorUtil.setBasicColorP3(graphics_, Me.f_basicColor, Me.f_colorP)
        graphics_.fillRect(ax, Me.getY() - 1, Me.f_x2, Me.f_thickness)
        End Sub
    End Class

End Namespace

