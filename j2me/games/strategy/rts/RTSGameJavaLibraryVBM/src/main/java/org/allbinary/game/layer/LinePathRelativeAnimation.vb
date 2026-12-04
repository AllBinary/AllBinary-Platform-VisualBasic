' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class LinePathRelativeAnimation
        Inherits LinePathAnimation
        Public Shared f_instanceC As LinePathRelativeAnimation

        Shared Sub New()
            LinePathRelativeAnimation.f_instanceC = New LinePathRelativeAnimation()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As LinePathAnimation
        Return LinePathRelativeAnimation.f_instanceC
        End Function
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics, ByVal point As GPoint, ByVal nextPoint As GPoint, ByVal tiledLayer As Layer)
        graphics_.drawLine(nextPoint.getX() - tiledLayer.getXP(), nextPoint.getY() - tiledLayer.getYP(), point.getX() - tiledLayer.getXP(), point.getY() - tiledLayer.getYP())
        End Sub
    End Class

End Namespace

