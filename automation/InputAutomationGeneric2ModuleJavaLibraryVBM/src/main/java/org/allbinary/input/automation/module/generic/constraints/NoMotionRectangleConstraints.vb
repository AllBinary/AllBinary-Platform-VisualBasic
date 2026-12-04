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

    Public Class NoMotionRectangleConstraints
        Inherits MotionRectangleConstraints
    

        Public Sub New()
        Me.setMinDimension(New Dimension(0, 0))
        Me.setMinArea(0)
        Me.setMaxDimension(New Dimension(JInteger.f_MAX_VALUE, JInteger.f_MAX_VALUE))
        Me.setMaxMotionRectangles(JInteger.f_MAX_VALUE)
        End Sub
    

        Public Overloads Overrides Function isValid(ByVal frame As Object, ByVal bufferedImage As BufferedImage, ByVal rectangle_ As Rectangle) As Boolean
        Return True
        End Function
    End Class

End Namespace

