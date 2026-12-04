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

    Public Class TwoDimensionalConstraint
        Implements TwoDimensionalConstraintInterface
        Public f_widthSizeConstraintInterface As SizeConstraintInterface
        Public f_heightSizeConstraintInterface As SizeConstraintInterface
    

        Public Sub New(ByVal node_ As Node)
        End Sub
    

        Public Overridable Overloads Function getHeight() As SizeConstraintInterface
        Return Me.f_heightSizeConstraintInterface
        End Function
    

        Public Overridable Overloads Function getWidth() As SizeConstraintInterface
        Return Me.f_widthSizeConstraintInterface
        End Function
    

        Public Overridable Overloads Sub setHeight(ByVal heightSizeConstraintInterface As SizeConstraintInterface)
        Me.f_heightSizeConstraintInterface = heightSizeConstraintInterface
        End Sub
    

        Public Overridable Overloads Sub setWidth(ByVal widthSizeConstraintInterface As SizeConstraintInterface)
        Me.f_widthSizeConstraintInterface = widthSizeConstraintInterface
        End Sub

        Private Function jimpl_TwoDimensionalConstraintInterface_getHeight_1() As SizeConstraintInterface Implements TwoDimensionalConstraintInterface.getHeight
            Return Me.getHeight()
        End Function

        Private Function jimpl_TwoDimensionalConstraintInterface_getWidth_2() As SizeConstraintInterface Implements TwoDimensionalConstraintInterface.getWidth
            Return Me.getWidth()
        End Function

        Private Sub jimpl_TwoDimensionalConstraintInterface_setHeight_3(ByVal jp0 As SizeConstraintInterface) Implements TwoDimensionalConstraintInterface.setHeight
            Me.setHeight(jp0)
        End Sub

        Private Sub jimpl_TwoDimensionalConstraintInterface_setWidth_4(ByVal jp0 As SizeConstraintInterface) Implements TwoDimensionalConstraintInterface.setWidth
            Me.setWidth(jp0)
        End Sub
    End Class

End Namespace

