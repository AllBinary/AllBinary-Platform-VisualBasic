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

    Public Class PointHelper
        Public Const f_two As Double = 2
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getCenterPoint(ByVal rectangle_ As Rectangle) As Point
        Dim x As Double = rectangle_.getX() + (rectangle_.getWidth() / PointHelper.f_two)
        Dim y As Double = rectangle_.getY() + (rectangle_.getHeight() / PointHelper.f_two)
        Return PointFactory.getInstance(JR.d2i(x), JR.d2i(y))
        End Function
    End Class

End Namespace

