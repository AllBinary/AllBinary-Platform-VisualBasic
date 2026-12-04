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

    Public Class LinePathAnimation
        Public Shared f_instance As LinePathAnimation

        Shared Sub New()
            LinePathAnimation.f_instance = New LinePathAnimation()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As LinePathAnimation
        Return LinePathAnimation.f_instance
        End Function
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics, ByVal point As GPoint, ByVal nextPoint As GPoint, ByVal tiledLayer As Layer)
        graphics_.drawLine(nextPoint.getX(), nextPoint.getY(), point.getX(), point.getY())
        End Sub
    End Class

End Namespace

