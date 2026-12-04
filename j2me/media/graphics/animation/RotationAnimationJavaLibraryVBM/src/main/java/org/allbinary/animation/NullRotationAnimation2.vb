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

    Public Class NullRotationAnimation2
        Inherits NullRotationAnimation
    

        Public Sub New()
            MyBase.New(AngleInfo.getInstance(AngleFactory.getInstance().f_QUARTER_TOTAL_ANGLE), CircularIndexUtil.createInstance(4), New IndexedAnimationBehavior(1, 250))
        
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        End Sub
    End Class

End Namespace

