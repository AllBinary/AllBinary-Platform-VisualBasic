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

    Public Class BasicPlatormGeographicMapCellType
        Public f_types As Integer()
    

        Public Shared Overloads Function createType(ByVal type As Integer) As BasicPlatormGeographicMapCellType
        Dim types As BasicArrayList = New BasicArrayListS(1)
        types.add(SmallIntegerSingletonFactory.getInstance().getAt(type))
        Dim basicPlatormGeographicMapCellType_ As BasicPlatormGeographicMapCellType = New BasicPlatormGeographicMapCellType(types)
        Return basicPlatormGeographicMapCellType_
        End Function
    

        Public Sub New(ByVal types As BasicArrayList)
        Dim size As Integer = types.size()
        Dim typeArray As Integer() = New Integer((size) - 1) {}
        Dim typeAsInteger As Object = Nothing
        Dim type As Integer = 0
        If True Then
        Dim index As Integer = 0
        Do While index < size
            typeAsInteger = (CObj(types.[get](index)))
            type = JR.intValue(typeAsInteger)
            JR.ignore(New GeographicMapCellType(type, 0))
            typeArray(index) = type
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_types = typeArray
        End Sub
    

        Public Overridable Overloads Function isType(ByVal type As GeographicMapCellType) As Boolean
        Return Me.hasType(type.[getType]())
        End Function
    

        Public Overridable Overloads Function hasType(ByVal type As Integer) As Boolean
        Dim size As Integer = Me.f_types.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            If Me.f_types(index) = type Then
                Return True
            End If
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Return False
        End Function
    End Class

End Namespace

