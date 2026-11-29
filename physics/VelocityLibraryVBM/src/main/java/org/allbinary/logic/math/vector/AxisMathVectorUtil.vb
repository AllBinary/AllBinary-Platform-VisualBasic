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

    Public Class AxisMathVectorUtil
        Public f_noDecimalTrigTable As NoDecimalTrigTable
        Public Shared f_instance As AxisMathVectorUtil

        Shared Sub New()
            AxisMathVectorUtil.f_instance = New AxisMathVectorUtil()
        End Sub

        Public Sub New()
            Me.jfields_AxisMathVectorUtil()
        End Sub

        Private Sub jfields_AxisMathVectorUtil()
            Me.f_noDecimalTrigTable = NoDecimalTrigTable.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As AxisMathVectorUtil
        Return AxisMathVectorUtil.f_instance
        End Function
    

        Public Overridable Overloads Function calculateX(ByVal magnitude As Long, ByVal angle As Integer) As Long
        Return (magnitude * Me.f_noDecimalTrigTable.cos(angle)) \ 10
        End Function
    

        Public Overridable Overloads Function calculateY(ByVal magnitude As Long, ByVal angle As Integer) As Long
        Return (magnitude * Me.f_noDecimalTrigTable.sin(angle)) \ 10
        End Function
    

        Public Overridable Overloads Function calculateZ(ByVal magnitude As Long, ByVal otherAngle As Integer) As Long
        Return (magnitude * Me.f_noDecimalTrigTable.sin(otherAngle)) \ 10
        End Function
    End Class

End Namespace

