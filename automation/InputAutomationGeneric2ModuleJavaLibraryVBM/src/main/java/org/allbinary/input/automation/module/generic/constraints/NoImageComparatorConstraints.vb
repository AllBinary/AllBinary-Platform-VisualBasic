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

    Public Class NoImageComparatorConstraints
        Inherits ImageComparatorConstraints
    

        Public Sub New()
            MyBase.New(1)
        
        Me.setMaxNonMatchingPixelDeltas(JInteger.f_MAX_VALUE)
        End Sub
    

        Public Overloads Overrides Function isColorAllowed(ByVal frame As Integer, ByVal point As GPoint, ByVal color_ As Color) As Boolean
        Return True
        End Function
    

        Public Overloads Overrides Function isImageValid(ByVal bufferedImage As BufferedImage) As Boolean
        Return True
        End Function
    End Class

End Namespace

