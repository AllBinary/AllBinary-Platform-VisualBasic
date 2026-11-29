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

    Public Class RectangleFactory
        Public Shared f_SINGLETON As Rectangle
        Public Shared f_ARRAY_OF_ARRAYS As Rectangle()()

        Shared Sub New()
            RectangleFactory.f_SINGLETON = New Rectangle(PointFactory.getInstance().f_ZERO_ZERO, 0, 0)
            RectangleFactory.f_ARRAY_OF_ARRAYS = JR.newArray2(Of Rectangle)(0, 0)
        End Sub

        Public Sub New()
        End Sub
    End Class

End Namespace

