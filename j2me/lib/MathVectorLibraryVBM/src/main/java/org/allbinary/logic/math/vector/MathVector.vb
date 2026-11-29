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

    Public Class MathVector
        Implements MathVectorInterface
        Public f_magnitudeBasicDecimal As BasicDecimal
        Public f_direction As Integer
        Public f_resultBasicDecimal As BasicDecimal
    

        Public Sub New(ByVal magnitudeBasicDecimal As BasicDecimal, ByVal direction As Integer)
        Me.f_magnitudeBasicDecimal = magnitudeBasicDecimal
        Me.f_direction = direction
        End Sub
    

        Public Overridable Overloads Function getMagnitude() As BasicDecimal
        Return Me.f_magnitudeBasicDecimal
        End Function
    

        Public Overridable Overloads Function getDirection() As Integer
        Return Me.f_direction
        End Function
    

        Public Overridable Overloads Function getResult() As BasicDecimal
        Return Me.f_resultBasicDecimal
        End Function

        Private Function jimpl_MathVectorInterface_getDirection_1() As Integer Implements MathVectorInterface.getDirection
            Return Me.getDirection()
        End Function

        Private Function jimpl_MathVectorInterface_getMagnitude_2() As BasicDecimal Implements MathVectorInterface.getMagnitude
            Return Me.getMagnitude()
        End Function

        Private Function jimpl_MathVectorInterface_getResult_3() As BasicDecimal Implements MathVectorInterface.getResult
            Return Me.getResult()
        End Function
    End Class

End Namespace

