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

    Public Class RelativeRelationship
        Public f_typesAllowedList As BasicArrayList
        Public f_x As Integer
        Public f_y As Integer
        Public f_z As Integer
        Public Shared f_NULL_RELATIVE_RELATIONSHIP As RelativeRelationship

        Shared Sub New()
            RelativeRelationship.f_NULL_RELATIVE_RELATIONSHIP = New RelativeRelationship(PointFactory.getInstance().f_ZERO_ZERO, BasicArrayListUtil.getInstance().getImmutableInstance())
        End Sub
    

        Public Sub New(ByVal point_ As GPoint, ByVal typesAllowedList As BasicArrayList)
        Me.f_x = point_.getX()
        Me.f_y = point_.getY()
        Me.f_z = point_.getZ()
        Me.f_typesAllowedList = typesAllowedList
        End Sub
    

        Public Overridable Overloads Function getX() As Integer
        Return Me.f_x
        End Function
    

        Public Overridable Overloads Function getY() As Integer
        Return Me.f_y
        End Function
    

        Public Overridable Overloads Function getZ() As Integer
        Return Me.f_z
        End Function
    

        Public Overridable Overloads Function getTypesAllowedList() As BasicArrayList
        Return Me.f_typesAllowedList
        End Function
    

        Public Overridable Overloads Sub setTypesAllowedList(ByVal typesAllowedList As BasicArrayList)
        Me.f_typesAllowedList = typesAllowedList
        End Sub
    End Class

End Namespace

