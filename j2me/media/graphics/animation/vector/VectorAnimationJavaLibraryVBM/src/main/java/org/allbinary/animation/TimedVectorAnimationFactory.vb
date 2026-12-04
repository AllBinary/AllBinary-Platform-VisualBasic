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

    Public Class TimedVectorAnimationFactory
        Implements VectorAnimationFactoryInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal points As Integer()()(), ByVal basicColor_ As BasicColor) As VectorAnimation
        Return New TimedVectorAnimation(points, basicColor_, AnimationBehavior.getInstance())
        End Function

        Private Function jimpl_VectorAnimationFactoryInterface_getInstance_1(ByVal jp0 As Integer()()(), ByVal jp1 As BasicColor) As VectorAnimation Implements VectorAnimationFactoryInterface.getInstance
            Return Me.getInstance(jp0, jp1)
        End Function
    End Class

End Namespace

